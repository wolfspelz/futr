"""
FUTR image replacement tool

Replaces images from sources that do not allow copying with first-party artwork.
Works on the info.yaml files under data/ without reformatting them (text-based
block replacement).

Usage (run from the repo root):

    python tools/images/images.py inventory [--policy replace|keep|ask|all] [--universe NAME]
    python tools/images/images.py source --host HOST --policy keep|replace|ask [--reason TEXT]
    python tools/images/images.py apply --entity PATH --index N --file FILE --text CAPTION --prompt TEXT
                                      [--slug NAME] [--keep-old] [--insert] [--tags "[main]"]
    python tools/images/images.py remove --entity PATH --index N [--everywhere]

  --entity  folder of a universe, power or civilization (the one with info.yaml)
  --index   1-based position of the image in that entity's images list (see inventory)

Files:
  data/image-sources.yaml      per-host policy register
  data/artwork/<universe>/     applied first-party images, served at /artwork/...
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
ARTWORK = DATA / "artwork"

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


def read_text(p):
    return Path(p).read_text(encoding="utf-8")


def write_text(p, s):
    Path(p).write_text(s, encoding="utf-8", newline="\n")



def host_of(src):
    if src.startswith("/artwork/"):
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


def render_block(indent, src, text, tags, prompt):
    pad = indent + "  "
    lines = [
        f"{indent}- src: {src}",
        f"{pad}text: {yaml_quote(text)}",
        f"{pad}link: {src}",
        f"{pad}author: {AUTHOR}",
        f"{pad}license: {LICENSE}",
        f"{pad}legal: {yaml_quote(LEGAL)}",
        f"{pad}prompt: {yaml_quote(prompt)}",
    ]
    if tags:
        lines.append(f"{pad}tags: {tags}")
    return "\n".join(lines) + "\n"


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
    counts = {"keep": 0, "replace": 0, "ask": 0}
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
    print(f"total: keep {counts['keep']}, replace {counts['replace']}, ask {counts['ask']}")
    if undecided:
        print("\nundecided hosts (decide with: images.py source --host H --policy keep|replace):")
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



def drop_orphaned_proxy(old_src):
    """Delete the proxy copy of old_src if no info.yaml references it any more. Returns old_src or ""."""
    if not old_src.startswith("/proxy/"):
        return ""
    if any(old_src in read_text(p) for p, _u, _e in entity_files()):
        return ""
    old_file = DATA / old_src.lstrip("/")
    if not old_file.exists():
        return ""
    old_file.unlink()
    d = old_file.parent
    while d != DATA / "proxy" and d.exists() and not any(d.iterdir()):
        d.rmdir()
        d = d.parent
    return old_src


def cmd_remove(args):
    """Remove an image block without replacement, here and (with --everywhere) in all other entities."""
    info, universe = resolve_entity(args.entity)
    text = read_text(info)
    blocks, indent = image_blocks(text)
    if not 1 <= args.index <= len(blocks):
        die(f"index {args.index} out of range, entity has {len(blocks)} image blocks")
    s0, e0 = blocks[args.index - 1]
    old_src = block_field(text[s0:e0], "src")
    touched = []
    for path, _u, _e in entity_files():
        if path != info and not args.everywhere:
            continue
        t = read_text(path)
        bl, _ind = image_blocks(t)
        changed = False
        for bs, be in reversed(bl):
            if block_field(t[bs:be], "src") == old_src:
                t = t[:bs] + t[be:]
                changed = True
        if changed:
            write_text(path, bump_changed(t))
            touched.append(path.relative_to(ROOT).as_posix())
    removed = drop_orphaned_proxy(old_src)
    print(f"removed: {old_src}")
    for tpath in touched:
        print(f"updated: {tpath}")
    if removed:
        print(f"deleted: data{removed}")


def cmd_apply(args):
    info, universe = resolve_entity(args.entity)
    text = read_text(info)
    blocks, indent = image_blocks(text)
    if not args.insert and not 1 <= args.index <= len(blocks):
        die(f"index {args.index} out of range, entity has {len(blocks)} image blocks")
    if args.insert:
        if not 0 <= args.index - 1 <= len(blocks):
            die(f"insert position {args.index} out of range (1..{len(blocks) + 1})")
        old_src, tags = "", args.tags or ""
    else:
        s, e = blocks[args.index - 1]
        old_block = text[s:e]
        old_src = block_field(old_block, "src")
        tags = args.tags or block_field(old_block, "tags")
        if not old_src:
            die("could not read src of the image block")

    # convert and store artwork
    from PIL import Image
    src_file = Path(args.file)
    if not src_file.is_absolute():
        src_file = ROOT / src_file
    if not src_file.exists():
        die(f"file not found: {args.file}")
    uslug = slugify(universe)
    slug = slugify(args.slug or args.text)
    dest_dir = ARTWORK / uslug
    dest_dir.mkdir(parents=True, exist_ok=True)
    dest = dest_dir / f"{slug}.jpg"
    n = 2
    while dest.exists():
        dest = dest_dir / f"{slug}-{n}.jpg"
        n += 1
    im = Image.open(src_file).convert("RGB")
    im.save(dest, "JPEG", quality=80, optimize=True, progressive=True)
    new_src = f"/artwork/{uslug}/{dest.name}"

    touched = []
    if args.insert:
        # insert a new block at position index (1 = first) in this entity only
        if blocks:
            pos = blocks[args.index - 1][0] if args.index - 1 < len(blocks) else blocks[-1][1]
        else:
            m = re.search(r"^images:\s*(#.*)?$", text, re.M)
            if not m:
                die("entity has no images: key")
            pos = m.end() + 1
        text = text[:pos] + render_block(indent, new_src, args.text, tags, args.prompt) + text[pos:]
        write_text(info, bump_changed(text))
        touched.append(info.relative_to(ROOT).as_posix())
    # replace in the entity and in every other info.yaml that uses the same old src
    for path, _u, _e in entity_files():
        if args.insert:
            break
        t = read_text(path)
        bl, ind = image_blocks(t)
        changed = False
        for bs, be in reversed(bl):
            b = t[bs:be]
            if block_field(b, "src") == old_src:
                t = t[:bs] + render_block(ind, new_src, args.text, block_field(b, "tags") or (tags if path == info else ""), args.prompt) + t[be:]
                changed = True
        if changed:
            write_text(path, bump_changed(t))
            touched.append(path.relative_to(ROOT).as_posix())

    removed = "" if (args.keep_old or args.insert) else drop_orphaned_proxy(old_src)

    print(f"artwork: {dest.relative_to(ROOT).as_posix()}")
    print(f"src:     {new_src}")
    for tpath in touched:
        print(f"updated: {tpath}")
    if removed:
        print(f"removed: data{removed}")


def main():
    for stream in (sys.stdout, sys.stderr):
        try:
            stream.reconfigure(encoding="utf-8")
        except Exception:  # noqa: BLE001
            pass
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    sub = ap.add_subparsers(dest="cmd", required=True)

    p = sub.add_parser("inventory", help="list images with their policy")
    p.add_argument("--policy", default="replace", choices=["replace", "keep", "ask", "all"])
    p.add_argument("--universe")
    p.set_defaults(fn=cmd_inventory)

    p = sub.add_parser("source", help="record a host decision in data/image-sources.yaml")
    p.add_argument("--host", required=True)
    p.add_argument("--policy", required=True, choices=["keep", "replace", "ask"])
    p.add_argument("--reason")
    p.set_defaults(fn=cmd_source)


    p = sub.add_parser("apply", help="store an image as artwork and rewrite the yaml")
    p.add_argument("--entity", required=True)
    p.add_argument("--index", required=True, type=int)
    p.add_argument("--file", required=True)
    p.add_argument("--text", required=True, help="caption")
    p.add_argument("--prompt", required=True, help="final prompt, stored in the yaml")
    p.add_argument("--slug", help="file name without extension (default: from caption)")
    p.add_argument("--keep-old", action="store_true", help="do not delete the old proxy copy")
    p.add_argument("--insert", action="store_true", help="insert as a new image at position --index instead of replacing")
    p.add_argument("--tags", help="tags for the block, e.g. '[main]' (default: keep the replaced block's tags)")
    p.set_defaults(fn=cmd_apply)

    p = sub.add_parser("remove", help="drop an image block without replacement")
    p.add_argument("--entity", required=True)
    p.add_argument("--index", required=True, type=int)
    p.add_argument("--everywhere", action="store_true", help="also drop the same src in all other entities")
    p.set_defaults(fn=cmd_remove)

    args = ap.parse_args()
    args.fn(args)


if __name__ == "__main__":
    main()
