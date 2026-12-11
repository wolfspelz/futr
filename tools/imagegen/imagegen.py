"""
FUTR image generation tool

Replaces images from sources that do not allow copying with first-party artwork
generated through the OpenAI Images API. Works on the info.yaml files under data/
without reformatting them (text-based block replacement).

Usage (run from the repo root):

    python tools/imagegen/imagegen.py inventory [--policy replace|keep|ask|all] [--universe NAME]
    python tools/imagegen/imagegen.py source --host HOST --policy keep|replace|ask [--reason TEXT]
    python tools/imagegen/imagegen.py generate --entity PATH --index N --prompt TEXT
                                      [--size auto|1024x1024|1024x1536|1536x1024]
                                      [--quality low|medium|high] [--ref FILE] [--no-original]

  generate sends the image being replaced as a reference image to the edits endpoint
  together with the prompt, so the result keeps subject and composition while being
  re-interpreted. --no-original switches to text-only generation.
    python tools/imagegen/imagegen.py apply --entity PATH --index N --file FILE --text CAPTION --prompt TEXT
                                      [--slug NAME] [--keep-old] [--insert] [--tags "[main]"]
    python tools/imagegen/imagegen.py remove --entity PATH --index N [--everywhere]

  --entity  folder of a universe, power or civilization (the one with info.yaml)
  --index   1-based position of the image in that entity's images list (see inventory)

Key: read from the file named by OPENAI_API_KEY_FILE, else from OPENAI_API_KEY.
The key is never printed, logged or passed on a command line.

Files:
  data/image-sources.yaml      per-host policy register
  data/inbox/                  generated candidates (gitignored)
  data/artwork/<universe>/     applied first-party images, served at /artwork/...
  data/artwork/<universe>/unused.yaml  metadata of the own images that no info.yaml uses
                               (shared with the Image Sorter, sorted by src, no main tag)
  data/image-generation.log    one JSON line per generate/apply
"""

import argparse
import base64
import datetime as dt
import io
import json
import os
import re
import sys
import urllib.request
import urllib.error
import uuid
from pathlib import Path

try:
    import yaml  # PyYAML, used for reading only
except ImportError:  # pragma: no cover
    yaml = None

ROOT = Path(__file__).resolve().parents[2]
DATA = ROOT / "data"
REGISTER = DATA / "image-sources.yaml"
INBOX = DATA / "inbox"
ARTWORK = DATA / "artwork"
LOG = DATA / "image-generation.log"

AUTHOR = "Heiner Wolf (generated with ChatGPT)"
LICENSE = "CC BY-SA 4.0"
LEGAL = "https://creativecommons.org/licenses/by-sa/4.0/"
MODEL = "gpt-image-1"
API = "https://api.openai.com/v1"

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


def log(record):
    record["time"] = dt.datetime.now().isoformat(timespec="seconds")
    with LOG.open("a", encoding="utf-8") as f:
        f.write(json.dumps(record, ensure_ascii=False) + "\n")


def api_key():
    path = os.environ.get("OPENAI_API_KEY_FILE")
    if path:
        p = Path(path)
        if not p.exists():
            die(f"OPENAI_API_KEY_FILE points to {path}, which does not exist (safe drive mounted?)")
        key = p.read_text(encoding="utf-8").strip()
        if key:
            return key
    key = os.environ.get("OPENAI_API_KEY", "").strip()
    if not key:
        die("no API key: set OPENAI_API_KEY_FILE (path to key file) or OPENAI_API_KEY")
    return key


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


