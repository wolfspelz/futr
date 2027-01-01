"""
FUTR social media preview

Picks content from data/ for social media posts, renders the pictures and writes the texts
for Instagram, Facebook, Pinterest, Threads and Reddit. It sends nothing itself: posting.py hands the next
post of each network to the run that posts it (posting.md).
What was published is in published.yaml: those posts are marked in the preview and take no day of the plan.

    python tools/social/social.py [--count 20] [--series 9] [--per-day 1] [--start YYYY-MM-DD]

Result in output/social-preview/ (ignored by git): index.html, posts.json, images/*.jpg

Rules
- A series is one universe, power or civilization. The series with the newest content comes first,
  the same universe does not come back within the next two series if there is another one.
  order.yaml names the pictures that open the plan, before the first series (first), universes or single
  civilizations or powers (universe/title) whose posts come after all others (last) and pictures of them that stay in the normal order (keep), each as a post of its own.
- A series opens with two pictures, then comes the poll, then statistics and pictures mixed, see PATTERN.
  Two pictures per statistic are the ideal. Where pictures are missing there are more statistics and polls instead.
- A statistic always shows four datapoints of one civilization (GROUP), one upright tile each, as 2 x 2.
  The first one is the profile of the civilization. The others are put together by
  topic, see THEMES. Every datapoint is shown at least once, some repeat so that each topic has four.
  A network that prefers wide pictures can get them side by side, e.g. (1600, 840, 0) in FORMATS.
- A picture comes with its caption and its description (description in the image block of the info.yaml, written
  when the picture is made). Older pictures have none: they get a paragraph of the site about the same thing, one
  that shares a name with the caption that no other paragraph has (see describe), or nothing.
  descriptions.yaml overrules both for single pictures: another text, or none.
- Every post opens with a question of its own from questions.yaml. Questions are written by looking at the
  picture or the values, never generated from a pattern. A post without an entry there has no question.
- A poll from polls.yaml stands before the first statistic of a series of the same civilization, at most every
  tenth post over all series (POLL_EVERY), more often in series with few pictures. It asks for one of
  our own values and does not say which one is ours, the statistics after it may show it. Format as refined for
  r/FUTRspace (compose_poll). Instagram and Threads have polls of their own (four options), the others get five
  options in the picture or text, without numbers, and are answered in the comments.
- Threads gets the picture of Instagram with a short text, its polls have no picture. Reddit (r/FUTRspace) gets the
  pictures like the other networks, as image posts with the text below. Its statistics and polls are text posts.
  Every Reddit post has a flair (REDDIT_FLAIR) and the universe in front of the title.
- Emblems, flags and seals are never posted (EMBLEM).
- Only own artwork is used (license CC BY-SA, author Heiner Wolf). Images of others never are,
  not even when their use on the website is permitted (Image Rights in CLAUDE.md).
- Texts are taken in the language they have on the site. Nothing is translated or rewritten, only
  shortened at the end of a sentence. Labels and questions follow the language of the text (en, de).
  A universe with `language` in its info.yaml has all its posts in that language.

Needs Pillow, PyYAML and Chrome or Edge (renders the datapoint tiles).
"""

import argparse
import datetime as dt
import html
import json
import math
import re
import shutil
import subprocess
import sys
import tempfile
from decimal import ROUND_HALF_UP, Decimal
from pathlib import Path
from urllib.parse import quote

import yaml
from PIL import Image

ROOT = Path(__file__).resolve().parents[2]
DATA = ROOT / "data"
UNIVERSES = DATA / "universes"
QUESTIONS = Path(__file__).with_name("questions.yaml")
POLLS = Path(__file__).with_name("polls.yaml")
ORDER = Path(__file__).with_name("order.yaml")
DESCRIPTIONS = Path(__file__).with_name("descriptions.yaml")
PUBLISHED = Path(__file__).with_name("published.yaml")
NETWORKS = ("instagram", "facebook", "pinterest", "threads", "reddit")
OUT = ROOT / "output" / "social-preview"
FONTS = ROOT / "src" / "futr" / "wwwroot" / "fonts"
SITE = "https://www.futr.space"

PATTERN = "IISIISIIS"  # I = image, S = statistic (a group of datapoints), the poll comes before the first S
EMBLEM = re.compile(r"emblem|\b(seal|flag|flagge|wappen|logo|glyph|aquila)\b", re.I)  # in file name or caption
REDDIT_FLAIR = {"image": "Picture", "statistic": "Datapoint", "poll": "Poll"}  # flairs of r/FUTRspace (subreddit.md)
POLL_EVERY = 10  # posts from one poll to the next, over all series
POLL_EVERY_FEW_PICTURES = 5  # the same in a series with less than two pictures per statistic
# texts about the number instead of the thing
ABOUT_VALUE = re.compile(r"\b(values?|datapoints?|metric|figures?|census|counts?|fallback|estimated?|calculat\w+|sources?|perrypedia|wookieepedia|werte?|geschätzt|schätzung\w*|berechn\w+|quellen?)\b|^\w+ \d", re.I)
# a paragraph that only makes sense after the one before it
FOLLOWS = re.compile(r"(this|these|those|it|its|they|their|he|she|his|her|but|also|however|here|there|then|dies\w*|es|sie|er|ihre?|seine?|doch|aber|auch|hier|dort|dann|damit|hinzu|zusätzlich)\b", re.I)
PAPER = "#0d2f63"
GROUP = 4  # datapoints per statistic
PROFILE = ("Profile", "Steckbrief", ["Population", "Techlevel", "Domain", "Government", "Kardashev", "Planets", "Reach", "Founding Date"])
THEMES = [  # name, German name, metrics of the topic, related metrics to fill up with (best first)
    ("Size", "Größe", ["Population", "Planets", "Star Systems", "Territory"], ["Species in Domain", "Domain", "Reach", "Location", "Kardashev"]),
    ("Military", "Militär", ["Warships", "Largest Warship", "Largest War Structure", "Years of Peace"], ["Techlevel", "Reach", "Territory", "Planets", "Population", "Government"]),
    ("Technology", "Technik", ["Techlevel", "Kardashev", "FTL Method", "Tech Summary"], ["FTL Date", "Spaceflight Date", "Largest Warship", "Largest War Structure", "Population"]),
    ("History", "Geschichte", ["Founding Date", "Spaceflight Date", "FTL Date", "First Contact Date", "Civilization Age"], ["Years of Peace", "Government", "Techlevel"]),
    ("State", "Staat", ["Government", "Domain", "Reach", "Species in Domain", "Location"], ["Civilization Age", "Founding Date", "Population", "Territory", "Planets"]),
    ("Inhabitants", "Bewohner", ["Bio Population", "Mech Population", "Virtual Population", "Embodied Population"], ["Population", "Species in Domain", "Planets"]),
    ("Megastructures", "Megastrukturen", ["Dyson Spheres", "Ringworlds", "Banks Orbitals"], ["Largest War Structure", "Kardashev", "Techlevel", "Star Systems"]),
]
FORMATS = {  # network: width, height, columns of tiles (0 = all side by side)
    "instagram": (1080, 1350, 2),  # 4:5
    "pinterest": (1000, 1500, 2),  # 2:3
    "facebook": (1080, 1350, 2),   # 4:5, large on phones
}
MONTHS = set("January February March April May June July August September October November December Januar Februar März Mai Juni Juli Oktober Dezember".split())
MAX_WIDTH = 1440
RATIO = (0.8, 1.91)  # what the Instagram feed accepts

CONFIDENCE = {
    "canon": ("Canon", 6), "semicanon": ("Semi-canon", 5), "calculated": ("Calculated", 4),
    "informedguess": ("Informed guess", 3), "calculatedguess": ("Calculated guess", 2), "wildguess": ("Wild guess", 1),
}
CONFIDENCE_DE = {"Canon": "Kanon", "Semi-canon": "Halbkanon", "Calculated": "Berechnet", "Informed guess": "Fundierte Schätzung",
                 "Calculated guess": "Berechnete Schätzung", "Wild guess": "Grobe Schätzung"}
