"""Generates the animated README visuals next to this script, one set per language:
header.svg and how-it-works.svg (English), header.<lang>.svg and how-it-works.<lang>.svg.

Usage: python docs/assets/build-headers.py
Edit this file and rerun it, never the SVGs by hand.

Both visuals tell the same story to the end user, with the same cards, icons and colours as the
app's panel: your sound goes through NovaSwitch to the headset while it is on, and to the
speakers while it is off. No technical detail belongs here; it lives in the README text.
"""
from pathlib import Path
from xml.sax.saxutils import escape

OUT = Path(__file__).parent
# Inner markup of logo.svg (made by build-logo.py), with its gradient id made unique.
LOGO = "".join((OUT / "logo.svg").read_text(encoding="utf-8").splitlines()[1:-1]).replace('id="t"', 'id="lg"').replace("url(#t)", "url(#lg)")

# Every visible string, per language.
T = {
    "en": dict(
        aria="NovaSwitch: your sound follows your Arctis Nova Pro headset",
        tag="Your sound follows your headset",
        sub1="Headset off or out of range: the sound moves to your speakers.",
        sub2="Back on: the sound comes back to the headset.",
        chip="Free · Windows 10 and 11",
        sound="Your sound", headset="Headset", speakers="Speakers",
        connected="Connected", off="Turned off", standby="Standby", playing="Playing",
        toast="Headset off: the sound moved to the speakers",
        steps_aria="How NovaSwitch works, in four steps",
        steps=[("Headset on", "The sound plays in your headset"),
               ("Turned off or out of range", "NovaSwitch notices right away"),
               ("Sound on the speakers", "Nothing to click"),
               ("Headset back on", "The sound returns to the headset")],
    ),
    "fr": dict(
        aria="NovaSwitch : ton son suit ton casque Arctis Nova Pro",
        tag="Ton son suit ton casque",
        sub1="Casque éteint ou hors de portée : le son passe sur tes enceintes.",
        sub2="Casque rallumé : le son revient dans le casque.",
        chip="Gratuit · Windows 10 et 11",
        sound="Ton son", headset="Casque", speakers="Enceintes",
        connected="Connecté", off="Éteint", standby="En attente", playing="Lecture",
        toast="Casque éteint : le son passe sur les enceintes",
        steps_aria="Fonctionnement de NovaSwitch, en quatre étapes",
        steps=[("Casque allumé", "Le son est dans ton casque"),
               ("Casque éteint ou trop loin", "NovaSwitch le voit tout de suite"),
               ("Son sur les enceintes", "Rien à cliquer"),
               ("Casque rallumé", "Le son revient dans le casque")],
    ),
    "es": dict(
        aria="NovaSwitch: tu sonido sigue a tus auriculares Arctis Nova Pro",
        tag="Tu sonido sigue a tus auriculares",
        sub1="Apagados o fuera de alcance: el sonido pasa a los altavoces.",
        sub2="Encendidos de nuevo: el sonido vuelve a los auriculares.",
        chip="Gratis · Windows 10 y 11",
        sound="Tu sonido", headset="Auriculares", speakers="Altavoces",
        connected="Conectados", off="Apagados", standby="En espera", playing="Sonando",
        toast="Auriculares apagados: sonido en los altavoces",
        steps_aria="Cómo funciona NovaSwitch, en cuatro pasos",
        steps=[("Auriculares encendidos", "El sonido va a tus auriculares"),
               ("Apagados o fuera de alcance", "NovaSwitch lo detecta al instante"),
               ("Sonido en los altavoces", "Sin hacer clic"),
               ("Encendidos de nuevo", "El sonido vuelve a los auriculares")],
    ),
    "de": dict(
        aria="NovaSwitch: Dein Sound folgt deinem Arctis Nova Pro Headset",
        tag="Dein Sound folgt deinem Headset",
        sub1="Headset aus oder außer Reichweite: Der Sound wechselt zu den Boxen.",
        sub2="Wieder an: Der Sound kommt zurück ins Headset.",
        chip="Kostenlos · Windows 10 und 11",
        sound="Dein Sound", headset="Headset", speakers="Boxen",
        connected="Verbunden", off="Aus", standby="Bereit", playing="Spielt",
        toast="Headset aus: Der Sound läuft über die Boxen",
        steps_aria="So funktioniert NovaSwitch, in vier Schritten",
        steps=[("Headset an", "Der Sound läuft im Headset"),
               ("Aus oder außer Reichweite", "NovaSwitch merkt es sofort"),
               ("Sound über die Boxen", "Ganz ohne Klick"),
               ("Headset wieder an", "Der Sound kommt zurück")],
    ),
    "pt-BR": dict(
        aria="NovaSwitch: seu som segue o seu headset Arctis Nova Pro",
        tag="Seu som segue o seu headset",
        sub1="Headset desligado ou fora de alcance: o som vai para as caixas.",
        sub2="Ligado de novo: o som volta para o headset.",
        chip="Grátis · Windows 10 e 11",
        sound="Seu som", headset="Headset", speakers="Caixas",
        connected="Conectado", off="Desligado", standby="Em espera", playing="Tocando",
        toast="Headset desligado: o som foi para as caixas",
        steps_aria="Como o NovaSwitch funciona, em quatro passos",
        steps=[("Headset ligado", "O som sai no seu headset"),
               ("Desligado ou fora de alcance", "O NovaSwitch percebe na hora"),
               ("Som nas caixas", "Sem precisar clicar"),
               ("Headset ligado de novo", "O som volta para o headset")],
    ),
    "zh-CN": dict(
        aria="NovaSwitch：声音跟随你的 Arctis Nova Pro 耳机",
        tag="声音跟着耳机走",
        sub1="耳机关闭或超出范围：声音自动切换到扬声器。",
        sub2="耳机重新开启：声音回到耳机。",
        chip="免费 · Windows 10 和 11",
        sound="你的声音", headset="耳机", speakers="扬声器",
        connected="已连接", off="已关闭", standby="待机", playing="播放中",
        toast="耳机已关闭：声音已切换到扬声器",
        steps_aria="NovaSwitch 工作原理，共四步",
        steps=[("耳机开启", "声音在耳机中播放"),
               ("耳机关闭或超出范围", "NovaSwitch 立即察觉"),
               ("切换到扬声器", "无需任何操作"),
               ("耳机重新开启", "声音回到耳机")],
    ),
}

