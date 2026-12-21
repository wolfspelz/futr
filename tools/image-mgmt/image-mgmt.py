"""
FUTR image tool

Lists the images of all universes with the policy of their source, removes images
from sources that do not allow copying (proxied or hotlinked) and adds first-party
artwork. Images are not replaced: removing and adding are separate steps. "add" keeps
JPEG and WebP files unchanged and turns PNG and any other format into a WebP (lossy
colour, quality 90, the 8-bit alpha channel stays lossless). Works on
the info.yaml files under data/ without reformatting them (text-based block editing).

Usage (run from the repo root):

    python tools/image-mgmt/image-mgmt.py inventory [--policy remove|keep|ask|all] [--universe NAME]
    python tools/image-mgmt/image-mgmt.py source --host HOST --policy keep|remove|ask [--reason TEXT]
    python tools/image-mgmt/image-mgmt.py add --entity PATH --file FILE --text CAPTION
                                      (--description TEXT | --description-file FILE) --prompt TEXT
                                      [--index N] [--slug NAME] [--tags "[main]"]
    python tools/image-mgmt/image-mgmt.py describe --src NAME (--description TEXT | --description-file FILE)
    python tools/image-mgmt/image-mgmt.py remove --entity PATH --index N [--everywhere]

  describe  sets or replaces the description of an own image that is already there, in every info.yaml
            and unused.yaml that has it. --src is the file name of the artwork or its whole src.

  --entity  folder of a universe, power or civilization (the one with info.yaml)
  --description  what the picture shows, more than the caption: the scene, the place, who and what is in it.
            Written when the picture is made. Several paragraphs are fine, a blank line separates them.
            Stored as a YAML block (description: |) in the image block.
  --index   1-based position of the image in that entity's images list (see inventory);
            for add the position of the new image, default: after the last one

Files:
  data/image-sources.yaml      per-host policy register
  data/universes/<universe>/_artwork/   first-party images, served at /universes/<slug>/artwork/...
  data/universes/<universe>/_artwork/unused.yaml  metadata of the own images that no info.yaml uses
                               (shared with the Image Sorter, sorted by src, no main tag)
"""

import argparse
import datetime as dt
import re
import sys
from pathlib import Path

try:
    import yaml  # PyYAML, used for reading only
except ImportError:  # pragma: no cover
    yaml = None

ROOT = Path(__file__).resolve().parents[2]
DATA = ROOT / "data"
REGISTER = DATA / "image-sources.yaml"
UNIVERSES = DATA / "universes"

AUTHOR = "Heiner Wolf (generated with ChatGPT)"
LICENSE = "CC BY-SA 4.0"
LEGAL = "https://creativecommons.org/licenses/by-sa/4.0/"

FREE_LICENSE = re.compile(r"public domain|\bpd\b|cc0|cc[ -]by", re.I)
TODAY = dt.date.today().isoformat()


# ----------------------------------------------------------------------------- helpers

def die(msg, code=1):
    print(f"error: {msg}", file=sys.stderr)
    sys.exit(code)


def slugify(text):
    s = re.sub(r"[^a-z0-9]+", "-", text.lower()).strip("-")
    return s or "image"


# formats stored unchanged by "add" (Pillow format name -> file extension); anything else,
# also PNG (the format the image generator delivers), becomes WebP
KEEP_FORMATS = {"JPEG": ".jpg", "WEBP": ".webp"}
WEBP_QUALITY = 90  # lossy colour; the alpha channel is stored lossless with 8 bit


def artwork_dir(universe):
    """Folder of the first-party images of a universe (folder name as in data/universes)."""
    return UNIVERSES / universe / "_artwork"


def artwork_url(universe):
    """URL prefix of the first-party images of a universe, same as FutrData.ArtworkUrl in src/futr/FutrData.cs."""
    return f"/universes/{slugify(universe)}/artwork/"


def is_artwork(src):
    return re.match(r"^/universes/[^/]+/artwork/", src) is not None


def artwork_file(src):
    """Local file of an artwork src, or None if no universe has that slug."""
    m = re.match(r"^/universes/([^/]+)/artwork/(.+)$", src)
    if not m:
        return None
    for u in UNIVERSES.iterdir():
        if u.is_dir() and slugify(u.name) == m.group(1):
            return artwork_dir(u.name) / m.group(2)
    return None