LABELS = {
    "en": {"theme": "Topic", "source": "Sources", "more": "More", "bio": "Link in bio", "image": "Image",
           "vote": "Vote and explain in the comments.",
           "about": "I work on futr.space, where we collect statistics about fictional universes. How we got our value: {url}"},
    "de": {"theme": "Thema", "source": "Quellen", "more": "Mehr", "bio": "Link im Profil", "image": "Bild",
           "vote": "Stimm ab und begründe es in den Kommentaren.",
           "about": "Ich arbeite an futr.space, wo wir Statistiken über fiktive Universen sammeln. So sind wir auf die Werte gekommen: {url}"},
}


# ---------------------------------------------------------------- values, same rules as ValueFormat.cs

def parse(raw):
    s = re.sub(r"[,_\s]", "", str(raw if raw is not None else ""))
    try:
        v = float(s)
    except ValueError:
        return None
    return v if math.isfinite(v) else None


def fixed(v, digits):
    q = Decimal(repr(v)).quantize(Decimal(1).scaleb(-digits), ROUND_HALF_UP)
    s = f"{q:f}"
    return s.rstrip("0").rstrip(".") if "." in s else s


def grouped(v):
    return f"{int(fixed(v, 0)):,}".replace(",", "\u2009")


def scale_exponent(v):
    v = abs(v)
    if v < 1e6:
        return 0
    e = math.floor(math.log10(v))
    return e // 3 * 3 if v < 1e15 else e


def mantissa(m):
    return fixed(m, 0 if m >= 100 else 1 if m >= 10 else 2)


def readable(v):
    a, sign = abs(v), "\u2212" if v < 0 else ""
    if a < 1000:
        return sign + fixed(a, 3)
    if a < 1e6:
        return sign + grouped(a)
    e = scale_exponent(a)
    m = a / 10 ** e
    if a < 1e15:
        if round(m, 2) >= 1000 and e < 12:
            e, m = e + 3, a / 10 ** (e + 3)
        return f"{sign}{mantissa(m)} {['million', 'billion', 'trillion'][e // 3 - 2]}"
    if round(m, 2) >= 10:
        e, m = e + 1, a / 10 ** (e + 1)
    digits = mantissa(m)
    power = str(e).translate(str.maketrans("0123456789", "⁰¹²³⁴⁵⁶⁷⁸⁹"))
    return sign + ("" if digits == "1" else digits + " × ") + "10" + power


def is_unit(metric, unit):
    return str(metric.get("unit") or "").lower() == unit


def display(raw, metric, calendar):
    v = parse(raw)
    if metric.get("type") == "text" or v is None:
        return str(raw).strip()
    if is_unit(metric, "year"):
        a = abs(v)
        number = readable(a) if a >= 1e5 else fixed(a, 3)
        if v < 0 and calendar.get("before"):
            return f"{number} {calendar['before']}"
        return f"{chr(0x2212) if v < 0 else ''}{number} {calendar.get('after') or ''}".strip()
    return ("TL " if is_unit(metric, "tl") else "") + readable(v)


def ladder_max(metric):
    m = re.fullmatch(r"\s*([\d.]+)\s*[-–]\s*([\d.]+)\s*", str(metric.get("range") or ""))
    return float(m[2]) if m and float(m[1]) >= 1 else None


def unit_suffix(metric):
    top = ladder_max(metric)
    if top:
        return "/ " + readable(top)
    unit = str(metric.get("unit") or "")
    if unit.lower() in ("", "tl", "year") or unit.lower() in metric["id"].lower():  # "Species in Domain: 1 500 Species"
        return ""
    return unit


def position(v, lo, hi):
    if lo > 0 and v > 0 and hi / lo > 100:
        p = (math.log10(v) - math.log10(lo)) / (math.log10(hi) - math.log10(lo))
    else:
        p = (v - lo) / (hi - lo)
    return min(max(p, 0), 1) * 100


def level(metric, raw):
    """Symbol file and level name for a value."""
    table = metric.get("symbols") or {}
    for word in table.get("words") or []:
        if not word.get("match") or re.search(word["match"], str(raw), re.I):
            return word["symbol"], ""
    v, found = parse(raw), None
    if v is not None:
        if table.get("round"):
            v = float(fixed(v, 0))
        for lv in table.get("levels") or []:
            start = parse(lv.get("from"))
            if start is None or v >= start:
                found = lv
    return (found["symbol"], found.get("name") or "") if found else (table.get("typical") or "", "")


# ---------------------------------------------------------------- texts

def language(text):
    words = re.findall(r"[a-zäöüß]+", text.lower())
    de = sum(w in {"der", "die", "das", "und", "ist", "ein", "eine", "im", "von", "auf", "mit", "den", "des", "dem",
                   "einem", "einen", "einer", "über", "unter", "nicht", "zur", "wird", "bei", "aus", "für", "vor", "am"} for w in words)
    en = sum(w in {"the", "and", "of", "is", "a", "on", "with", "to", "by", "at", "for", "from", "its", "over"} for w in words)
    return "de" if de + 2 * bool(re.search("[äöüß]", text.lower())) > en else "en"


def paragraphs(markdown):
    """Plain paragraphs. Headings, tables, code, and text that only introduces a list or a table are left out."""
    result = []
    for block in re.split(r"\n\s*\n", (markdown or "").replace("\r", "").strip()):
        lines = [l.strip() for l in block.split("\n") if l.strip() and not l.strip().startswith("#")]
        if not lines or any(l.startswith(("|", "```", "- ", "* ", "+ ")) or re.match(r"\d+\. ", l) for l in lines):
            continue
        text = " ".join(lines)
        text = re.sub(r"!?\[([^\]]*)\]\([^)]*\)", r"\1", text)
        text = re.sub(r"<[^>]+>", "", text)
        text = re.sub(r"\*\*|__|`|(?<!\w)[*_](?=\S)|(?<=\S)[*_](?!\w)", "", text).strip()
        if text and not text.endswith(":"):
            result.append(text)
    return result


def shorten(text, limit):
    """Cuts at the end of a sentence if possible."""
    if len(text) <= limit:
        return text
    cut = text[:limit]
    ends = [m.end() for m in re.finditer(r"(?<=[^\s.\d][^\s.])[.!?](?=\s)", cut)]
    if ends and ends[-1] > limit * 0.35:
        return cut[:ends[-1]].strip()
    return cut[:limit - 1].rsplit(" ", 1)[0].rstrip(",;:–- ") + "…"


def prose(markdown):
    """Paragraphs without calculations, or all of them if there is nothing else."""
    every = paragraphs(markdown)
    return [p for p in every if not re.search(r"\s[=÷×≈]\s", p)] or every


def explanation(markdown, limit):
    text = ""
    for p in prose(markdown):
        if text and len(text) + len(p) + 2 > limit:
            break
        text = (text + "\n\n" + p).strip()
    return shorten(text, limit)


def hashtag(text):
    return "#" + "".join(w[:1].upper() + w[1:] for w in re.findall(r"\w+", re.sub(r"['’]", "", text)))


# ---------------------------------------------------------------- content

def load(path):
    data = yaml.safe_load(path.read_text(encoding="utf-8-sig")) or {}
    readme = path.parent / "readme.md"
    if readme.exists():
        data["readme"] = readme.read_text(encoding="utf-8-sig")
    return data


def slugify(name):
    return re.sub(r"[^a-z0-9]+", "-", name.lower()).strip("-")


def artwork_dates():
    """Day each artwork file was added, from git. Needs the full history (not a shallow clone)."""
    run = subprocess.run(["git", "-c", "core.quotepath=off", "log", "--diff-filter=AR", "-M", "--name-status",
                          "--format=@%as", "--", "data/universes"], cwd=ROOT, capture_output=True, encoding="utf-8", check=True)
    dates, renamed, day = {}, {}, ""
    for line in run.stdout.splitlines():  # newest first, a rename is seen before the file was added
        if line.startswith("@"):
            day = line[1:]
        elif "\t" in line:
            status, *names = line.split("\t")
            if status.startswith("R"):
                renamed[names[0]] = renamed.get(names[1], names[1])
            else:
                dates.setdefault(renamed.get(names[0], names[0]), day)
    return dates