# Same palette as the app's panel (Flyout.cs).
ACCENT, AMBER, GREEN, RED = "#767cfa", "#f59e0b", "#4ade80", "#f87171"
CARD, LINE, INK, MUTED = "#1c1c22", "#2c2c36", "#f0f0f4", "#96969f"
LOOP = 10  # seconds: headset on 0-40 %, off 45-88 %, back on from 93 %

HEADSET = ('<g fill="none" stroke-linecap="round" stroke-linejoin="round" stroke-width="2">'
           '<path d="M4 14v-2a8 8 0 0 1 16 0v2"/><rect x="3" y="13" width="5" height="7" rx="2"/>'
           '<rect x="16" y="13" width="5" height="7" rx="2"/></g>')
SPEAKER = ('<g fill="none" stroke-linecap="round" stroke-linejoin="round" stroke-width="2">'
           '<rect x="5" y="2" width="14" height="20" rx="3"/><circle cx="12" cy="14" r="4"/>'
           '<circle cx="12" cy="6.5" r="1"/></g>')
NOTE = ('<g fill="none" stroke-linecap="round" stroke-linejoin="round" stroke-width="2">'
        '<path d="M9 18V5l12-2v13"/><circle cx="6" cy="18" r="3"/><circle cx="18" cy="16" r="3"/></g>')

STYLE = f"""
  text {{ font-family: "Segoe UI", system-ui, -apple-system, "Microsoft YaHei", "PingFang SC", sans-serif; }}
  .h1 {{ font-size: 54px; font-weight: 700; fill: #f4f4f6; letter-spacing: -1px; }}
  .tag {{ font-size: 22px; fill: #e8e8f0; font-weight: 600; }}
  .sub {{ font-size: 16px; fill: #8b8b9e; }}
  .t {{ font-size: 15px; fill: {INK}; font-weight: 600; }}
  .s {{ font-size: 13px; fill: {MUTED}; }}
  .on {{ animation: on {LOOP}s cubic-bezier(.22,1,.36,1) infinite; }}
  @keyframes on {{ 0%, 40% {{ opacity: 1; }} 45%, 88% {{ opacity: 0; }} 93%, 100% {{ opacity: 1; }} }}
  .off {{ opacity: 0; animation: off {LOOP}s cubic-bezier(.22,1,.36,1) infinite; }}
  @keyframes off {{ 0%, 40% {{ opacity: 0; }} 45%, 88% {{ opacity: 1; }} 93%, 100% {{ opacity: 0; }} }}
  .flow {{ stroke-dasharray: 5 7; animation: flow .9s linear infinite; }}
  @keyframes flow {{ to {{ stroke-dashoffset: -12; }} }}
  .toast {{ opacity: 0; animation: toast {LOOP}s cubic-bezier(.22,1,.36,1) infinite; }}
  @keyframes toast {{ 0%, 46% {{ opacity: 0; transform: translateY(10px); }} 51%, 82% {{ opacity: 1; transform: none; }} 87%, 100% {{ opacity: 0; transform: translateY(10px); }} }}
  @media (prefers-reduced-motion: reduce) {{
    .flow, .toast, .off {{ animation: none; }}
    .on {{ animation: none; opacity: 1; }}
  }}
"""