def read_text(p):
    return Path(p).read_text(encoding="utf-8")


def write_text(p, s):
    Path(p).write_text(s, encoding="utf-8", newline="\n")


def host_of(src):
    if is_artwork(src):
        return "artwork"
    if src.startswith("/proxy/"):
        return src.split("/")[2]
    m = re.match(r"https?://([^/]+)/", src + "/")
    return m.group(1) if m else "local"


# ----------------------------------------------------------------------------- register

def load_register():
    if not REGISTER.exists():
        return {}
    if yaml is None:
        die("PyYAML missing: pip install pyyaml")
    doc = yaml.safe_load(read_text(REGISTER)) or {}
    out = {}
    for e in doc.get("sources", []) or []:
        out[e["host"]] = {
            "policy": (e.get("policy") or "ask"),
            "suggested": e.get("suggested") or "",
            "reason": e.get("reason") or "",
            "decided": e.get("decided") or "",
        }
    return out


def save_register(reg):
    header = read_text(REGISTER).split("sources:")[0] if REGISTER.exists() else "# Image source register\n\n"
    lines = [header.rstrip("\n"), "", "sources:"]
    for host in sorted(reg, key=lambda h: (reg[h]["policy"], h)):
        e = reg[host]
        lines.append(f"  - host: {host}")
        lines.append(f"    policy: {e['policy']}")
        if e.get("suggested") and e["policy"] == "ask":
            lines.append(f"    suggested: {e['suggested']}")
        if e.get("reason"):
            lines.append(f"    reason: {e['reason']}")
        if e.get("decided"):
            lines.append(f"    decided: {e['decided']}")
    write_text(REGISTER, "\n".join(lines) + "\n")


def policy_for(image, reg):
    """Return (policy, why)."""
    src = image.get("src", "")
    host = host_of(src)
    if host == "artwork":
        return "keep", "own artwork"
    lic = image.get("license", "") or ""
    if FREE_LICENSE.search(lic):
        return "keep", f"free licence: {lic}"
    # entries like "static.wikia.nocookie.net/scifi" match a path prefix and win over the bare host
    path = src[len("/proxy/"):] if src.startswith("/proxy/") else re.sub(r"^https?://", "", src)
    prefixes = [k for k in reg if "/" in k and (path == k or path.startswith(k + "/"))]
    if prefixes:
        host = max(prefixes, key=len)
    e = reg.get(host)
    if not e:
        return "ask", f"host {host} not in register"
    if e["policy"] == "ask":
        return "ask", f"host {host} undecided" + (f" (suggested {e['suggested']})" if e.get("suggested") else "")
    return e["policy"], f"host {host}: {e['policy']}"


# ----------------------------------------------------------------------------- yaml entities

def entity_files(universe=None):
    base = DATA / "universes"
    for u in sorted(base.iterdir()):
        if not u.is_dir():
            continue
        if universe and u.name.lower() != universe.lower():
            continue
        yield u / "info.yaml", u.name, u.name
        for sub in sorted(u.iterdir()):
            if not sub.is_dir():
                continue
            if sub.name == "_powers":
                for p in sorted(sub.iterdir()):
                    if (p / "info.yaml").exists():
                        yield p / "info.yaml", u.name, f"_powers/{p.name}"
            elif (sub / "info.yaml").exists():
                yield sub / "info.yaml", u.name, sub.name


def load_images(info_path):
    if yaml is None:
        die("PyYAML missing: pip install pyyaml")
    try:
        doc = yaml.safe_load(read_text(info_path)) or {}
    except yaml.YAMLError as ex:
        print(f"warning: cannot parse {info_path}: {ex}", file=sys.stderr)
        return []
    out = []
    for img in doc.get("images") or []:
        if isinstance(img, str):
            out.append({"src": img})
        elif isinstance(img, dict):
            out.append({k: ("" if v is None else v) for k, v in img.items()})
    return out