def own(image):
    return ("/artwork/" in str(image.get("src")) and image.get("text")
            and str(image.get("author") or "").startswith("Heiner Wolf")
            and str(image.get("license") or "").startswith("CC BY-SA"))


def collect():
    metrics = {}
    for f in (DATA / "metrics").glob("*/info.yaml"):
        metrics[f.parent.name] = {**load(f), "id": f.parent.name}
    added = artwork_dates()
    series, problems = [], []

    for folder in sorted(p for p in UNIVERSES.iterdir() if p.is_dir() and p.name != "Sample Universe"):
        universe = load(folder / "info.yaml")
        entities = [("Civilization", f) for f in sorted(folder.glob("[!_]*/info.yaml"))]
        entities += [("Power", f) for f in sorted(folder.glob("_powers/*/info.yaml"))]
        entities += [("Universe", folder / "info.yaml")]
        for kind, f in entities:
            data = load(f)
            if kind != "Universe" and not data:
                continue
            name = f.parent.name
            page_id = name if kind == "Universe" else f"{folder.name} {name}"
            base = {"universe": str(universe.get("title") or folder.name), "kind": kind, "title": str(data.get("title") or name), "language": universe.get("language"),
                    "url": f"{SITE}/{kind}/{quote(page_id)}", "about": explanation(data.get("readme"), 320)}
            images, stats, texts = [], [], []
            for image in data.get("images") or []:
                if not own(image) or EMBLEM.search(f"{image['src']} {image['text']}"):
                    continue
                file = folder / "_artwork" / str(image["src"]).split("/artwork/")[1]
                if not file.exists():
                    problems.append(f"missing file: {file.relative_to(ROOT)}")
                    continue
                day = added.get(file.relative_to(ROOT).as_posix()) or str(data.get("created") or "")
                images.append({**base, "type": "image", "id": image["src"], "file": file, "day": day, "image": image})
            if kind == "Civilization":
                for g in sorted(f.parent.glob("*/info.yaml")):
                    metric, dp = metrics.get(g.parent.name), load(g)
                    texts += paragraphs(dp.get("readme"))
                    if metric and dp.get("value") is not None and paragraphs(dp.get("readme")) and len(str(dp["value"])) <= 140:
                        stats.append({"id": f"{page_id}/{metric['id']}", "day": str(dp.get("created") or ""), "dp": dp, "metric": metric,
                                      "calendar": universe.get("calendar") or {}, "lang": language(" ".join(paragraphs(dp["readme"])))})
                stats = [{**base, "type": "statistic", "id": f"{page_id}/{name}: " + ", ".join(p["metric"]["id"] for p in group), "theme": {"en": name, "de": german},
                          "day": max(p["day"] for p in group), "points": group} for name, german, group in themes(stats)]
            parent = folder / "_powers" / str(data.get("power")) / "info.yaml"
            if kind == "Civilization" and data.get("power") and parent.exists():
                texts = paragraphs(load(parent).get("readme")) + texts
            describe(images, prose(data.get("readme")), texts)
            if images or stats:
                series.append({**base, "images": images, "stats": stats})
    return series, problems


def themes(points):
    """The profile and the topics as (name, German name, GROUP datapoints), each datapoint at least once."""
    by_metric = {p["metric"]["id"]: p for p in points}
    if len(by_metric) < GROUP:
        return []
    everything = list(dict.fromkeys([m for m in PROFILE[2] if m in by_metric] + list(by_metric)))
    profile = everything[:GROUP]
    open_ = [m for m in by_metric if m not in profile]

    def fill(group, metrics, pool):
        for m in metrics:
            if len(group) < GROUP and m in pool and m not in group:
                group.append(m)
                if m in open_:
                    open_.remove(m)

    chosen = []
    for theme in THEMES:
        new = [m for m in theme[2] if m in open_]
        if new and sum(m in by_metric for m in theme[2]) >= 2:  # a single metric is no topic, it helps to fill up another one
            group = []
            fill(group, new, open_)
            chosen.append((theme, group))
    for theme, group in chosen:  # what was not shown yet comes before repetitions
        fill(group, theme[3], list(open_))
    while open_:  # the rest gets another post on its topic
        theme = next((t for t in THEMES if open_[0] in t[2]), THEMES[0])
        group = [open_.pop(0)]
        fill(group, theme[2], list(open_))
        chosen.append((theme, group))
    for theme, group in chosen:
        fill(group, theme[2] + theme[3] + everything, by_metric)
        order = {m: n for n, m in enumerate(theme[2] + theme[3])}
        group.sort(key=lambda m: order.get(m, 99))
    return [(name, german, [by_metric[m] for m in group])
            for name, german, group in [(*PROFILE[:2], profile)] + [(t[0], t[1], g) for t, g in chosen]]


def names(text):
    """Capitalized words, without the first one of a sentence: names of places, peoples, ships."""
    return {w for w in re.findall(r"(?<![.!?:] )(?<!^)\b[A-ZÄÖÜ][\w'’-]{3,}", text)} - {"Hälfte", "City", "Jahr", "Jahre", "Welt", "Welten", "Stadt", "Planet", "Planeten", "Schiffe"}


def pieces(texts, limit=300):
    """Cuts paragraphs into pieces of whole sentences. Pieces that only make sense after the one before are left out."""
    result = []
    for text in texts:
        piece = ""
        for sentence in re.split(r"(?<=[^\s.\d][^\s.][.!?])\s+(?=[A-ZÄÖÜ\"„])", text):
            if piece and (len(piece) + len(sentence) >= limit or (len(piece) > limit / 2 and not FOLLOWS.match(sentence))):
                result.append(piece)
                piece = ""
            piece = (piece + " " + sentence).strip()
        result.append(piece)
    return [shorten(p, limit) for p in result if len(p) >= 50 and not FOLLOWS.match(p)]


def describe(images, own_texts, other_texts):
    """Gives a picture a piece of text of the site if one is clearly about the same thing: it shares a name with the
    caption that no other piece has, or two names that only one other piece has. Every piece is used once.
    All other pictures get none. descriptions.yaml overrules this for single pictures (text, or empty for none)."""
    by_hand = (load(DESCRIPTIONS) if DESCRIPTIONS.exists() else {}) or {}
    texts = list(dict.fromkeys(pieces(own_texts) + [p for p in pieces(other_texts) if not ABOUT_VALUE.search(p)]))
    shared = {}
    for text in texts:
        for name in names(text):
            shared[name] = shared.get(name, 0) + 1
    taken = set()
    for image in images:
        caption = image["image"]["text"]
        if image["file"].name in by_hand:
            image["about_image"] = str(by_hand[image["file"].name] or "").strip()
            continue
        if str(image["image"].get("description") or "").strip():
            image["about_image"] = str(image["image"]["description"]).strip()
            continue
        title = {w[:5].lower() for w in re.findall(r"\w+", image["title"] + " " + image["universe"])}
        known = {w for w in names(caption) | set(caption.split()[:1]) if w[:5].lower() not in title and w not in MONTHS and w in shared}
        score = lambda t: sum(1 / shared[w] for w in known & names(t))
        best = max((t for t in texts if t not in taken), key=score, default="")
        image["about_image"] = best if best and score(best) >= 1 else ""
        taken.add(image["about_image"])


def has_range(dp):
    lo, hi = parse(dp.get("min")), parse(dp.get("max"))
    return lo is not None and hi is not None and hi > lo


