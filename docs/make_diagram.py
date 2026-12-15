"""Render docs/how-it-works.gif. Run: python docs/make_diagram.py (needs Pillow)."""
import math
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont

W, H = 880, 360
BG, CARD, LINE = (13, 17, 23), (22, 27, 34), (48, 54, 61)
TEXT, DIM = (230, 237, 243), (139, 148, 158)
TEAL, AMBER, RED = (45, 212, 191), (245, 166, 35), (248, 81, 73)
FPS, SECONDS = 12, 8
N = FPS * SECONDS


def font(size, bold=False):
    names = ["segoeuib.ttf", "DejaVuSans-Bold.ttf"] if bold else ["segoeui.ttf", "DejaVuSans.ttf"]
    for name in names:
        try:
            return ImageFont.truetype(name, size)
        except OSError:
            pass
    return ImageFont.load_default()


F_TITLE, F_BODY, F_SMALL = font(17, True), font(14), font(12)

NODES = {
    "headset": (30, 130, 170, 100, "Nova Pro", "wireless radio link"),
    "gg": (250, 130, 170, 100, "SteelSeries GG", "isConnected"),
    "nova": (470, 130, 170, 100, "NovaSwitch", "poll 500 ms"),
}
OUT_HEAD = (690, 60, 170, 70, "Headset", "monitoring")
OUT_SPK = (690, 230, 170, 70, "Speakers", "monitoring")


def ease(t):
    return 0.5 - 0.5 * math.cos(math.pi * max(0.0, min(1.0, t)))


def mix(a, b, t):
    return tuple(int(x + (y - x) * t) for x, y in zip(a, b))


def box(d, spec, accent, glow=0.0):
    x, y, w, h, title, sub = spec
    if glow > 0:
        for i in range(6, 0, -2):
            d.rounded_rectangle((x - i, y - i, x + w + i, y + h + i), 14,
                                outline=mix(BG, accent, glow * (0.25 + 0.1 * (6 - i))), width=2)
    d.rounded_rectangle((x, y, x + w, y + h), 12, fill=CARD, outline=mix(LINE, accent, glow), width=2)
    d.text((x + w / 2, y + h / 2 - 10), title, font=F_TITLE, fill=TEXT, anchor="mm")
    d.text((x + w / 2, y + h / 2 + 14), sub, font=F_SMALL, fill=DIM, anchor="mm")


def arrow(d, a, b, color, progress=None):
    d.line((a, b), fill=color, width=2)
    ang = math.atan2(b[1] - a[1], b[0] - a[0])
    tip = [b, (b[0] - 10 * math.cos(ang - 0.4), b[1] - 10 * math.sin(ang - 0.4)),
           (b[0] - 10 * math.cos(ang + 0.4), b[1] - 10 * math.sin(ang + 0.4))]
    d.polygon(tip, fill=color)
    if progress is not None:
        px, py = a[0] + (b[0] - a[0]) * progress, a[1] + (b[1] - a[1]) * progress
        d.ellipse((px - 5, py - 5, px + 5, py + 5), fill=color)


def frame(i):
    t = i / N
    # Timeline: 0-0.4 headset on, 0.4-0.5 drop + confirm, 0.5-0.85 speakers, 0.85-1 back on.
    connected = t < 0.4 or t >= 0.85
    if t < 0.4:
        route = 0.0
    elif t < 0.5:
        route = ease((t - 0.4) / 0.1)
    elif t < 0.85:
        route = 1.0
    else:
        route = 1.0 - ease((t - 0.85) / 0.1)
    img = Image.new("RGB", (W, H), BG)
    d = ImageDraw.Draw(img)
    d.text((30, 28), "NovaSwitch: radio link state drives the Sonar monitoring output",
           font=F_TITLE, fill=TEXT)

    state_col = TEAL if connected else RED
    pulse = 0.5 + 0.5 * math.sin(i / FPS * 2 * math.pi * 2)
    box(d, NODES["headset"], state_col, 0.6 + 0.4 * pulse if connected else 0.8)
    box(d, NODES["gg"], state_col, 0.5)
    box(d, NODES["nova"], AMBER, 0.4 + 0.3 * pulse)

    # Radio waves from headset (fade out when the link drops).
    hx, hy = 196, 134
    for k in range(3):
        r = 10 + ((i * 2 + k * 12) % 36)
        a = (1 - r / 46) * (1.0 if connected else 0.0)
        if a > 0:
            d.arc((hx - r, hy - r, hx + r, hy + r), 300, 360, fill=mix(BG, TEAL, a), width=2)
    if not connected:
        d.line((hx - 8, hy - 18, hx + 18, hy + 8), fill=RED, width=3)

    flow = (i % FPS) / FPS
    arrow(d, (200, 180), (248, 180), state_col, flow)
    arrow(d, (420, 180), (468, 180), state_col, flow)

    # Output routing.
    hot_head, hot_spk = mix(TEAL, LINE, route), mix(LINE, AMBER, route)
    box(d, OUT_HEAD, TEAL, 1 - route)
    box(d, OUT_SPK, AMBER, route)
    arrow(d, (640, 165), (688, 100), hot_head, flow if route < 0.5 else None)
    arrow(d, (640, 195), (688, 262), hot_spk, flow if route >= 0.5 else None)

    label = "Headset connected: sound in the headset" if connected else "Headset off or out of range: sound on the speakers"
    if 0.4 <= t < 0.5:
        label = "Link lost: wait 150 ms, recheck, then switch"
    elif 0.85 <= t < 0.95:
        label = "Link back: switch monitoring to the headset"
    d.text((30, H - 40), label, font=F_BODY, fill=state_col if connected else AMBER)
    d.text((W - 30, H - 40), "Sonar Streamer mode", font=F_SMALL, fill=DIM, anchor="ra")
    return img


def main():
    out = Path(__file__).with_name("how-it-works.gif")
    frames = [frame(i).quantize(colors=64, method=Image.Quantize.MEDIANCUT) for i in range(N)]
    frames[0].save(out, save_all=True, append_images=frames[1:], duration=1000 // FPS,
                   loop=0, optimize=True, disposal=2)
    print(out, out.stat().st_size // 1024, "KB")


if __name__ == "__main__":
    main()
