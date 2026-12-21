"""
Copy-and-paste page for the selected posts of first-posts.md. Nothing is sent anywhere.

    python tools/social/reddit-posts.py

Result: output/reddit-posts/index.html, open it in a browser. The copy button puts the text on the clipboard twice,
formatted for Reddit's normal editor and as Markdown for its Markdown editor.
"""
import html
import json
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
SRC = Path(__file__).with_name("first-posts.md")
OUT = ROOT / "output" / "reddit-posts" / "index.html"
SUB = "https://www.reddit.com/r/FUTRspace/submit"


def inline(s):
    s = html.escape(s, quote=False)
    s = re.sub(r"\*\*(.+?)\*\*", r"<strong>\1</strong>", s)
    return re.sub(r"https://[^\s<]+", lambda m: f'<a href="{m[0]}">{m[0]}</a>', s)


def to_html(md):
    out = []
    for block in re.split(r"\n\s*\n", md.strip()):
        lines = block.split("\n")
        for tag, mark in (("ul", r"- "), ("ol", r"\d+\. ")):
            if all(re.match(mark, x) for x in lines):
                out.append(f"<{tag}>" + "".join(f"<li>{inline(re.sub('^' + mark, '', x))}</li>" for x in lines) + f"</{tag}>")
                break
        else:
            if any(re.match(r"(- |\d+\. )", x) for x in lines):
                raise SystemExit(f"error: list without an empty line before it: {block[:80]}")
            out.append(f"<p>{inline(' '.join(lines))}</p>")
    return "".join(out)


text = SRC.read_text(encoding="utf-8")
selected = text[text.index("# Selected\n"):text.index("# Not selected\n")]
posts = []
for part in re.split(r"(?m)^(?=## \d+\. )", selected)[1:]:
    body = "\n".join(x[2:] if x.startswith("> ") else "" for x in part.split("\n") if x.startswith(">")).strip()
    options = part[part.index("Options:"):part.index("\n>")] if "Options:" in part else ""
    posts.append({
        "no": int(re.match(r"## (\d+)", part)[1]),
        "title": re.search(r"(?m)^Title: \*\*(.+)\*\*$", part)[1],
        "flair": re.search(r"Flair: `(.+?)`", part)[1],
        "spoiler": "Mark as spoiler" in part,
        "options": re.findall(r"(?m)^\d+\. (.+)$", options),
        "md": body, "html": to_html(body),
    })
for p in posts:
    assert len(p["title"]) <= 300, p["no"]
    assert len(p["options"]) in (0, 5) and all(len(o) <= 120 for o in p["options"]), p["no"]

btn = lambda i, key, label, cls="": f'<button type="button" class="{cls}" data-i="{i}" data-k="{key}">{label}</button>'
cards = []
for i, p in enumerate(posts):
    poll = bool(p["options"])
    steps = ["Umfrage" if poll else "Textbeitrag", f'Flair <b>{p["flair"]}</b>']
    steps += ["Laufzeit <b>7 Tage</b>"] * poll + ["<b>als Spoiler markieren</b>"] * p["spoiler"]
    cards.append(f'''<section id="p{i}"><header><h2>{i+1}</h2><p>{" · ".join(steps)}</p>
<label><input type="checkbox" data-done="{p["no"]}"> gepostet</label>
<a class="go" href="{SUB}?type={"POLL" if poll else "TEXT"}" target="_blank" rel="noopener">Reddit öffnen</a></header>
<div class="row"><h3>{html.escape(p["title"], quote=False)}</h3>{btn(i, "title", "Titel kopieren", "main")}</div>
<div class="row"><div class="body">{p["html"]}</div>{btn(i, "text", "Text kopieren", "main")}</div>'''
        + (f'<div class="opts">' + "".join(f'<div>{html.escape(o)} {btn(i, f"o{n}", "kopieren")}</div>' for n, o in enumerate(p["options"])) + "</div>" if poll else "") + "</section>")

data = json.dumps(posts, ensure_ascii=False).replace("<", "\\u003c")
OUT.parent.mkdir(parents=True, exist_ok=True)
OUT.write_text(f'''<!doctype html><html lang="de"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>Reddit-Posts</title><style>
*{{box-sizing:border-box}}body{{margin:0 auto;max-width:900px;padding:24px 16px;background:#0d2f63;color:#eaf3ff;font:16px/1.5 system-ui,sans-serif}}
h1{{font-size:26px;margin:0 0 4px}}section{{background:#11386f;border:1px solid #6d87ad;margin:24px 0;padding:16px}}section.done{{opacity:.5}}
header{{display:flex;flex-wrap:wrap;gap:8px 16px;align-items:center;border-bottom:1px solid #6d87ad;padding-bottom:10px}}header p{{margin:0;flex:1 1 260px}}h2{{margin:0;font-size:28px;color:#8fe8ff}}
.row{{display:grid;grid-template-columns:minmax(0,1fr) auto;gap:16px;align-items:start;margin-top:14px}}h3{{margin:0;font-size:19px;line-height:1.35}}.body{{overflow-wrap:anywhere}}.body>:first-child{{margin-top:0}}
a{{color:#8fe8ff}}button,.go{{font:inherit;font-size:14px;padding:6px 12px;border:1px solid #8fe8ff;background:none;color:#eaf3ff;cursor:pointer;text-decoration:none;white-space:nowrap}}button.main{{background:#8fe8ff;color:#0d2f63}}button.ok{{background:#eaf3ff;color:#0d2f63}}
.opts{{display:flex;flex-wrap:wrap;gap:8px 20px;border-top:1px solid #6d87ad;margin-top:8px;padding-top:12px}}@media(max-width:600px){{.row{{grid-template-columns:1fr}}}}
</style><h1>Posts für r/FUTRspace</h1><p>In dieser Reihenfolge posten. „Text kopieren“ funktioniert im normalen Editor und im Markdown-Editor von Reddit.</p>
{"".join(cards)}
<script>const P={data};
function copy(plain,rich){{let ok=false;const h=e=>{{e.preventDefault();e.clipboardData.setData('text/plain',plain);if(rich)e.clipboardData.setData('text/html',rich);ok=true}};
document.addEventListener('copy',h);document.execCommand('copy');document.removeEventListener('copy',h);return ok}}
document.querySelectorAll('button').forEach(b=>b.onclick=()=>{{const p=P[b.dataset.i],k=b.dataset.k,t=b.textContent;
const ok=k==='title'?copy(p.title):k==='text'?copy(p.md,p.html):copy(p.options[+k.slice(1)]);if(b.classList.contains('ok'))return;
b.textContent=ok?'kopiert':'ging nicht';b.classList.add('ok');setTimeout(()=>{{b.textContent=t;b.classList.remove('ok')}},1200)}});
document.querySelectorAll('[data-done]').forEach(c=>{{const key='futr-post-'+c.dataset.done,paint=()=>c.closest('section').classList.toggle('done',c.checked);
try{{c.checked=localStorage.getItem(key)==='1'}}catch(e){{}}paint();c.onchange=()=>{{try{{localStorage.setItem(key,c.checked?'1':'0')}}catch(e){{}}paint()}}}});
</script></html>''', encoding="utf-8", newline="\n")
print(OUT, len(posts), "posts", [(p["no"], p["flair"], len(p["title"]), len(p["options"])) for p in posts])
