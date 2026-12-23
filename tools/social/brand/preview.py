"""Link preview (og:image) of futr.space, 1200x630, 2x2 grid. Usage: python preview.py  (needs the local server on port 5000)"""
import tempfile, base64, json, math, re, subprocess, urllib.request
from pathlib import Path
from PIL import Image
ROOT = Path(__file__).resolve().parents[3]
OUT = ROOT / "output" / "reddit-banner"  # drafts and results, ignored by git. Results that are used are copied to assets/
OUT.mkdir(parents=True, exist_ok=True)
WWW = ROOT / "src/futr/wwwroot"
W, H = 1200, 630
html = urllib.request.urlopen("http://localhost:5000/").read().decode("utf-8")
civs = json.loads(re.search(r'id="plot-data">(.*?)</script>', html, re.S)[1])["civs"]
b64 = lambda p: base64.b64encode((WWW / p).read_bytes()).decode()

def chart(x0, x1, top, bottom):
    pts = [c for c in civs if c.get("pop") and c.get("tl")]
    xs, ys = [math.log10(c["pop"]) for c in pts], [c["tl"] for c in pts]
    fx = lambda v: x0 + 22 + (v - min(xs)) / (max(xs) - min(xs)) * (x1 - x0 - 44)
    fy = lambda v: bottom - 18 - (v - min(ys)) / (max(ys) - min(ys)) * (bottom - top - 62)
    o = [f'<path d="M{x0} {top}V{bottom}H{x1}" class="axis"/>']
    o += [f'<path d="M{fx(e):.1f} {bottom}v8" class="axis"/>' for e in range(math.ceil(min(xs)), int(max(xs)) + 1, 2)]
    for c in sorted(pts, key=lambda c: -(c.get("reach") or 0)):
        o.append(f'<circle cx="{fx(math.log10(c["pop"])):.1f}" cy="{fy(c["tl"]):.1f}" r="{4 + (c.get("reach") or 0) / 15 * 10:.1f}" class="{"real" if c["u"] == "Reality" else "b"}"/>')
    o.append(f'<text x="{x0+14}" y="{top+14}" class="l">↑ TECHLEVEL</text><text x="{x1}" y="{bottom+30}" class="l" text-anchor="end">POPULATION →</text>')
    return "".join(o)

def caliper(x, y, w):
    """The caliper of the subreddit icon, its box is 664 x 531 units."""
    ticks = "".join(f'<path d="M{t} 262v{62 if n % 2 == 0 else 38}" stroke="#0d2f63" stroke-width="18"/>' for n, t in enumerate(range(272, 753, 60)))
    return f'''<g transform="translate({x} {y}) scale({w/676}) translate(-174 -244)">
<path d="M180 250H844V350H800V640L724 720V350H300V720L224 640V350H180Z" fill="#eaf3ff" stroke="#eaf3ff" stroke-width="12" stroke-linejoin="round"/>{ticks}
<path d="M605 564L603 572L599 580L594 589L587 598L578 606L567 615L555 623L541 630L526 637L510 644L492 649L474 653L456 656L437 657L419 657L400 656L383 652L367 647L352 641L339 632L328 622L320 610L314 597L312 582L313 567L317 550L325 532L337 514L353 495L372 477L394 459L421 442L450 426L482 411L517 398L553 388L591 379L630 374L669 371L708 372L708 372L664 378L623 386L584 397L548 410L516 424L488 440L463 455L443 471L426 487L413 503L403 517L397 531L393 544L393 556L394 566L398 575L404 583L411 589L419 594L428 598L438 600L448 601L457 602L467 602L476 600L485 599L493 597L500 594L506 591L511 588L516 585L519 582L522 579L524 576L526 573L526 571L526 569L526 567L525 566L523 565ZM419 566L421 558L425 550L430 541L437 532L446 524L457 515L469 507L483 500L498 493L514 486L532 481L550 477L568 474L587 473L605 473L624 474L641 478L657 483L672 489L685 498L696 508L704 520L710 533L712 548L711 563L707 580L699 598L687 616L671 635L652 653L630 671L603 688L574 704L542 719L507 732L471 742L433 751L394 756L355 759L316 758L316 758L360 752L401 744L440 733L476 720L508 706L536 690L561 675L581 659L598 643L611 627L621 613L627 599L631 586L631 574L630 564L626 555L620 547L613 541L605 536L596 532L586 530L576 529L567 528L557 528L548 530L539 531L531 533L524 536L518 539L513 542L508 545L505 548L502 551L500 554L498 557L498 559L498 561L498 563L499 564L501 565ZM608 535L610 546L607 558L601 570L592 581L579 592L564 603L547 611L528 618L509 623L490 625L472 626L456 623L441 619L429 613L421 605L416 595L414 584L417 572L423 560L432 549L445 538L460 527L477 519L496 512L515 507L534 505L552 504L568 507L583 511L595 517L603 525Z" fill="#8fe8ff"/></g>'''