def icon(glyph, x, y, size, color):
    return f'<svg x="{x}" y="{y}" width="{size}" height="{size}" viewBox="0 0 24 24" stroke="{color}">{glyph}</svg>'


def chip(x, text):
    """Pill with a short text; its width follows the text."""
    w = 32 + sum(13 if ord(c) > 0x2e80 else 7 for c in text)
    return (f'<rect x="{x}" width="{w}" height="34" rx="9" fill="#ffffff" fill-opacity=".06" stroke="#ffffff" stroke-opacity=".08"/>'
            f'<text x="{x + 16}" y="22" class="sub" style="font-size:13px">{text}</text>'), w


def output(x, y, glyph, color, title, state_on, state_off, active):
    """An output card. `active` is the class ("on" or "off") of the phase where it plays."""
    idle = "off" if active == "on" else "on"
    return f'''<g transform="translate({x} {y})">
    <rect width="200" height="84" rx="14" fill="{CARD}" stroke="{LINE}"/>
    <rect width="200" height="84" rx="14" fill="{color}" fill-opacity=".08" stroke="{color}" stroke-width="1.5" class="{active}"/>
    <g class="{active}">{icon(glyph, 20, 26, 32, color)}</g><g class="{idle}">{icon(glyph, 20, 26, 32, "#4a4a56")}</g>
    <text x="68" y="38" class="t">{title}</text>
    <g class="on"><circle cx="72" cy="54" r="3.5" fill="{state_on[1]}"/><text x="82" y="59" class="s">{state_on[0]}</text></g>
    <g class="off"><circle cx="72" cy="54" r="3.5" fill="{state_off[1]}"/><text x="82" y="59" class="s">{state_off[0]}</text></g>
  </g>'''


def scene(t):
    """Your sound -> NovaSwitch -> headset or speakers, in a 560x384 box."""
    return f'''
  <rect width="560" height="384" rx="18" fill="#141418" stroke="{LINE}"/>

  <g transform="translate(28 150)">
    <rect width="132" height="84" rx="14" fill="{CARD}" stroke="{LINE}"/>
    {icon(NOTE, 50, 14, 32, INK)}
    <text x="66" y="68" class="s" text-anchor="middle" style="fill:{INK}">{t["sound"]}</text>
  </g>
  <path d="M160 192 H200" stroke="{ACCENT}" stroke-width="2" class="flow"/>

  <svg x="200" y="156" width="72" height="72" viewBox="0 0 256 256">{LOGO}</svg>

  <path d="M272 184 C304 184 300 118 332 118" stroke="{LINE}" stroke-width="2" fill="none"/>
  <path d="M272 200 C304 200 300 266 332 266" stroke="{LINE}" stroke-width="2" fill="none"/>
  <path d="M272 184 C304 184 300 118 332 118" stroke="{ACCENT}" stroke-width="2.5" fill="none" class="flow on"/>
  <path d="M272 200 C304 200 300 266 332 266" stroke="{AMBER}" stroke-width="2.5" fill="none" class="flow off"/>

  {output(332, 76, HEADSET, ACCENT, t["headset"], (t["connected"], GREEN), (t["off"], RED), "on")}
  {output(332, 224, SPEAKER, AMBER, t["speakers"], (t["standby"], "#4a4a56"), (t["playing"], AMBER), "off")}

  <g transform="translate(28 322)"><g class="toast">
    <rect width="504" height="40" rx="10" fill="{CARD}" stroke="{LINE}"/>
    {icon(SPEAKER, 14, 10, 20, AMBER)}
    <text x="44" y="25" class="s" style="fill:{INK}">{t["toast"]}</text>
  </g></g>
'''