def plan(series, count, length):
    """Newest series first, then the next one from another universe. An image used by several pages is posted once."""
    posts, used, recent = [], set(), []
    order = load(ORDER) if ORDER.exists() else {}
    last, keep, skip = set(order.get("last") or []), set(order.get("keep") or []), set(order.get("skip") or [])
    missing = skip - {i["file"].name for s in series for i in s["images"]}
    if missing:
        sys.exit(f"error: {ORDER.name}: skip: no own picture {', '.join(sorted(missing))}")
    for s in series:  # pictures that are not posted; their day still counts for the place of the series in the plan
        s["skipped"] = [i for i in s["images"] if i["file"].name in skip]
        s["images"] = [i for i in s["images"] if i["file"].name not in skip]
    for s in [s for s in series if s["universe"] in last or f'{s["universe"]}/{s["title"]}' in last]:
        s["late"] = True
        for image in [i for i in s["images"] if i["file"].name in keep]:
            s["images"].remove(image)
            series.append({**s, "late": False, "images": [image], "stats": [], "skipped": []})
    opening = []
    for name in order.get("first") or []:  # the pictures that open the plan, in the order of the file
        found = [i for s in sorted(series, key=lambda s: s["kind"] != "Civilization") for i in s["images"] if i["file"].name == name]
        if not found:
            sys.exit(f"error: {ORDER.name}: first: no own picture {name}")
        used.add(found[0]["id"])
        opening.append(found[0])
    posts += [{**item, "series": 0, "part": n, "parts": len(opening)} for n, item in enumerate(opening, 1)]
    while len(posts) < count:
        for s in series:
            s["images"] = [i for i in s["images"] if i["id"] not in used]
        open_ = [s for s in series if s["images"] or s["stats"]]
        if not open_:
            break
        fresh = [s for s in open_ if s["universe"] not in recent[-2:]] or open_
        # a series needs pictures, the day decides, then the more concrete page
        rank = {"Civilization": 2, "Power": 1, "Universe": 0}
        s = max(fresh, key=lambda s: (not s.get("late"), len(s["images"]) >= 3 or s.get("late") is False, max(i["day"] for i in s["images"] + s["stats"] + s.get("skipped", [])), rank[s["kind"]], len(s["images"]) + len(s.get("skipped", []))))
        recent.append(s["universe"])
        size = min(length, len(s["images"]) + len(s["stats"]))
        batch = []
        while len(batch) < size:
            want = PATTERN[len(batch) % len(PATTERN)]
            first, second = (s["images"], s["stats"]) if want == "I" else (s["stats"], s["images"])
            item = (first or second).pop(0)
            used.add(item["id"])
            batch.append(item)
        for n, item in enumerate(batch, 1):
            posts.append({**item, "series": len(recent), "part": n, "parts": len(batch)})
    return posts[:count]


# ---------------------------------------------------------------- polls

def load_polls():
    """Polls with their datapoint. The options must hold our value and what the rules in questions.md ask for."""
    polls = []
    for poll in yaml.safe_load(POLLS.read_text(encoding="utf-8")):
        universe, name = poll["page"].split("/")
        civ = UNIVERSES / universe / name
        metric = {**load(DATA / "metrics" / poll["metric"] / "info.yaml"), "id": poll["metric"]}
        dp, info = load(civ / poll["metric"] / "info.yaml"), load(UNIVERSES / universe / "info.yaml")
        five = poll["options"]
        poll["options"] = [o for o in five if o.get("only") != "five"]
        values, value = [o["value"] for o in poll["options"]], parse(dp["value"])
        top = ladder_max(metric)
        needed = {value} | ({v for v in (value - 1, value + 1) if 1 <= v <= top} if top else {parse(dp["min"]), parse(dp["max"])})
        where = f"{POLLS.name}, {poll['page']}/{poll['metric']}"
        if not 2 <= len(values) <= 4 or values != sorted(set(values)):
            sys.exit(f"error: {where}: two to four options, lowest first")
        if not needed <= set(values):
            sys.exit(f"error: {where}: options are missing {sorted(needed - set(values))}")
        lang = info.get("language") or language(" ".join(paragraphs(dp.get("readme"))))
        if {language(poll["question"]), language(" ".join(o["reason"] for o in poll["options"]))} != {lang}:
            sys.exit(f"error: {where}: question and options must be in the language of the datapoint ({lang})")
        if len(five) > 6 or [o["value"] for o in five] != sorted({o["value"] for o in five}):
            sys.exit(f"error: {where}: at most six options for Reddit, lowest first")
        if any(len(o["label"]) > 25 for o in poll["options"]):
            sys.exit(f"error: {where}: labels have at most 25 characters")
        polls.append({**poll, "five": five, "type": "poll", "id": f"{universe} {name}/{poll['metric']}: poll", "universe": str(info.get("title") or universe),
                      "kind": "Civilization", "title": str(load(civ / "info.yaml").get("title") or name), "day": str(dp.get("created") or ""),
                      "url": f"{SITE}/Civilization/{quote(f'{universe} {name}')}", "dp": dp, "metric": metric,
                      "calendar": info.get("calendar") or {}, "language": info.get("language"), "questions": [poll["question"]]})
    return polls


def add_polls(posts, polls):
    """Puts the next poll of a civilization before the first statistic of its series, if the last poll is far enough away.
    A series with few pictures gets polls more often, also before its other statistics."""
    result, open_, done, last = [], list(polls), set(), -POLL_EVERY
    few = {n for n in {p["series"] for p in posts}
           if sum({"image": 1, "statistic": -2}[p["type"]] for p in posts if p["series"] == n) < 0}
    for p in posts:
        if p["type"] == "statistic" and (p["series"] not in done or p["series"] in few):
            done.add(p["series"])
            poll = next((x for x in open_ if x["url"] == p["url"]), None)
            if poll and len(result) - last >= (POLL_EVERY_FEW_PICTURES if p["series"] in few else POLL_EVERY):
                open_.remove(poll)
                last = len(result)
                result.append({**poll, "series": p["series"], "part": 0, "parts": p["parts"]})
        result.append(p)
    return result


def compose_poll(post):
    """Format of the polls refined for r/FUTRspace (first-posts.md): title with the universe, what we have to work with,
    the options with their reasons, what counts and "Vote and explain in the comments."
    No link to the civilization and no sources, both would show which value is ours."""
    lang = post.get("language") or language(post["question"])
    t = LABELS[lang]
    title = f"{post['universe']}: {post['question']}"
    intro, note = post.get("intro", ""), post.get("note", "")
    vote = " ".join(x for x in (t["vote"], post.get("ask", "")) if x)
    tags = [hashtag(post["universe"]), "#scifi", "#worldbuilding", "#FUTR"]

    def join(*parts):
        return "\n\n".join(p for p in parts if p)

    def reasons(options, mark):  # every option once, with its reason where there is one
        bold = (lambda s: s) if mark == "▪" else (lambda s: f"**{s}**")
        return "\n".join(f"{mark} {bold(o['label'])}" + (f": {o['reason']}" if o.get("reason") else "") for o in options)

    def numbered(options):  # no numbers: people answer with the value itself
        return "\n".join(f"- {o['label']}" for o in options)

    def threads():
        for parts in ((title, intro, note), (title, intro), (title,)):
            if len(text := join(*parts)) <= 500:
                return text
        return shorten(title, 500)

    pin = join(title, intro, numbered(post["five"]), vote)
    if len(pin) > 500:
        pin = join(title, numbered(post["five"]), vote)
    return {
        "lang": lang, "alt": f"{post['metric']['id']}: {post['question']} " + ", ".join(o["label"] for o in post["options"]),
        "threads": {"text": threads(), "poll": [o["label"] for o in post["options"]]},
        "reddit": {"title": title, "flair": REDDIT_FLAIR["poll"], "text": join(intro, reasons(post["five"], "-"), note, vote)},
        "instagram": {"text": join(title, intro, reasons(post["options"], "▪"), note, f"{t['more']}: futr.space ({t['bio']})", " ".join(tags)),
                      "poll": [o["label"] for o in post["options"]]},
        "facebook": {"text": join(title, intro, reasons(post["five"], "▪"), note, vote, " ".join(tags[:3]))},
        "pinterest": {"board": post["universe"], "title": shorten(title, 100), "url": SITE, "text": pin},
    }


# ---------------------------------------------------------------- posts