def image_blocks(text):
    """
    Locate the image item blocks in an info.yaml text.
    Returns (blocks, item_indent) where blocks is a list of (start, end) character offsets,
    each covering one '- src: ...' item including its continuation lines.
    """
    lines = text.splitlines(keepends=True)
    pos = 0
    offsets = []
    for ln in lines:
        offsets.append(pos)
        pos += len(ln)
    offsets.append(pos)

    start = None
    for i, ln in enumerate(lines):
        if re.match(r"^images:\s*(#.*)?$", ln):
            start = i + 1
            break
    if start is None:
        return [], ""

    item_indent = None
    blocks = []
    cur = None
    for i in range(start, len(lines) + 1):
        ln = lines[i] if i < len(lines) else ""
        if i == len(lines) or (ln.strip() and not ln.startswith((" ", "\t"))):
            # end of images section
            if cur is not None:
                blocks.append((offsets[cur], offsets[i]))
            break
        if not ln.strip():
            continue
        m = re.match(r"^(\s*)- ", ln)
        if m and (item_indent is None or len(m.group(1)) == len(item_indent)):
            if item_indent is None:
                item_indent = m.group(1)
            if cur is not None:
                blocks.append((offsets[cur], offsets[i]))
            cur = i
    # trim trailing blank lines from each block
    trimmed = []
    for s, e in blocks:
        seg = text[s:e]
        stripped = seg.rstrip("\n")
        trimmed.append((s, s + len(stripped) + (1 if seg.endswith("\n") else 0)))
    return trimmed, (item_indent or "  ")


def block_field(block, key):
    m = re.search(rf"^\s*(?:- )?{key}:\s*(.*)$", block, re.M)
    if not m and key == "src":
        m = re.match(r"^\s*- (\S+)\s*$", block.splitlines()[0]) if block.strip() else None
    if not m:
        return ""
    v = m.group(1).strip()
    if len(v) >= 2 and v[0] == v[-1] and v[0] in "\"'":
        v = v[1:-1]
    return v


def yaml_quote(s):
    s = " ".join(str(s).split())
    return '"' + s.replace("\\", "\\\\").replace('"', '\\"') + '"'


def description_lines(pad, description):
    """The description as a YAML literal block: line breaks and paragraphs stay."""
    body = [ln.rstrip() for ln in str(description).replace("\r\n", "\n").strip().split("\n")]
    return [f"{pad}description: |"] + [(f"{pad}  {ln.lstrip()}" if ln else "") for ln in body]


def render_block(indent, src, text, tags, prompt, description):
    pad = indent + "  "
    lines = [
        f"{indent}- src: {src}",
        f"{pad}text: {yaml_quote(text)}",
        *description_lines(pad, description),
        f"{pad}link: {src}",
        f"{pad}author: {AUTHOR}",
        f"{pad}license: {LICENSE}",
        f"{pad}legal: {yaml_quote(LEGAL)}",
        f"{pad}prompt: {yaml_quote(prompt)}",
    ]
    if tags:
        lines.append(f"{pad}tags: {tags}")
    return "\n".join(lines) + "\n"


def unused_header(universe):
    # same text as ImageSorter.UnusedHeader in src/futr/ImageSorter.cs
    return (f"# Unused images of the universe {universe}: in no info.yaml of the universe, its powers or civilizations.\n"
            "# Kept by the Image Sorter and tools/image-mgmt/image-mgmt.py. The site does not read this file.\n"
            "images:\n")


def unused_block(block):
    """An image block as unused.yaml stores it: item indent of two spaces, no main tag."""
    lines = block.rstrip("\n").split("\n")
    delta = 2 - (len(lines[0]) - len(lines[0].lstrip(" ")))
    out = []
    for ln in lines:
        if ln.strip():
            lead = len(ln) - len(ln.lstrip(" "))
            ln = " " * delta + ln if delta >= 0 else ln[min(-delta, lead):]
        m = re.match(r"^(\s*(?:- )?)tags:\s*\[(.*)\]\s*$", ln)
        if m:
            tags = [t.strip().strip("\"'") for t in m.group(2).split(",")]
            tags = [t for t in tags if t and t != "main"]
            if not tags and "-" not in m.group(1):
                continue
            ln = f"{m.group(1)}tags: [{', '.join(tags)}]"
        out.append(ln)
    return "\n".join(out) + "\n"