def header(t):
    c1, w1 = chip(0, "Arctis Nova Pro Wireless")
    c2, _ = chip(w1 + 10, t["chip"])
    return f'''<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1200 440" width="1200" height="440" role="img" aria-label="{t["aria"]}">
<style>{STYLE}</style>
<defs>
  <radialGradient id="glow" cx=".2" cy="0" r=".9"><stop offset="0" stop-color="{ACCENT}" stop-opacity=".2"/><stop offset="1" stop-color="{ACCENT}" stop-opacity="0"/></radialGradient>
  <radialGradient id="glow2" cx="1" cy="1" r=".7"><stop offset="0" stop-color="#8b5cf6" stop-opacity=".16"/><stop offset="1" stop-color="#8b5cf6" stop-opacity="0"/></radialGradient>
</defs>
<rect width="1200" height="440" rx="24" fill="#0b0b10"/>
<rect width="1200" height="440" rx="24" fill="url(#glow)"/>
<rect width="1200" height="440" rx="24" fill="url(#glow2)"/>

<g transform="translate(64 160)">
  <svg x="0" y="-52" width="54" height="54" viewBox="0 0 256 256">{LOGO}</svg>
  <text x="68" y="-8" class="h1">NovaSwitch</text>
  <text x="0" y="44" class="tag">{t["tag"]}</text>
  <text x="0" y="74" class="sub">{t["sub1"]}</text>
  <text x="0" y="98" class="sub">{t["sub2"]}</text>
  <g transform="translate(0 130)">{c1}{c2}</g>
</g>

<g transform="translate(600 28)">{scene(t)}</g>
</svg>
'''


def steps(t):
    """The same story in four cards, lit one after another, with the scene's icons and colours."""
    looks = [(HEADSET, ACCENT), (HEADSET, RED), (SPEAKER, AMBER), (HEADSET, ACCENT)]
    n, step = len(t["steps"]), 2.0
    total = n * step
    out = []
    for i, ((title, sub), (glyph, color)) in enumerate(zip(t["steps"], looks)):
        x = 27 + i * 292
        a, b = i / n * 100, (i + 1) / n * 100
        out.append(f'''
  <style>@keyframes s{i} {{ 0%, {max(a - .1, 0):.1f}% {{ opacity: .35; }} {a + 3:.1f}%, {b - 3:.1f}% {{ opacity: 1; }} {b + 3:.1f}%, 100% {{ opacity: .35; }} }}
  .s{i} {{ animation: s{i} {total}s ease-in-out infinite; }}</style>
  <g transform="translate({x} 36)"><g class="s{i}">
    <rect width="270" height="118" rx="14" fill="{CARD}" stroke="{LINE}"/>
    <rect x="20" y="20" width="40" height="40" rx="10" fill="{color}" fill-opacity=".12"/>
    {icon(glyph, 28, 28, 24, color)}
    <text x="250" y="44" class="s" text-anchor="end" style="fill:#4a4a56;font-weight:600">{i + 1}</text>
    <text x="20" y="86" class="t">{title}</text>
    <text x="20" y="106" class="s">{sub}</text>
  </g></g>''')
        if i < n - 1:
            out.append(f'<path d="M{x + 274} 95 H{x + 288}" stroke="{LINE}" stroke-width="2"/>')
    return f'''<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1200 190" width="1200" height="190" role="img" aria-label="{t["steps_aria"]}">
<style>{STYLE}
  @media (prefers-reduced-motion: reduce) {{ {", ".join(f".s{i}" for i in range(n))} {{ animation: none; }} }}
</style>
<rect width="1200" height="190" rx="20" fill="#0b0b10"/>{"".join(out)}
</svg>
'''


for lang, raw in T.items():
    t = {k: escape(v) if isinstance(v, str) else v for k, v in raw.items()}
    t["steps"] = [(escape(a), escape(b)) for a, b in raw["steps"]]
    suffix = "" if lang == "en" else f".{lang}"
    for name, content in ((f"header{suffix}.svg", header(t)), (f"how-it-works{suffix}.svg", steps(t))):
        (OUT / name).write_text(content, encoding="utf-8")
        print("wrote", name)
