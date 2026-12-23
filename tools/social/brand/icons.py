"""Icon proposals for r/FUTRspace, 1024x1024. Usage: python icons.py"""
import math, subprocess, sys
from pathlib import Path
from PIL import Image, ImageDraw
ROOT = Path(__file__).resolve().parents[3]
OUT = ROOT / "output" / "reddit-banner"  # drafts and results, ignored by git. Results that are used are copied to assets/
OUT.mkdir(parents=True, exist_ok=True)
P, I, C, Y = "#0d2f63", "#eaf3ff", "#8fe8ff", "#ffd27a"
GRID = '<defs><pattern id="g" width="128" height="128" patternUnits="userSpaceOnUse"><path d="M128 0H0V128" fill="none" stroke="rgba(210,228,255,.16)" stroke-width="4"/></pattern></defs>' \
       f'<rect width="1024" height="1024" fill="{P}"/><rect width="1024" height="1024" fill="url(#g)"/>'
def ring(rx, ry, w, front):
    d = f"M{-rx} 0A{rx} {ry} 0 0 {0 if front else 1} {rx} 0"
    return (f'<path d="{d}" fill="none" stroke="{P}" stroke-width="{w+44}"/>' if front else "") + f'<path d="{d}" fill="none" stroke="{C}" stroke-width="{w}" stroke-linecap="round"/>'
speech = f'''<g transform="translate(512 490) rotate(-18)">{ring(385,105,46,False)}</g>
<path d="M512 250A240 240 0 1 0 590 717L745 800L704 634A240 240 0 0 0 512 250Z" fill="{I}" stroke="{I}" stroke-width="16" stroke-linejoin="round"/>
<g transform="translate(512 490) rotate(-18)">{ring(385,105,46,True)}</g>'''
ticks = "".join(f'<path d="M{x} 262v{62 if n % 2 == 0 else 38}" stroke="{P}" stroke-width="18"/>' for n, x in enumerate(range(272, 753, 60)))
caliper = f'''<path d="M180 250H844V350H800V640L724 720V350H300V720L224 640V350H180Z" fill="{I}" stroke="{I}" stroke-width="12" stroke-linejoin="round"/>{ticks}
<circle cx="512" cy="575" r="200" fill="{C}"/><path d="M345 685Q520 700 690 485A200 200 0 0 1 345 685Z" fill="{P}" fill-opacity=".28"/>'''
marks = "".join(f'<path d="M0 {-400}V{-400 + (92 if n % 3 == 0 else 52)}" transform="rotate({-135 + n * 22.5})" stroke="{I}" stroke-width="26" stroke-linecap="round"/>' for n in range(13))
gauge = f'''<g transform="translate(512 530)">{marks}<path d="M-34 0L0 -330L34 0Z" transform="rotate(48)" fill="{Y}"/>
<g transform="rotate(-18)">{ring(235,62,30,False)}</g><circle r="135" fill="{I}"/><g transform="rotate(-18)">{ring(235,62,30,True)}</g></g>'''
names = {"speech-planet": speech, "caliper": caliper, "gauge": gauge}
sheet = Image.new("RGB", (1260, 560), "white")
for n, (name, body) in enumerate(names.items()):
    h, png = OUT / f"icon-{name}.html", OUT / f"icon-{name}.png"
    h.write_text(f'<!doctype html><meta charset=utf-8><style>body{{margin:0}}svg{{display:block}}</style><svg width="1024" height="1024" viewBox="0 0 1024 1024">{GRID}{body}</svg>', encoding="utf-8")
    subprocess.run([r"C:\Program Files\Google\Chrome\Application\chrome.exe", "--headless=new", "--disable-gpu", "--hide-scrollbars", "--window-size=1024,1224", f"--screenshot={png}", h.as_uri()], check=True, capture_output=True, timeout=120)
    im = Image.open(png).convert("RGB").crop((0, 0, 1024, 1024)); im.save(png, optimize=True); h.unlink()
    m = Image.new("L", (1024, 1024)); ImageDraw.Draw(m).ellipse((0, 0, 1023, 1023), fill=255)
    for s, x, y in ((380, 20, 20), (100, 40, 425), (48, 180, 450), (24, 270, 462)):
        sheet.paste(im.resize((s, s), Image.LANCZOS), (x + n * 420, y), m.resize((s, s), Image.LANCZOS))
sheet.save(OUT / "icon-overview.png")
