"""
FUTR social media posting: what goes out next, and what went out

Sends nothing itself. A run that posts (a human, or an agent in the browser, see posting.md) asks here for the next post
of each active network and writes back what it published.

    python tools/social/posting.py next [--slot morning|noon|evening]   the next post of each active network, as JSON
    python tools/social/posting.py done KEY NETWORK URL --by WHO [--note TEXT] [--date YYYY-MM-DD]
    python tools/social/posting.py finish --slot SLOT                   this slot is done for today
    python tools/social/posting.py times                                a random time in each slot of posting.yaml

The plan is output/social-preview/posts.json, written by social.py. Build it new before `next`.
The next post of a network is the first one of the plan that is not in published.yaml for this network.
It is held back, and nothing after it is posted, if it has no question or its picture has no description:
the plan is only prepared as far as these are written.
"""

import argparse
import datetime as dt
import json
import random
import sys
from pathlib import Path

import yaml

HERE = Path(__file__).parent
ROOT = HERE.parents[1]
PREVIEW = ROOT / "output" / "social-preview"
PUBLISHED = HERE / "published.yaml"
CONFIG = HERE / "posting.yaml"
STATE = ROOT / "output" / "social-posting" / "slots.json"  # which slot ran on which day, so that none posts twice


def published():
    return {str(k): v or {} for k, v in (yaml.safe_load(PUBLISHED.read_text(encoding="utf-8")) or {}).items()}


def state():
    return json.loads(STATE.read_text(encoding="utf-8")) if STATE.exists() else {}


def next_posts(args):
    config = yaml.safe_load(CONFIG.read_text(encoding="utf-8"))
    posts = json.loads((PREVIEW / "posts.json").read_text(encoding="utf-8"))
    bare = PREVIEW / "missing-descriptions.txt"
    bare = set(bare.read_text(encoding="utf-8").split("\n")) if bare.exists() else set()
    out, today = published(), dt.date.today().isoformat()
    skipped = bool(args.slot) and f"{today} {args.slot}" in [str(x) for x in config.get("skip") or []]
    result = {"date": today, "slot": args.slot, "slot_done": bool(args.slot and args.slot in state().get(today, [])),
              **({"slot_skipped": True} if skipped else {}), "networks": {}}
    if skipped:  # left out in posting.yaml: no posts are given, so that nothing can go out
        print(json.dumps(result, ensure_ascii=False, indent=2))
        return
    for net in config["active"]:
        post = next((p for p in posts if p.get(net) and net not in out.get(p["key"], {})), None)
        if not post:
            result["networks"][net] = {"nothing": "every post of the plan is published here, build a longer plan (social.py --count)"}
            continue
        why = ("no question in questions.yaml" if post["type"] != "poll" and not post["questions"] else
               "the picture has no description (descriptions.md)" if post["key"] in bare else "")
        d = post[net]
        result["networks"][net] = {
            "key": post["key"], "number": post["number"], "type": post["type"], "lang": post["lang"],
            **({"held_back": why} if why else {}),
            **{k: d[k] for k in ("title", "flair", "board", "url", "poll") if k in d},
            "text": d["text"], "alt": post["alt"],
            "picture": str((PREVIEW / d["picture"]).resolve()) if "picture" in d else None,
        }
    print(json.dumps(result, ensure_ascii=False, indent=2))


def done(args):
    """Adds the entry to published.yaml as text, so that the comments and the order of the file stay."""
    if args.network not in ("instagram", "facebook", "pinterest", "threads", "reddit"):
        sys.exit(f"unknown network {args.network}")
    if args.network in published().get(args.key, {}):
        sys.exit(f"{args.key} is already published on {args.network}, nothing written")
    quoted = lambda s: json.dumps(str(s), ensure_ascii=False)
    entry = [f"  {args.network}:", f"    date: {args.date}", f"    url: {args.url}", f"    by: {quoted(args.by)}"]
    entry += [f"    note: {quoted(args.note)}"] if args.note else []
    lines = PUBLISHED.read_text(encoding="utf-8").rstrip("\n").split("\n")
    heads = [n for n, line in enumerate(lines) if line[:1] not in ("", " ", "#")]  # the keys
    at = next((n for n in heads if str(next(iter(yaml.safe_load(lines[n])))) == args.key), None)
    if at is None:
        lines += ["", f"{quoted(args.key) if ':' in args.key or args.key != args.key.strip() else args.key}:", *entry]
    else:
        end = next((n for n in heads if n > at), len(lines))
        while not lines[end - 1].strip():
            end -= 1
        lines[end:end] = entry
    PUBLISHED.write_text("\n".join(lines) + "\n", encoding="utf-8", newline="\n")
    if args.network not in published().get(args.key, {}):
        sys.exit("published.yaml does not read back, look at it")
    print(f"written: {args.key}, {args.network}")


def finish(args):
    s, today = state(), dt.date.today().isoformat()
    s = {today: sorted({*s.get(today, []), args.slot})}  # older days are not needed
    STATE.parent.mkdir(parents=True, exist_ok=True)
    STATE.write_text(json.dumps(s), encoding="utf-8")
    print(f"{args.slot} of {today} is done")


def times(args):
    slots = yaml.safe_load(CONFIG.read_text(encoding="utf-8"))["slots"]
    print(json.dumps({name: f"{hour:02d}:{random.SystemRandom().randint(2, 57):02d}" for name, hour in slots.items()}))


def main():
    ap = argparse.ArgumentParser(description="Next social media posts and the record of what was published. Sends nothing.")
    sub = ap.add_subparsers(dest="command", required=True)
    a = sub.add_parser("next")
    a.add_argument("--slot")
    a.set_defaults(run=next_posts)
    a = sub.add_parser("done")
    a.add_argument("key")
    a.add_argument("network")
    a.add_argument("url")
    a.add_argument("--by", required=True)
    a.add_argument("--note", default="")
    a.add_argument("--date", type=dt.date.fromisoformat, default=dt.date.today())
    a.set_defaults(run=done)
    a = sub.add_parser("finish")
    a.add_argument("--slot", required=True)
    a.set_defaults(run=finish)
    sub.add_parser("times").set_defaults(run=times)
    args = ap.parse_args()
    args.run(args)


if __name__ == "__main__":
    sys.stdout.reconfigure(encoding="utf-8")
    main()