def unused_header(universe):
    # same text as ImageSorter.UnusedHeader in src/futr/ImageSorter.cs
    return (f"# Unused images of the universe {universe}: in no info.yaml of the universe, its powers or civilizations.\n"
            "# Kept by the Image Sorter and tools/imagegen/imagegen.py. The site does not read this file.\n"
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
    """Store an image block in data/artwork/<universe-slug>/unused.yaml, replacing an entry with the same src."""
    path = ARTWORK / slugify(universe) / "unused.yaml"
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
    if not src.startswith("/artwork/"):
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
        print("\nundecided hosts (decide with: imagegen.py source --host H --policy keep|replace):")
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


def fetch_original(src):
    """Return the bytes of the image being replaced, or None."""
    try:
        if src.startswith("/proxy/") or src.startswith("/artwork/"):
            return (DATA / src.lstrip("/")).read_bytes()
        req = urllib.request.Request(src, headers={
            "User-Agent": "Mozilla/5.0 (compatible; futr-imagegen)", "Accept": "image/*,*/*"})
        with urllib.request.urlopen(req, timeout=30) as r:
            return r.read(20_000_000)
    except Exception as ex:  # noqa: BLE001
        print(f"note: cannot fetch original ({ex})", file=sys.stderr)
        return None


def size_of(data):
    """Pick the gpt-image size matching the aspect of the given image bytes."""
    if not data:
        return "1024x1024"
    try:
        from PIL import Image
        w, h = Image.open(io.BytesIO(data)).size
    except Exception as ex:  # noqa: BLE001
        print(f"note: cannot read original ({ex}); using 1024x1024", file=sys.stderr)
        return "1024x1024"
    if h > w * 1.15:
        return "1024x1536"
    if w > h * 1.15:
        return "1536x1024"
    return "1024x1024"


def to_png(data):
    """Normalise reference bytes to PNG (max 2048 px) for the edits endpoint."""
    from PIL import Image
    im = Image.open(io.BytesIO(data))
    im = im.convert("RGBA" if im.mode in ("RGBA", "LA", "P") else "RGB")
    im.thumbnail((2048, 2048))
    buf = io.BytesIO()
    im.save(buf, "PNG")
    return buf.getvalue()


def call_images_api(key, prompt, size, quality, ref=None):
    """ref: list of PNG byte strings for the edits endpoint, or None for text-only generation."""
    if not ref:
        body = json.dumps({
            "model": MODEL, "prompt": prompt, "size": size, "quality": quality,
            "n": 1, "output_format": "png",
        }).encode("utf-8")
        req = urllib.request.Request(f"{API}/images/generations", data=body, method="POST")
        req.add_header("Content-Type", "application/json")
    else:
        boundary = "----futr" + uuid.uuid4().hex
        parts = []

        def field(name, value):
            parts.append(f"--{boundary}\r\nContent-Disposition: form-data; name=\"{name}\"\r\n\r\n{value}\r\n".encode("utf-8"))

        field("model", MODEL)
        field("prompt", prompt)
        field("size", size)
        field("quality", quality)
        field("n", "1")
        for i, ref_bytes in enumerate(ref):
            parts.append(
                f"--{boundary}\r\nContent-Disposition: form-data; name=\"image[]\"; filename=\"ref{i}.png\"\r\n"
                f"Content-Type: image/png\r\n\r\n".encode("utf-8") + ref_bytes + b"\r\n")
        parts.append(f"--{boundary}--\r\n".encode("utf-8"))
        body = b"".join(parts)
        req = urllib.request.Request(f"{API}/images/edits", data=body, method="POST")
        req.add_header("Content-Type", f"multipart/form-data; boundary={boundary}")
    req.add_header("Authorization", f"Bearer {key}")
    try:
        with urllib.request.urlopen(req, timeout=300) as r:
            doc = json.loads(r.read().decode("utf-8"))
    except urllib.error.HTTPError as ex:
        detail = ex.read().decode("utf-8", "replace")[:800]
        die(f"API {ex.code}: {detail}")
    b64 = doc["data"][0]["b64_json"]
    usage = doc.get("usage", {})
    return base64.b64decode(b64), usage


def cmd_generate(args):
    info, universe = resolve_entity(args.entity)
    images = load_images(info)
    if not 1 <= args.index <= len(images):
        die(f"index {args.index} out of range, entity has {len(images)} images")
    img = images[args.index - 1]
    src = img.get("src", "")
    original = fetch_original(src)
    size = args.size if args.size != "auto" else size_of(original)
    key = api_key()

    # reference images: the original being replaced (default) and/or a previous candidate
    refs = []
    ref_names = []
    if original and not args.no_original:
        refs.append(to_png(original))
        ref_names.append(src)
    elif not args.no_original:
        print("note: original not available, generating from text only", file=sys.stderr)
    for ref in args.ref or []:
        refs.append(to_png(Path(ref).read_bytes()))
        ref_names.append(ref)

    INBOX.mkdir(parents=True, exist_ok=True)
    stem = f"{slugify(universe)}--{slugify(info.parent.name)}-{args.index}"
    k = 1
    while (INBOX / f"{stem}-v{k}.png").exists():
        k += 1
    out = INBOX / f"{stem}-v{k}.png"

    print(f"generating {size} {args.quality} for {universe}/{info.parent.name} #{args.index}"
          f" with {len(refs)} reference image(s) ...", file=sys.stderr)
    data, usage = call_images_api(key, args.prompt, size, args.quality, refs)
    out.write_bytes(data)
    out.with_suffix(".txt").write_text(args.prompt + "\n", encoding="utf-8")
    log({"op": "generate", "entity": str(info.parent.relative_to(ROOT)), "index": args.index,
         "size": size, "quality": args.quality, "refs": ref_names, "file": str(out.relative_to(ROOT)),
         "prompt": args.prompt, "usage": usage})
    print(out.relative_to(ROOT).as_posix())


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
    old_block = text[s0:e0]
    old_src = block_field(old_block, "src")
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
    kept = keep_if_unused(universe, old_src, old_block)
    if kept:
        touched.append(kept)
    removed = drop_orphaned_proxy(old_src)
    log({"op": "remove", "entity": str(info.parent.relative_to(ROOT)), "index": args.index,
         "old_src": old_src, "touched": touched, "removed_proxy": removed})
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

    kept = None if args.insert else keep_if_unused(universe, old_src, old_block)
    if kept:
        touched.append(kept)

    removed = "" if (args.keep_old or args.insert) else drop_orphaned_proxy(old_src)

    log({"op": "apply", "entity": str(info.parent.relative_to(ROOT)), "index": args.index,
         "old_src": old_src, "new_src": new_src, "artwork": str(dest.relative_to(ROOT)),
         "touched": touched, "removed_proxy": removed, "prompt": args.prompt})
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

    p = sub.add_parser("generate", help="generate a candidate into data/inbox")
    p.add_argument("--entity", required=True)
    p.add_argument("--index", required=True, type=int)
    p.add_argument("--prompt", required=True)
    p.add_argument("--size", default="auto", choices=["auto", "1024x1024", "1024x1536", "1536x1024"])
    p.add_argument("--quality", default="high", choices=["low", "medium", "high"])
    p.add_argument("--ref", action="append", help="additional reference image (repeatable): a previous candidate or a style/shape reference")
    p.add_argument("--no-original", action="store_true", help="do not send the image being replaced as reference (recommended)")
    p.set_defaults(fn=cmd_generate)

    p = sub.add_parser("apply", help="store a candidate as artwork and rewrite the yaml")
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
