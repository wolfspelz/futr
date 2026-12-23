"""Reddit banner of r/FUTRspace, 1072x128 at 4x. Usage: python banner.py  (needs the local server on port 5000)"""
import tempfile, base64, json, math, re, subprocess, urllib.request
from pathlib import Path
from PIL import Image
ROOT = Path(__file__).resolve().parents[3]
OUT = ROOT / "output" / "reddit-banner"  # drafts and results, ignored by git. Results that are used are copied to assets/
OUT.mkdir(parents=True, exist_ok=True)
WWW = ROOT / "src/futr/wwwroot"
W, H, SCALE = 1072, 128, 4
html = urllib.request.urlopen("http://localhost:5000/").read().decode("utf-8")
civs = json.loads(re.search(r'id="plot-data">(.*?)</script>', html, re.S)[1])["civs"]
b64 = lambda p: base64.b64encode((WWW / p).read_bytes()).decode()

def chart(x0, x1, xkey, ykey, ylog, size, label, xlabel):
    top, bottom = 20, 108
    pts = [c for c in civs if c.get(xkey) and c.get(ykey)]
    yv = (lambda c: math.log10(c[ykey])) if ylog else (lambda c: c[ykey])
    xs, ys = [math.log10(c[xkey]) for c in pts], [yv(c) for c in pts]
    fx = lambda v: x0 + 14 + (v - min(xs)) / (max(xs) - min(xs)) * (x1 - x0 - 30)
    fy = lambda v: bottom - 9 - (v - min(ys)) / (max(ys) - min(ys)) * (bottom - top - 18)
    o = [f'<path d="M{x0} {top-8}V{bottom}H{x1}" class="axis"/>']
    o += [f'<path d="M{fx(e):.1f} {bottom}v4" class="axis"/>' for e in range(math.ceil(min(xs)), int(max(xs)) + 1, 2)]
    if xkey == "pl":  # guide line of the home page: 10 billion people per planet, clipped to the plot area
        line = [(fx(t / 100), fy(10 + t / 100)) for t in range(-100, 1000)]
        line = [(x, y) for x, y in line if x0 <= x <= x1 and top - 8 <= y <= bottom]
        o.append(f'<path d="M{line[0][0]:.1f} {line[0][1]:.1f}L{line[-1][0]:.1f} {line[-1][1]:.1f}" fill="none" stroke="#8fe8ff" stroke-width="1.2" stroke-dasharray="4.8 3.5999999999999996"/>')
    for c in sorted(pts, key=lambda c: -(c.get(size) or 0)):
        r = 1.6 + ((c.get(size) or 0) / 15) ** 2 * 7.4
        o.append(f'<circle cx="{fx(math.log10(c[xkey])):.1f}" cy="{fy(yv(c)):.1f}" r="{r:.1f}" class="{"real" if c["u"] == "Reality" else "b"}"/>')
    o.append(f'<text x="{x0+6}" y="{top-4}" class="l">↑ {label}</text><text x="{x1}" y="{bottom+12}" class="l" text-anchor="end">{xlabel} →</text>')
    return "".join(o)

page = f"""<!doctype html><meta charset=utf-8><style>
@font-face{{font-family:Jost;font-weight:400 600;src:url(data:font/woff2;base64,{b64('fonts/jost-latin.woff2')})}}
@font-face{{font-family:JB;font-weight:400 600;src:url(data:font/woff2;base64,{b64('fonts/jetbrains-mono-latin.woff2')})}}
body{{margin:0;background:#0d2f63}}svg{{display:block}}
.axis{{stroke:rgba(234,243,255,.6);fill:none}}
.b{{fill:#0d2f63;stroke:#eaf3ff;stroke-width:1.2}}.real{{fill:#8fe8ff;fill-opacity:.6;stroke:#8fe8ff;stroke-width:1.2}}
.l{{font:500 8px JB;letter-spacing:.1em;fill:rgba(234,243,255,.8)}}
.f{{font:600 84px Jost;letter-spacing:.02em;fill:#eaf3ff}}.h{{font:500 46px Jost;fill:#eaf3ff;letter-spacing:-.01em}}.s{{font:500 10.5px JB;letter-spacing:.06em;fill:#8fe8ff}}
</style><svg width="{W}" height="{H}" viewBox="0 0 {W} {H}"><defs>
<pattern id=a width=8 height=8 patternUnits=userSpaceOnUse><path d="M8 0H0V8" fill=none stroke="rgba(210,228,255,.09)" stroke-width=.6 /></pattern>
<pattern id=g width=40 height=40 patternUnits=userSpaceOnUse x=16 y=4><path d="M40 0H0V40" fill=none stroke="rgba(210,228,255,.2)" stroke-width=.7 /></pattern></defs>
<rect width="100%" height="100%" fill="url(#a)"/><rect width="100%" height="100%" fill="url(#g)"/>
{chart(26, 246, "pop", "tl", False, "reach", "TECHLEVEL", "POPULATION")}{chart(826, 1046, "pl", "pop", True, "reach", "POPULATION", "PLANETS")}
<text x="299" y="93" class="f">FUTR</text>
<text x="531" y="61" class="h">Civilizations</text><text x="531" y="102" class="h">measured</text>
</svg>"""
(OUT / "banner.html").write_text(page, encoding="utf-8")
shot = OUT / "shot.png"
subprocess.run([r"C:\Program Files\Google\Chrome\Application\chrome.exe", "--headless=new", f"--user-data-dir={tempfile.mkdtemp()}", "--disable-gpu", "--hide-scrollbars",
    f"--force-device-scale-factor={SCALE}", f"--window-size={W},{H+200}", f"--screenshot={shot}", (OUT / "banner.html").as_uri()], check=True, capture_output=True, timeout=120)
im = Image.open(shot).convert("RGB").crop((0, 0, W * SCALE, H * SCALE))
im.save(OUT / "reddit-banner.png", optimize=True); shot.unlink()
print(im.size, (OUT / "reddit-banner.png").stat().st_size)
# smaller versions for the upload, 1072x128 is the size Reddit recommends
for n in (1, 2):
    small = im.resize((W * n, H * n), Image.LANCZOS)
    small.save(OUT / f"reddit-banner-{W*n}x{H*n}.png", optimize=True)
    print(small.size, (OUT / f"reddit-banner-{W*n}x{H*n}.png").stat().st_size)