def unused_upsert(universe, block):
    """Store an image block in data/universes/<universe>/_artwork/unused.yaml, replacing an entry with the same src."""
    path = artwork_dir(universe) / "unused.yaml"
    text = read_text(path) if path.exists() else unused_header(universe)
    if not text.endswith("\n"):
        text += "\n"
    text = re.sub(r"^images:\s*\[\s*\]", "images:", text, count=1, flags=re.M)  # an emptied list stays as "images: []"
    if not re.search(r"^images:.*\n", text, re.M):
        text += "images:\n"
    blocks, _indent = image_blocks(text)
    items = {}
    for s, e in blocks:
        b = text[s:e]
        items[block_field(b, "src")] = b if b.endswith("\n") else b + "\n"
    items[block_field(block, "src")] = unused_block(block)
    body = "".join(items[k] for k in sorted(items, key=str.lower))
    if blocks:
        text = text[:blocks[0][0]] + body + text[blocks[-1][1]:]
    else:
        m = re.search(r"^images:.*\n", text, re.M)
        text = text[:m.end()] + body + text[m.end():]
    path.parent.mkdir(parents=True, exist_ok=True)
    write_text(path, text)
    return path.relative_to(ROOT).as_posix()


def keep_if_unused(universe, src, block):
    """Own artwork that no entity of the universe uses any more keeps its metadata in unused.yaml.
    Returns the path of unused.yaml if it was written."""
    if not is_artwork(src):
        return None
    for path, _u, _e in entity_files(universe):
        t = read_text(path)
        if any(block_field(t[bs:be], "src") == src for bs, be in image_blocks(t)[0]):
            return None
    return unused_upsert(universe, block)


def bump_changed(text):
    if re.search(r"^changed:", text, re.M):
        return re.sub(r"^changed:.*$", f"changed: {TODAY}", text, count=1, flags=re.M)
    return re.sub(r"^(created:.*\n)", rf"\1changed: {TODAY}\n", text, count=1, flags=re.M)


def resolve_entity(entity):
    p = Path(entity)
    if not p.is_absolute():
        p = ROOT / p
    if p.is_dir():
        p = p / "info.yaml"
    if not p.exists():
        die(f"no info.yaml at {entity}")
    rel = p.relative_to(DATA / "universes")
    universe = rel.parts[0]
    return p, universe


# ----------------------------------------------------------------------------- commands

def cmd_inventory(args):
    reg = load_register()
    rows = []
    undecided = {}
    counts = {"keep": 0, "remove": 0, "ask": 0}
    for info, universe, entity in entity_files(args.universe):
        for i, img in enumerate(load_images(info), start=1):
            pol, why = policy_for(img, reg)
            counts[pol] += 1
            host = host_of(img.get("src", ""))
            if pol == "ask":
                undecided.setdefault(host, []).append(f"{universe}/{entity}#{i}")
            if args.policy in ("all", pol):
                rows.append((pol, universe, entity, i, host, img.get("license", ""), (img.get("text") or "")[:60]))
    for r in rows:
        print(f"[{r[0]:7}] {r[1]} / {r[2]} #{r[3]:<2} {r[4]:35} {str(r[5])[:22]:22} {r[6]}")
    print()
    print(f"total: keep {counts['keep']}, remove {counts['remove']}, ask {counts['ask']}")
    if undecided:
        print("\nundecided hosts (decide with: image-mgmt.py source --host H --policy keep|remove):")
        for host, refs in sorted(undecided.items(), key=lambda kv: -len(kv[1])):
            sug = reg.get(host, {}).get("suggested", "")
            print(f"  {host:35} {len(refs):3} images" + (f"   suggested: {sug}" if sug else ""))


def cmd_source(args):
    reg = load_register()
    e = reg.get(args.host, {"suggested": "", "reason": ""})
    e["policy"] = args.policy
    if args.reason:
        e["reason"] = args.reason
    e["decided"] = TODAY if args.policy != "ask" else ""
    reg[args.host] = e
    save_register(reg)
    print(f"{args.host}: {args.policy}")


def drop_orphaned_proxy(src):
    """Delete the proxy copy of src if no info.yaml references it any more. Returns src or ""."""
    if not src.startswith("/proxy/"):
        return ""
    if any(src in read_text(p) for p, _u, _e in entity_files()):
        return ""
    file = DATA / src.lstrip("/")
    if not file.exists():
        return ""
    file.unlink()
    d = file.parent
    while d != DATA / "proxy" and d.exists() and not any(d.iterdir()):
        d.rmdir()
        d = d.parent
    return src