def words(x, y, size, step):
    return "".join(f'<text x="{x}" y="{y + n*step}" style="font:500 {size}px Jost" fill="#eaf3ff"><tspan fill="#8fe8ff">{w[0]}</tspan>{w[1:]}</text>'
                   for n, w in enumerate(("Fictional", "Universe", "Taxonomy", "Research")))
text = lambda x, y, size, s, weight=500: f'<text x="{x}" y="{y}" style="font:{weight} {size}px Jost" fill="#eaf3ff">{s}</text>'

LAYOUTS = {
    "grid": f'''<path d="M800 40V590M50 315H1150" stroke="#eaf3ff" stroke-opacity=".4" stroke-width="2"/>
{caliper(60, 82, 240)}{text(344, 232, 164, "FUTR", 600)}
{words(850, 94, 58, 58)}
{text(54, 440, 112, "Civilizations")}{text(54, 550, 112, "measured")}
{chart(850, 1150, 350, 552)}''',
}
for name, body in LAYOUTS.items():
    page = f"""<!doctype html><meta charset=utf-8><style>
@font-face{{font-family:Jost;font-weight:400 600;src:url(data:font/woff2;base64,{b64('fonts/jost-latin.woff2')})}}
@font-face{{font-family:JB;font-weight:400 600;src:url(data:font/woff2;base64,{b64('fonts/jetbrains-mono-latin.woff2')})}}
body{{margin:0;background:#0d2f63}}svg{{display:block}}.axis{{stroke:rgba(234,243,255,.6);stroke-width:2;fill:none}}
.b{{fill:#0d2f63;stroke:#eaf3ff;stroke-width:2.2}}.real{{fill:#8fe8ff;fill-opacity:.6;stroke:#8fe8ff;stroke-width:2.2}}
.l{{font:500 16px JB;letter-spacing:.1em;fill:rgba(234,243,255,.8)}}</style><svg width="{W}" height="{H}" viewBox="0 0 {W} {H}"><defs>
<pattern id=a width=20 height=20 patternUnits=userSpaceOnUse><path d="M20 0H0V20" fill=none stroke="rgba(210,228,255,.07)"/></pattern>
<pattern id=g width=100 height=100 patternUnits=userSpaceOnUse><path d="M100 0H0V100" fill=none stroke="rgba(210,228,255,.15)"/></pattern></defs>
<rect width="100%" height="100%" fill="url(#a)"/><rect width="100%" height="100%" fill="url(#g)"/>{body}</svg>"""
    src, out = OUT / "preview.html", OUT / f"preview-{name}.png"
    src.write_text(page, encoding="utf-8")
    subprocess.run([r"C:\Program Files\Google\Chrome\Application\chrome.exe", "--headless=new", f"--user-data-dir={tempfile.mkdtemp()}", "--disable-gpu", "--hide-scrollbars",
        f"--window-size={W},{H+200}", f"--screenshot={out}", src.as_uri()], check=True, capture_output=True, timeout=120)
    im = Image.open(out).convert("RGB").crop((0, 0, W, H)); im.save(out, optimize=True); src.unlink()