def compose(post, question=""):
    de_title = post["title"] if post["title"] == post["universe"] else f"{post['title']} · {post['universe']}"
    tags = [hashtag(post["universe"])]
    if post["kind"] != "Universe":
        tags.append(hashtag(re.sub(r"\s*\(.*?\)|\s+(M\d+|[\d\s-]+( [A-Z]{2,3})?)$", "", post["title"])))
    tags += ["#history" if post["universe"] == "Reality" else "#scifi"]

    if post["type"] == "image":
        image = post["image"]
        lang = post.get("language") or language(image["text"])
        t = LABELS[lang]
        head, middle = image["text"].strip(), [post.get("about_image", "")]
        credit = f"{t['image']}: {image['author']}, {image['license']}"
        tags += ["#AIart"] if "generated" in image["author"] else []
        alt = head
        pin_title = head
    else:
        points = post["points"]
        about = language(post["about"])  # decides if both languages are equally frequent
        lang = post.get("language") or max((about, "de" if about == "en" else "en"), key=[p["lang"] for p in points].count)
        t = LABELS[lang]
        head = f"{de_title}\n{t['theme']}: {post['theme'][lang]}"
        short, long, sources = [], [], []
        for p in points:
            dp, metric = p["dp"], p["metric"]
            line = f"{metric['id']}: {display(dp['value'], metric, p['calendar'])} {unit_suffix(metric)}".strip()
            name = level(metric, dp["value"])[1]
            line += f" ({name})" if name else ""
            facts = []
            if has_range(dp):
                facts.append(f"Min {display(dp['min'], metric, p['calendar'])} · Max {display(dp['max'], metric, p['calendar'])}")
            conf = CONFIDENCE.get(str(dp.get("confidence") or "").lower())
            if conf:
                facts.append(CONFIDENCE_DE[conf[0]] if lang == "de" else conf[0])
            short.append(line)
            long.append("\n".join(x for x in ("▪ " + line, " · ".join(facts), shorten(prose(dp["readme"])[0], 240)) if x))
            sources += [str(x["text"]) for x in dp.get("references") or [] if isinstance(x, dict) and x.get("text")][:1]
        if post["theme"]["en"] == PROFILE[0] and post["about"] and language(post["about"]) == lang:
            long.insert(0, post["about"])  # the profile introduces the civilization
        middle = long
        credit = f"{t['source']}: {'; '.join(list(dict.fromkeys(sources))[:3])}" if sources else ""
        tags.append("#worldbuilding")
        alt = f"{de_title}, {post['theme'][lang]}. " + ". ".join(short)
        pin_title = f"{post['title']}, {post['theme'][lang]}: " + ", ".join(p["metric"]["id"] for p in points)
    tags = [x for x in tags if not x[1:].isdigit()]  # "#2023" is no hashtag
    tags = list(dict.fromkeys(tags + ["#FUTR"]))[:5]  # Instagram takes five

    def join(*parts):
        return "\n\n".join(p for p in parts if p)

    body = [head, de_title, *middle] if post["type"] == "image" else [head, *middle]
    pin_body = [de_title, *middle] if post["type"] == "image" else [head, "\n".join(short)]
    # Reddit: the question is the title, with the universe in front like all titles on r/FUTRspace
    asked = question or pin_title
    reddit = {"title": shorten(asked if asked.startswith(post["universe"]) else f"{post['universe']}: {asked}", 300), "flair": REDDIT_FLAIR[post["type"]]}
    if post["type"] == "statistic":
        points = [re.sub(r"^▪ (.*)", r"**\1**", text).replace("\n", "  \n") for text in middle]
        reddit["text"] = join(f"**{de_title}, {post['theme'][lang]}**", *points, credit, t["about"].format(url=post["url"]))
    else:  # an image post with the text below the picture
        reddit["text"] = join(f"**{head}**", de_title, *middle, credit, f"{t['more']}: {post['url']}")
    short_end = join(credit if post["type"] == "image" else "", post["url"])

    def fitted(limit):
        """The text shortened to the limit, the question kept whole behind it."""
        return join(shorten(join(*pin_body), max(limit - len(question) - 2, 40)), question)

    # order: caption, civilization and universe, description, then the question, then credit, link and tags
    return {
        "lang": lang, "alt": alt, "reddit": reddit,
        "threads": {"text": join(fitted(496 - len(short_end)), short_end)},
        "instagram": {"text": join(*body, question, credit, f"{t['more']}: futr.space ({t['bio']})", " ".join(tags))},
        "facebook": {"text": join(*body, question, credit, f"{t['more']}: {post['url']}", " ".join(tags[:3]))},
        "pinterest": {"board": post["universe"], "title": shorten(pin_title, 100), "url": post["url"],
                      "text": join(fitted(480 - len(credit)), credit)},
    }


# ---------------------------------------------------------------- pictures