def cmd_remove(args):
    """Remove an image block, here and (with --everywhere) in all other entities."""
    info, universe = resolve_entity(args.entity)
    text = read_text(info)
    blocks, _indent = image_blocks(text)
    if not 1 <= args.index <= len(blocks):
        die(f"index {args.index} out of range, entity has {len(blocks)} image blocks")
    s0, e0 = blocks[args.index - 1]
    block = text[s0:e0]
    src = block_field(block, "src")
    touched = []
    for path, _u, _e in entity_files():
        if path != info and not args.everywhere:
            continue
        t = read_text(path)
        bl, _ind = image_blocks(t)
        changed = False
        for bs, be in reversed(bl):
            if block_field(t[bs:be], "src") == src:
                t = t[:bs] + t[be:]
                changed = True
        if changed:
            write_text(path, bump_changed(t))
            touched.append(path.relative_to(ROOT).as_posix())
    kept = keep_if_unused(universe, src, block)
    if kept:
        touched.append(kept)
    removed = drop_orphaned_proxy(src)
    print(f"removed: {src}")
    for tpath in touched:
        print(f"updated: {tpath}")
    if removed:
        print(f"deleted: data{removed}")


def read_description(args, caption):
    description = args.description or ""
    if args.description_file:
        description = Path(args.description_file).read_text(encoding="utf-8-sig")
    if not description.strip():
        die("the description is empty: every picture gets a caption and a description of the scene")
    if " ".join(description.split()) == " ".join(caption.split()):
        die("the description repeats the caption: describe the scene in more than the caption says")
    return description


def set_description(block, description):
    """An image block with the description set: replaces the one it has, else puts it after the caption."""
    lines = block.rstrip("\n").split("\n")
    first = lines[0]
    pad = " " * (len(first) - len(first.lstrip(" ")) + 2)
    key = next((i for i, ln in enumerate(lines) if re.match(rf"^{pad}description:", ln)), None)
    if key is not None:
        end = key + 1
        while end < len(lines) and (not lines[end].strip() or len(lines[end]) - len(lines[end].lstrip(" ")) > len(pad)):
            end += 1
        while end > key + 1 and not lines[end - 1].strip():
            end -= 1
        del lines[key:end]
    else:
        key = next((i + 1 for i, ln in enumerate(lines) if re.match(r"^\s*(?:- )?text:", ln)), 1)
    lines[key:key] = description_lines(pad, description)
    return "\n".join(lines) + "\n"


def cmd_describe(args):
    """Set the description of an own image in every file of its universe that has it."""
    name = args.src.replace("\\", "/").split("/")[-1]
    done = 0
    for folder in sorted(p for p in UNIVERSES.iterdir() if p.is_dir()):
        files = [f for f in folder.rglob("info.yaml")] + [f for f in [folder / "_artwork" / "unused.yaml"] if f.exists()]
        for f in sorted(files):
            text = read_text(f)
            if name not in text:
                continue
            blocks, _indent = image_blocks(text)
            changed = False
            for s, e in reversed(blocks):
                block = text[s:e]
                src = block_field(block, "src")
                if not is_artwork(src) or src.split("/")[-1] != name:
                    continue
                new = set_description(block, read_description(args, block_field(block, "text")))
                if new != block:
                    text, changed = text[:s] + new + text[e:], True
                done += 1
            if changed:
                write_text(f, bump_changed(text) if f.name == "info.yaml" else text)
                print(f"updated: {f.relative_to(ROOT).as_posix()}")
    if not done:
        die(f"no own image {name} in any info.yaml or unused.yaml")
    print(f"description set in {done} image block(s)")


