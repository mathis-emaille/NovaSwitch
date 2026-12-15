"""Generates the NovaSwitch logo: docs/assets/logo.svg, docs/assets/logo.png and Nova.ico
(app, tray and installer icon).

Usage: python docs/assets/build-logo.py   (needs Pillow)
The logo is a toggle switch whose knob is a four-point "nova" star, on a blue to violet tile.
"""
import math
from pathlib import Path
from PIL import Image, ImageDraw

HERE = Path(__file__).parent
ROOT = HERE.parent.parent
S = 256  # design grid
BLUE, VIOLET = (59, 130, 246), (139, 92, 246)  # #3b82f6 -> #8b5cf6
WHITE = (255, 255, 255)

PILL = (40, 88, 216, 168)     # switch track
TRACK_W = 0                   # track stroke (0: filled track, no outline)
STAR = (176, 128, 70, 15)     # knob star: centre x, y, outer radius, inner radius


def star_points():
    cx, cy, ro, ri = STAR
    pts = []
    for i in range(8):
        a = math.radians(-90 + i * 45)
        r = ro if i % 2 == 0 else ri
        pts.append((cx + r * math.cos(a), cy + r * math.sin(a)))
    return pts


def star_path():
    """Four-point star with concave sides (quadratic curves through the centre side)."""
    cx, cy, ro, ri = STAR
    tips = [(cx, cy - ro), (cx + ro, cy), (cx, cy + ro), (cx - ro, cy)]
    k = ri / ro
    d = f"M{tips[0][0]} {tips[0][1]}"
    for i in range(4):
        x2, y2 = tips[(i + 1) % 4]
        d += f" Q{cx + (tips[i][0] - cx + x2 - cx) * k:.1f} {cy + (tips[i][1] - cy + y2 - cy) * k:.1f} {x2} {y2}"
    return d + "Z"


def svg():
    x0, y0, x1, y1 = PILL
    h = y1 - y0
    return f'''<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {S} {S}" width="{S}" height="{S}" role="img" aria-label="NovaSwitch logo">
<defs><linearGradient id="t" x1="0" y1="0" x2="1" y2="1"><stop offset="0" stop-color="#3b82f6"/><stop offset="1" stop-color="#8b5cf6"/></linearGradient></defs>
<rect width="{S}" height="{S}" rx="58" fill="url(#t)"/>
<rect x="{x0}" y="{y0}" width="{x1 - x0}" height="{h}" rx="{h / 2}" fill="#fff" fill-opacity=".3"/>
<path d="{star_path()}" fill="#fff"/>
</svg>
'''


def curve_star(f, steps=24):
    """Polygon approximation of star_path, scaled by f."""
    cx, cy, ro, ri = STAR
    tips = [(cx, cy - ro), (cx + ro, cy), (cx, cy + ro), (cx - ro, cy)]
    k = ri / ro
    pts = []
    for i in range(4):
        p0, p2 = tips[i], tips[(i + 1) % 4]
        p1 = (cx + (p0[0] - cx + p2[0] - cx) * k, cy + (p0[1] - cy + p2[1] - cy) * k)
        for s in range(steps):
            t = s / steps
            x = (1 - t) ** 2 * p0[0] + 2 * (1 - t) * t * p1[0] + t * t * p2[0]
            y = (1 - t) ** 2 * p0[1] + 2 * (1 - t) * t * p1[1] + t * t * p2[1]
            pts.append((x * f, y * f))
    return pts


def raster(size):
    k = 8  # supersampling
    n = size * k
    f = n / S
    grad = Image.new("RGBA", (n, n))
    gd = ImageDraw.Draw(grad)
    for i in range(2 * n):
        t = i / (2 * n)
        c = tuple(int(a + (b - a) * t) for a, b in zip(BLUE, VIOLET))
        gd.line([(i, 0), (0, i)], fill=c + (255,), width=2)
    mask = Image.new("L", (n, n))
    ImageDraw.Draw(mask).rounded_rectangle([0, 0, n - 1, n - 1], radius=58 * f, fill=255)
    img = Image.new("RGBA", (n, n))
    img.paste(grad, (0, 0), mask)
    over = Image.new("RGBA", (n, n))
    d = ImageDraw.Draw(over)
    x0, y0, x1, y1 = PILL
    r = (y1 - y0) / 2
    d.rounded_rectangle([x0 * f, y0 * f, x1 * f, y1 * f], radius=r * f, fill=(255, 255, 255, 77))
    img = Image.alpha_composite(img, over)
    d = ImageDraw.Draw(img)
    d.polygon(curve_star(f), fill=WHITE)
    return img.resize((size, size), Image.LANCZOS)


(HERE / "logo.svg").write_text(svg(), encoding="utf-8")
sizes = [16, 20, 24, 32, 40, 48, 64, 128, 256]
big = raster(256)
big.save(ROOT / "Nova.ico", sizes=[(s, s) for s in sizes], append_images=[raster(s) for s in sizes[:-1]])
big.save(HERE / "logo.png")
print("wrote logo.svg, logo.png, Nova.ico")