def save_artwork(source, target):
    with Image.open(source) as im:
        im = im.convert("RGBA")
        if im.width > MAX_WIDTH:
            im = im.resize((MAX_WIDTH, round(im.height * MAX_WIDTH / im.width)), Image.LANCZOS)
        w, h = im.size  # pad what the Instagram feed would refuse
        size = (max(w, math.ceil(h * RATIO[0])), max(h, math.ceil(w / RATIO[1])))
        canvas = Image.new("RGBA", size, PAPER)
        canvas.alpha_composite(im, ((size[0] - w) // 2, (size[1] - h) // 2))
        canvas.convert("RGB").save(target, quality=90, optimize=True)


def tile_html(point):
    dp, metric, cal = point["dp"], point["metric"], point["calendar"]
    esc = html.escape
    symbol, name = level(metric, dp["value"])
    svg = DATA / "metrics" / metric["id"] / f"{symbol}.svg"
    drawing = svg.read_text(encoding="utf-8-sig") if symbol and svg.exists() else ""
    value, unit = display(dp["value"], metric, cal), unit_suffix(metric)
    text = metric.get("type") == "text" or parse(dp["value"]) is None
    bar = ""
    if has_range(dp):
        v, lo, hi = parse(dp["value"]), parse(dp["min"]), parse(dp["max"])
        bar = (f'<div class="range"><div class="bar"><i style="left:{position(v, lo, hi):.1f}%"></i></div>'
               f'<div class="ends"><span>MIN<br>{esc(display(dp["min"], metric, cal))}</span><span>MAX<br>{esc(display(dp["max"], metric, cal))}</span></div></div>')
    label, meter = CONFIDENCE.get(str(dp.get("confidence") or "").lower(), ("Unknown", 0))
    dots = "".join(f'<b class="{"on" if i < meter else ""}"></b>' for i in range(6))
    if name and ladder_max(metric):  # a scale: the meaning of the level is the information, the number comes after it
        return f"""<article>{drawing}<h1>{esc(metric['id'])}</h1><div class="value text level">{esc(name)}</div>
<div class="name">{esc(value)} {esc(unit)}</div>{bar}
<div class="conf"><span>{dots}</span>{esc(label)}</div></article>"""
    return f"""<article>{drawing}<h1>{esc(metric['id'])}</h1><div class="value{' text' if text else ''}">{esc(value)}</div>
{f'<div class="unit">{esc(unit)}</div>' if unit else ''}{f'<div class="name">{esc(name)}</div>' if name else ''}{bar}
<div class="conf"><span>{dots}</span>{esc(label)}</div></article>"""


def scale_html(metric, values, calendar, roomy=False):
    """All symbols of the metric, then a logarithmic scale from the power of ten below the lowest option to the one above
    the highest, widened until at least three symbols stand on it. Each symbol hangs at the value where its level starts,
    a dashed line leads down to the scale. The options span the band with MIN, MAX and a question mark."""
    esc, folder = html.escape, DATA / "metrics" / metric["id"]
    steps = [(parse(lv.get("from")), str(lv["symbol"])) for lv in (metric.get("symbols") or {}).get("levels") or []]
    steps = [(v, s) for v, s in steps if v is not None and (folder / f"{s}.svg").is_file()]
    svg = {s: (folder / f"{s}.svg").read_text(encoding="utf-8-sig") for _, s in steps}
    vmin, vmax = min(values), max(values)
    lo, hi = 10 ** math.floor(math.log10(vmin)), 10 ** (math.floor(math.log10(vmax)) + 1)
    inside = lambda: [(v, s) for v, s in steps if lo <= v <= hi and v > 0]
    while len(inside()) < 3:
        if any(0 < v < lo for v, _ in steps):
            lo /= 10
        elif any(v > hi for v, _ in steps):
            hi *= 10
        else:
            break
    x = lambda v: (math.log10(v) - math.log10(lo)) / (math.log10(hi) - math.log10(lo)) * 100
    level_end = {s: (steps[i + 1][0] if i + 1 < len(steps) else math.inf) for i, (_, s) in enumerate(steps)}
    hit = lambda v, s: v <= vmax and level_end[s] > vmin  # the level shares values with the options
    shown = {s for _, s in inside()}
    row = "".join(f'<span class="{"on" if s in shown else ""}">{svg[s]}</span>' for _, s in steps)
    hang = "".join(f'<div class="mark{" hit" if hit(v, s) else ""}" style="left:{x(v):.2f}%">{svg[s]}<small>{esc(readable(v))}</small><i></i></div>'
                   for v, s in inside())
    a, b_ = x(vmin), x(vmax)
    ends = [esc(display(v, metric, calendar)) for v in (vmin, vmax)]
    unit = esc(unit_suffix(metric))
    mid = (a + b_) / 2  # one label under the band, kept inside the scale
    place = f"left:{a:.2f}%" if mid < 25 else f"right:{100 - b_:.2f}%" if mid > 75 else f"left:{mid:.2f}%;transform:translateX(-50%)"
    room = " roomy" if roomy else ""  # without the options below there is room for larger drawings
    return (f'<div class="allsigns{room}">{row}</div><div class="scale{room}"><div class="marks">{hang}</div>'
            f'<div class="axis"><b style="left:{a:.2f}%;width:{b_ - a:.2f}%">?</b></div>'
            f'<div class="minmax"><span style="{place}">{ends[0]} – {ends[1]}</span></div>'
            + (f'<div class="unit">{unit}</div>' if unit else "") + '</div>')


def poll_html(post, network):
    """The datapoint without our value: levels with their symbols on a scale, else min and max."""
    esc, metric = html.escape, post["metric"]

    def drawing(value):
        svg = DATA / "metrics" / metric["id"] / f"{level(metric, value)[0]}.svg"
        return svg.read_text(encoding="utf-8-sig") if svg.is_file() else ""

    own_poll = network == "instagram"  # the network shows the options itself, at most four
    options = post["options"] if own_poll else post["five"]  # the others are answered in the comments with the value
    values = [o["value"] for o in options]
    if ladder_max(metric) or metric.get("range"):  # scales like Techlevel or Kardashev: tiles, never the logarithmic scale
        what = f'<div class="levels{"" if len(options) < 5 else " five"}">' + "".join(
            f'<div>{drawing(o["value"])}<b>{esc(level(metric, o["value"])[1] or o["value"])}</b><span>{esc(display(o["value"], metric, post["calendar"]) + " " + unit_suffix(metric))}</span></div>'
            for n, o in enumerate(options, 1)) + "</div>"
    else:
        what = scale_html(metric, values, post["calendar"], roomy=own_poll)
        if not own_poll:
            what += '<div class="options">' + "".join(f'<div>{esc(o["label"])}</div>' for o in options) + "</div>"
    return f'<main class="poll"><h1>{esc(metric["id"])}</h1><p>{esc(post["question"])}</p>{what}</main>'


def sheet_html(post, network):
    w, h, columns = FORMATS[network]
    esc = html.escape
    if post["type"] == "poll":
        return (f'<section style="width:{w}px;height:{h}px"><header><div><small>{esc(post["universe"])}</small><h2>{esc(post["title"])}</h2></div>'
                f'<div class="topic"><em>futr.space</em><h3>{"Umfrage" if post["lang"] == "de" else "Poll"}</h3></div></header>{poll_html(post, network)}</section>')
    return (f'<section style="width:{w}px;height:{h}px"><header><div><small>{esc(post["universe"])}</small><h2>{esc(post["title"])}</h2></div><div class="topic"><em>futr.space</em><h3>{esc(post["theme"]["en"])}</h3></div></header>'
            f'<main class="grid" style="grid-template-columns:repeat({columns or GROUP},minmax(0,1fr))">{"".join(tile_html(p) for p in post["points"])}</main></section>')


def browser():
    for name in ("google-chrome", "chromium", "chromium-browser", "chrome", "msedge"):
        if shutil.which(name):
            return shutil.which(name)
    for path in (r"C:\Program Files\Google\Chrome\Application\chrome.exe",
                 r"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe"):
        if Path(path).exists():
            return path
    sys.exit("error: Chrome or Edge is needed to render the datapoint tiles")


def render_statistics(jobs):
    """Several sheets stand below each other on one page: one browser run, then cut apart. A job is (post, network, target)."""
    faces = "".join(f'@font-face{{font-family:"{family}";font-weight:400 600;src:url("{(FONTS / file).as_uri()}");{rng}}}'
                    for family, file, rng in (
                        ("Jost", "jost-latin-ext.woff2", "unicode-range:U+0100-02BA,U+1E00-1E9F;"), ("Jost", "jost-latin.woff2", "unicode-range:U+0000-00FF,U+2000-206F,U+2212;"),
                        ("JetBrains Mono", "jetbrains-mono-latin.woff2", "unicode-range:U+0000-00FF,U+2000-206F,U+2212;")))
    css = faces + f"""*{{box-sizing:border-box;margin:0}}body{{background:{PAPER}}}
section{{padding:34px;overflow:hidden;color:#eaf3ff;font-family:Jost,sans-serif;display:flex;flex-direction:column;gap:26px;
background:repeating-linear-gradient(0deg,rgba(210,228,255,.07) 0 1px,transparent 1px 27px),repeating-linear-gradient(90deg,rgba(210,228,255,.07) 0 1px,transparent 1px 27px),{PAPER}}}
header{{display:flex;justify-content:space-between;align-items:flex-end;gap:24px}}em,small{{font:500 28px "JetBrains Mono",monospace;color:#8fe8ff}}
.topic{{text-align:right}}h3{{font-size:42px;font-weight:400;line-height:1.2;color:#ffd27a}}
small{{letter-spacing:.08em;text-transform:uppercase}}h2{{font-size:50px;font-weight:500;line-height:1.1}}
.grid{{flex:1;min-height:0;display:grid;grid-auto-rows:minmax(0,1fr);gap:20px}}
article{{min-width:0;min-height:0;overflow:hidden;border:2px solid rgba(234,243,255,.55);padding:26px;display:flex;flex-direction:column;background:rgba(9,34,72,.45)}}
article svg{{width:120px;height:120px;color:#8fe8ff;flex:none;margin-bottom:auto}}h1{{font-size:36px;font-weight:400;line-height:1.15;color:rgba(234,243,255,.78);margin-top:14px}}
.value{{font-size:84px;font-weight:600;line-height:1.08;margin-top:4px;white-space:nowrap}}.value.text{{font-size:54px;white-space:normal;overflow-wrap:break-word}}.value.level{{font-size:68px;line-height:1.05}}
.unit{{font-size:32px;color:rgba(234,243,255,.78)}}.name{{font-size:34px;line-height:1.15;color:#ffd27a;margin-top:4px}}
.range{{margin-top:26px}}.bar{{height:20px;border:2px solid #eaf3ff;position:relative;background:repeating-linear-gradient(45deg,rgba(234,243,255,.3) 0 2px,transparent 2px 11px)}}
.bar i{{position:absolute;top:-12px;bottom:-12px;width:8px;margin-left:-4px;background:#ffd27a}}
.ends{{display:flex;justify-content:space-between;margin-top:18px;font:500 25px/1.25 "JetBrains Mono",monospace}}.ends span+span{{text-align:right}}
.conf{{margin-top:auto;padding-top:20px;font:500 26px "JetBrains Mono",monospace;display:flex;flex-wrap:wrap;gap:4px 12px;align-items:center}}
.poll{{flex:1;min-height:0;border:2px solid rgba(234,243,255,.55);padding:44px;display:flex;flex-direction:column;background:rgba(9,34,72,.45)}}
.poll h1{{margin:0;font-size:44px;color:#ffd27a}}.poll p{{font-size:56px;line-height:1.2;font-weight:500;margin:14px 0 auto}}.poll p:has(+.allsigns){{margin-bottom:0}}.poll svg{{width:170px;height:170px;color:#8fe8ff}}
.allsigns{{display:flex;flex-wrap:wrap;gap:10px 18px;margin:auto 0}}.allsigns svg{{width:64px;height:64px;color:rgba(234,243,255,.35)}}.allsigns .on svg{{color:#8fe8ff}}
.scale{{margin:0 60px}}.marks{{position:relative;height:250px}}.mark{{position:absolute;bottom:0;top:0;width:130px;margin-left:-65px;display:flex;flex-direction:column;align-items:center}}
.mark svg{{width:120px;height:120px;color:rgba(234,243,255,.5);flex:none}}.mark.hit svg{{color:#8fe8ff}}.mark small{{text-transform:none;white-space:nowrap;font-size:26px;margin-top:6px;color:rgba(234,243,255,.75)}}.mark.hit small{{color:#8fe8ff}}
.mark i{{flex:1;border-left:3px dashed rgba(143,232,255,.6);margin-top:6px}}
.axis{{position:relative;height:34px;border-top:3px solid #eaf3ff;margin-top:-17px}}.axis b{{position:absolute;top:-17px;height:34px;border:2px solid #ffd27a;background:repeating-linear-gradient(45deg,rgba(255,210,122,.35) 0 2px,transparent 2px 11px);
color:#ffd27a;font:600 28px/30px "JetBrains Mono",monospace;text-align:center}}
.minmax{{position:relative;height:44px;margin-top:-6px;font:500 30px "JetBrains Mono",monospace;color:#ffd27a}}.minmax span{{position:absolute;top:0;white-space:nowrap}}
.allsigns.roomy svg{{width:92px;height:92px}}.scale.roomy .marks{{height:360px}}.scale.roomy .mark{{width:190px;margin-left:-95px}}.scale.roomy .mark svg{{width:180px;height:180px}}.scale.roomy .mark small{{font-size:30px}}
.scale .unit{{text-align:center;font:500 28px "JetBrains Mono",monospace;color:rgba(234,243,255,.75);margin-top:4px}}
.options{{display:grid;grid-template-columns:1fr 1fr;gap:18px;margin-top:38px}}.options div{{border:2px solid rgba(234,243,255,.55);padding:16px 20px;font-size:38px;white-space:nowrap}}.options b{{color:#ffd27a;margin-right:16px}}
.levels{{display:grid;grid-template-columns:1fr 1fr;gap:26px;margin-top:30px}}.levels div{{border:2px solid rgba(234,243,255,.55);padding:20px;display:flex;flex-direction:column}}
.levels.five{{grid-template-columns:1fr 1fr 1fr;gap:18px}}.levels.five svg{{width:96px;height:96px}}.levels.five b{{font-size:42px}}.levels.five span{{font-size:28px}}
.levels svg{{width:140px;height:140px}}.levels b{{font-size:56px;font-weight:600;line-height:1.15;margin-top:8px}}.levels span{{font-size:36px;color:#ffd27a;line-height:1.15}}
.conf b{{display:inline-block;width:14px;height:22px;margin-right:5px;border:2px solid #ffd27a;vertical-align:-3px}}.conf b.on{{background:#ffd27a}}"""
    # long values get a smaller font until the tile holds them
    fit = """<script>document.fonts.ready.then(()=>document.querySelectorAll('article').forEach(a=>{const v=a.querySelector('.value');
let s=parseFloat(getComputedStyle(v).fontSize);while(s>24&&(v.scrollWidth>v.clientWidth||a.scrollHeight>a.clientHeight))v.style.fontSize=(s-=2)+'px'}))</script>"""
    exe = browser()
    while jobs:
        chunk, height = [], 0
        while jobs and (not chunk or height + FORMATS[jobs[0][1]][1] <= 12000):  # browsers limit the height of a picture
            chunk.append((*jobs[0], height))
            height += FORMATS[jobs[0][1]][1]
            jobs = jobs[1:]
        # ignore_cleanup_errors: on Windows the browser may still hold its profile for a moment
        with tempfile.TemporaryDirectory(ignore_cleanup_errors=True) as tmp:
            page, shot = Path(tmp) / "sheets.html", Path(tmp) / "sheets.png"
            page.write_text(f'<!doctype html><meta charset="utf-8"><style>{css}</style>' + "".join(sheet_html(p, net) for p, net, *_ in chunk) + fit, encoding="utf-8")
            # 200 px extra: headless windows show a little less than their size
            run = subprocess.run([exe, "--headless=new", "--disable-gpu", "--hide-scrollbars", "--no-first-run", "--allow-file-access-from-files",
                                  "--virtual-time-budget=3000", f"--user-data-dir={Path(tmp) / 'profile'}",
                                  f"--window-size={max(f[0] for f in FORMATS.values())},{height + 200}",
                                  f"--screenshot={shot}", page.as_uri()], capture_output=True, timeout=120)
            if not shot.exists():
                sys.exit("error: browser made no screenshot\n" + run.stderr.decode(errors="replace")[-800:])
            with Image.open(shot) as im:
                for _, net, target, top in chunk:
                    w, h, _ = FORMATS[net]
                    im.crop((0, top, w, top + h)).convert("RGB").save(target, quality=92, optimize=True)


# ---------------------------------------------------------------- preview page

def preview_html(posts):
    esc = html.escape
    cards, last = [], 0
    for p in posts:
        if p["series"] != last:
            last = p["series"]
            cards.append(f'<h2>Start: Bilder <small>{p["parts"]} Beiträge</small></h2>' if last == 0 else
                         f'<h2>Serie {last}: {esc(p["title"])} <small>{esc(p["universe"])} · {p["parts"]} Beiträge</small></h2>')
        tabs = ""
        for n, net in enumerate(NETWORKS):
            d = p[net]
            if not d:
                continue
            out = p["published"].get(net)
            mark = (f' <a class="out" href="{esc(out["url"])}">veröffentlicht {esc(out["date"])}</a>' if out
                    else ' <span class="open">offen</span>' if p["published"] else "")
            note = f'<p class="note">{esc(out.get("by") or "")}{" · " if out.get("by") and out.get("note") else ""}{esc(out.get("note") or "")}</p>' if out else ""
            extra = ('<div class="vote">' + "".join(f"<span>{esc(o)}</span>" for o in d["poll"]) + "</div>") if d.get("poll") else ""
            extra += f'<dl><dt>Titel</dt><dd>{esc(d["title"])}</dd><dt>Flair</dt><dd>{esc(d["flair"])}</dd></dl>' if net == "reddit" else ""
            extra += f'<dl><dt>Board</dt><dd>{esc(d["board"])}</dd><dt>Titel</dt><dd>{esc(d["title"])}</dd><dt>Link</dt><dd>{esc(d["url"])}</dd></dl>' if net == "pinterest" else ""
            tabs += (f'<details name="{p["type"]}{p["number"]}" {"open" if n == 0 else ""}><summary>{net.capitalize()} <small>{len(d["text"])} Zeichen</small>{mark}</summary>'
                     f'{note}{extra}<pre>{esc(d["text"])}</pre></details>')
        pictures = {}
        for net in ("instagram", "pinterest", "facebook", "threads", "reddit"):
            if "picture" not in p[net]:
                continue
            pictures.setdefault(p[net]["picture"], []).append(net.capitalize())
        shown = "".join(f'<a href="{src}"><img src="{src}" alt="{esc(p["alt"])}" loading="lazy"><small>{", ".join(nets)}</small></a>' for src, nets in pictures.items())
        asked = "".join(f"<li>{esc(q)}</li>" for q in p["questions"])
        asked = f'<div class="ask"><ol>{asked}</ol></div>' if asked else '<div class="ask">Frage fehlt noch</div>'
        kind = {"image": "Bild", "statistic": "Statistic", "poll": "Umfrage"}[p["type"]]
        part = "Umfrage der Serie" if p["type"] == "poll" else f"Teil {p['part']}/{p['parts']}"
        name = f"{kind} {p['number']}" if p["type"] == "poll" else f"{p['number']}. {kind}"
        state = (f'veröffentlicht {p["date"]} auf ' + ", ".join(n.capitalize() for n in NETWORKS if n in p["published"])) if p["published"] else f'geplant {p["date"]}'
        cards.append(f'<article{" class=done" if p["published"] else ""}><div class="pics">{shown}</div><div>'
                     f'<h3>{name} <small>{state} · {part} · {p["lang"].upper()}</small></h3>{asked}{tabs}</div></article>')
    return """<!doctype html><html lang="de"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>FUTR Social Preview</title>
<style>body{font:16px/1.5 system-ui,sans-serif;margin:0 auto;max-width:1060px;padding:24px 16px;background:#f3f6fb;color:#0d2f63}h1{margin:0}h2{margin:44px 0 12px}small{font-weight:400;opacity:.7}
article{display:grid;grid-template-columns:minmax(0,5fr) minmax(0,6fr);gap:22px;background:#fff;border:1px solid #c7d3e6;border-radius:8px;padding:18px;margin:14px 0}
.ask{background:#fff3d6;border-radius:6px;padding:10px 14px;margin:0 0 10px}.ask ol{margin:0;padding-left:20px}.ask li{opacity:.65}.ask li:first-child{font-weight:600;opacity:1}
.vote{display:grid;gap:6px;margin:6px 0 10px}.vote span{border:1px solid #9db3d3;border-radius:20px;padding:5px 14px}
.pics{display:flex;flex-wrap:wrap;gap:12px;align-content:start}.pics a{flex:1 1 40%;color:inherit;text-decoration:none}.pics a:nth-child(3){flex-basis:100%}img{width:100%;border-radius:4px;display:block}h3{margin:0 0 8px}summary{cursor:pointer;font-weight:600;padding:6px 0}details{border-top:1px solid #dde5f1}
pre{white-space:pre-wrap;overflow-wrap:anywhere;font:inherit;margin:4px 0 12px}dl{display:grid;grid-template-columns:auto 1fr;gap:2px 12px;margin:4px 0}dt{opacity:.7}dd{margin:0;overflow-wrap:anywhere}
article.done{border-color:#2e8b57;border-left-width:6px}.out{color:#1d6b40;font-weight:600;margin-left:8px}.open{color:#a4610a;margin-left:8px}.note{font-size:.85em;opacity:.75;margin:0 0 6px}
@media(max-width:720px){article{grid-template-columns:minmax(0,1fr)}}</style>
<h1>FUTR Social Preview</h1><p>Vorschau des Plans. Was veröffentlicht ist, steht in published.yaml und ist hier grün markiert. """ + f"{sum(p['type'] != 'poll' for p in posts)} Beiträge und {sum(p['type'] == 'poll' for p in posts)} Umfragen, {sum(bool(p['published']) for p in posts)} davon veröffentlicht.</p>" + "".join(cards) + "</html>"


def post_key(p):
    """Name of a post in questions.yaml and published.yaml: the artwork file name of a picture, else the id."""
    return p["id"].rsplit("/", 1)[-1] if p["type"] == "image" else p["id"]


def load_published():
    """published.yaml as {key: {network: {date, url, by, note}}}, dates as ISO strings."""
    data = (yaml.safe_load(PUBLISHED.read_text(encoding="utf-8")) if PUBLISHED.exists() else None) or {}
    for key, nets in data.items():
        for net, entry in (nets or {}).items():
            known = net in NETWORKS or net.startswith("facebook-")  # facebook-<key>: a group of posting.yaml
            if not known or not isinstance(entry, dict) or not entry.get("date") or not entry.get("url"):
                sys.exit(f"{PUBLISHED.name}: {key}, {net}: needs a network of {', '.join(NETWORKS)} with date and url")
            entry["date"] = str(entry["date"])
    return {str(k): v or {} for k, v in data.items()}


def main():
    ap = argparse.ArgumentParser(description="Preview of social media posts. Sends nothing, see posting.py.")
    ap.add_argument("--count", type=int, default=20)
    ap.add_argument("--series", type=int, default=9, help="posts per series")
    ap.add_argument("--per-day", type=int, default=1)
    ap.add_argument("--start", type=dt.date.fromisoformat, default=dt.date.today() + dt.timedelta(days=1))
    args = ap.parse_args()
    if min(args.count, args.series, args.per_day) < 1:
        ap.error("count, series and per-day must be at least 1")

    series, problems = collect()
    posts = add_polls(plan(series, args.count, args.series), load_polls())
    pictures = OUT / "images"
    pictures.mkdir(parents=True, exist_ok=True)
    for old in pictures.glob("*.jpg"):
        old.unlink()

    sheets = []
    questions = yaml.safe_load(QUESTIONS.read_text(encoding="utf-8"))
    numbers = {"poll": 0, "post": 0}
    published = load_published()
    planned = 0  # posts that still need a day
    for p in posts:
        p["key"] = post_key(p) if p["type"] != "poll" else str(p.get("id") or "")
        p["published"] = published.get(p["key"], {})
        if p["published"]:
            p["date"] = min(e["date"] for e in p["published"].values())  # the first day it went out
        else:
            p["date"] = (args.start + dt.timedelta(days=planned // args.per_day)).isoformat()
            planned += 1
        kind = "poll" if p["type"] == "poll" else "post"
        numbers[kind] += 1
        p["number"] = numbers[kind]  # polls are counted on their own
        if kind == "poll":
            p.update(compose_poll(p))
            for net, size in FORMATS.items():
                target = pictures / f"poll-{p['number']:02d}-{net}.jpg"
                sheets.append((p, net, target))
                p[net]["picture"] = f"images/{target.name}"
            continue
        p["questions"] = questions.get(p["key"]) or []
        p.update(compose(p, *p["questions"][:1]))
        if p["type"] == "image":
            target = pictures / f"{p['number']:03d}-image.jpg"
            save_artwork(p["file"], target)
            for net in (*FORMATS, "reddit"):
                p[net]["picture"] = f"images/{target.name}"
        else:
            done = {}  # networks with the same format share the picture
            for net, size in FORMATS.items():
                if size not in done:
                    done[size] = pictures / f"{p['number']:03d}-statistic-{size[0]}x{size[1]}.jpg"
                    sheets.append((p, net, done[size]))
                p[net]["picture"] = f"images/{done[size].name}"
        p["threads"]["picture"] = p["instagram"]["picture"]
    render_statistics(sheets)

    keys = ("number", "key", "date", "published", "series", "part", "parts", "type", "id", "universe", "kind", "title", "url", "day",
            "lang", "questions", "alt", "instagram", "facebook", "pinterest", "threads", "reddit")
    (OUT / "posts.json").write_text(json.dumps([{k: p[k] for k in keys} for p in posts], ensure_ascii=False, indent=2), encoding="utf-8")
    (OUT / "index.html").write_text(preview_html(posts), encoding="utf-8")
    for problem in problems:
        print("warning:", problem, file=sys.stderr)
    bare = [p["file"].name for p in posts if p["type"] == "image" and not str(p["image"].get("description") or "").strip()]
    (OUT / "missing-descriptions.txt").unlink(missing_ok=True)
    if bare:
        (OUT / "missing-descriptions.txt").write_text("\n".join(bare) + "\n", encoding="utf-8")
        print(f"warning: {len(bare)} planned pictures without a description, write them (descriptions.md), "
              f"list in {OUT / 'missing-descriptions.txt'}", file=sys.stderr)
    gone = sorted(set(published) - {p["key"] for p in posts})
    if gone:
        print(f"warning: {len(gone)} entries of {PUBLISHED.name} are not in this plan (later post, or renamed): {', '.join(gone)}", file=sys.stderr)
    missing = sum(not p["questions"] and not p["published"] for p in posts)
    if missing:
        print(f"warning: {missing} posts without a question, add them to {QUESTIONS.name}", file=sys.stderr)
    wrong = [p["key"] for p in posts if not p["published"] and p["questions"] and language(p["questions"][0]) != p["lang"]]
    if wrong:
        print(f"warning: {len(wrong)} questions are not in the language of their post: {', '.join(wrong)}", file=sys.stderr)
    out = sum(bool(p["published"]) for p in posts)
    print(f"{out} of them published, next open day {args.start}" if out else "nothing published yet")
    print(f"{numbers['post']} posts ({sum(p["type"] == "statistic" for p in posts)} statistics), {numbers['poll']} polls -> {OUT / 'index.html'}")


if __name__ == "__main__":
    main()