def cmd_add(args):
    """Store a file as artwork of the universe and insert its image block into the entity."""
    info, universe = resolve_entity(args.entity)
    description = read_description(args, args.text)
    text = read_text(info)
    blocks, indent = image_blocks(text)
    index = args.index if args.index is not None else len(blocks) + 1
    if not 1 <= index <= len(blocks) + 1:
        die(f"position {index} out of range (1..{len(blocks) + 1})")
    if blocks:
        pos = blocks[index - 1][0] if index <= len(blocks) else blocks[-1][1]
    else:
        m = re.search(r"^images:\s*(#.*)?$", text, re.M)
        if not m:
            die("entity has no images: key")
        pos = m.end() + 1

    # store artwork: JPEG and WebP are copied byte for byte, PNG and any other format
    # become a WebP (lossy colour, lossless 8-bit alpha channel)
    import shutil
    from PIL import Image
    src_file = Path(args.file)
    if not src_file.is_absolute():
        src_file = ROOT / src_file
    if not src_file.exists():
        die(f"file not found: {args.file}")
    with Image.open(src_file) as probe:
        ext = KEEP_FORMATS.get(probe.format)
    slug = slugify(args.slug or args.text)
    dest_dir = artwork_dir(universe)
    dest_dir.mkdir(parents=True, exist_ok=True)
    stem, n = slug, 2
    while any(f.stem == stem for f in dest_dir.iterdir() if f.is_file()):
        stem = f"{slug}-{n}"
        n += 1
    if ext:
        dest = dest_dir / f"{stem}{ext}"
        shutil.copyfile(src_file, dest)
    else:
        dest = dest_dir / f"{stem}.webp"
        with Image.open(src_file) as im:
            has_alpha = "A" in im.getbands() or "transparency" in im.info
            im.convert("RGBA" if has_alpha else "RGB").save(
                dest, "WEBP", quality=WEBP_QUALITY, alpha_quality=100, method=6)
    src = artwork_url(universe) + dest.name

    text = text[:pos] + render_block(indent, src, args.text, args.tags or "", args.prompt, description) + text[pos:]
    write_text(info, bump_changed(text))

    print(f"artwork: {dest.relative_to(ROOT).as_posix()}")
    print(f"src:     {src}")
    print(f"updated: {info.relative_to(ROOT).as_posix()}")


def main():
    for stream in (sys.stdout, sys.stderr):
        try:
            stream.reconfigure(encoding="utf-8")
        except Exception:  # noqa: BLE001
            pass
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    sub = ap.add_subparsers(dest="cmd", required=True)

    p = sub.add_parser("inventory", help="list images with their policy")
    p.add_argument("--policy", default="remove", choices=["remove", "keep", "ask", "all"])
    p.add_argument("--universe")
    p.set_defaults(fn=cmd_inventory)

    p = sub.add_parser("source", help="record a host decision in data/image-sources.yaml")
    p.add_argument("--host", required=True)
    p.add_argument("--policy", required=True, choices=["keep", "remove", "ask"])
    p.add_argument("--reason")
    p.set_defaults(fn=cmd_source)

    p = sub.add_parser("add", help="store a file as artwork (JPEG and WebP unchanged, PNG and other formats as WebP with alpha) and add its image block to the entity")
    p.add_argument("--entity", required=True)
    p.add_argument("--index", type=int, help="position of the new image, 1 = first (default: after the last one)")
    p.add_argument("--file", required=True)
    p.add_argument("--text", required=True, help="caption")
    d = p.add_mutually_exclusive_group(required=True)
    d.add_argument("--description", help="what the picture shows, more than the caption; paragraphs separated by a blank line")
    d.add_argument("--description-file", help="text file (UTF-8) with the description")
    p.add_argument("--prompt", required=True, help="final prompt, stored in the yaml")
    p.add_argument("--slug", help="file name without extension (default: from caption)")
    p.add_argument("--tags", help="tags for the block, e.g. '[main]'")
    p.set_defaults(fn=cmd_add)

    p = sub.add_parser("describe", help="set or replace the description of an own image, wherever it is used")
    p.add_argument("--src", required=True, help="file name of the artwork, or its src")
    d = p.add_mutually_exclusive_group(required=True)
    d.add_argument("--description", help="what the picture shows, more than the caption; paragraphs separated by a blank line")
    d.add_argument("--description-file", help="text file (UTF-8) with the description")
    p.set_defaults(fn=cmd_describe)

    p = sub.add_parser("remove", help="drop an image block")
    p.add_argument("--entity", required=True)
    p.add_argument("--index", required=True, type=int)
    p.add_argument("--everywhere", action="store_true", help="also drop the same src in all other entities")
    p.set_defaults(fn=cmd_remove)

    args = ap.parse_args()
    args.fn(args)


if __name__ == "__main__":
    main()
