"""Generates the animated README visuals next to this script, one set per language:
header.svg and how-it-works.svg (English), header.<lang>.svg and how-it-works.<lang>.svg.

Usage: python docs/assets/build-headers.py
Edit this file and rerun it, never the SVGs by hand.
"""
from pathlib import Path
from xml.sax.saxutils import escape

OUT = Path(__file__).parent
# Inner markup of logo.svg (made by build-logo.py), with its gradient id made unique.
LOGO = "".join((OUT / "logo.svg").read_text(encoding="utf-8").splitlines()[1:-1]).replace('id="t"', 'id="lg"').replace("url(#t)", "url(#lg)")

# Every visible string, per language. chipw is the width of the second chip in the header.
T = {
    "en": dict(
        aria="NovaSwitch: Sonar audio follows your Arctis Nova Pro headset",
        tag="Your sound follows your headset",
        sub1="Headset off or out of range: Sonar switches to your speakers.",
        sub2="Back on: the sound comes back to the headset.",
        chip="Windows tray · .NET", chipw=150,
        on="headset on", off="headset off", wireless="wireless", confirm="confirm 150 ms",
        headset="Headset", speakers="Speakers", output="output",
        toast="Headset disconnected → Speakers",
        steps_aria="How NovaSwitch works, in five steps",
        steps=[("Find GG", "coreProps.json · 127.0.0.1"),
               ("Read the radio link", "isConnected every 500 ms"),
               ("Confirm the change", "read again after 150 ms"),
               ("Switch Sonar monitoring", "PUT, then read back"),
               ("Keep it in sync", "resync 30 s · retry 6 s")],
    ),
    "fr": dict(
        aria="NovaSwitch : le son de Sonar suit ton casque Arctis Nova Pro",
        tag="Ton son suit ton casque",
        sub1="Casque éteint ou hors de portée : Sonar passe sur tes enceintes.",
        sub2="Casque rallumé : le son revient dans le casque.",
        chip="Zone de notification · .NET", chipw=206,
        on="casque allumé", off="casque éteint", wireless="sans fil", confirm="vérif. 150 ms",
        headset="Casque", speakers="Enceintes", output="sortie",
        toast="Casque déconnecté → Enceintes",
        steps_aria="Fonctionnement de NovaSwitch, en cinq étapes",
        steps=[("Trouver GG", "coreProps.json · 127.0.0.1"),
               ("Lire la liaison radio", "isConnected toutes les 500 ms"),
               ("Confirmer le changement", "relecture après 150 ms"),
               ("Basculer le monitoring", "PUT, puis relecture"),
               ("Rester synchronisé", "resync 30 s · essai 6 s")],
    ),
    "es": dict(
        aria="NovaSwitch: el audio de Sonar sigue a tus auriculares Arctis Nova Pro",
        tag="Tu sonido sigue a tus auriculares",
        sub1="Auriculares apagados o fuera de alcance: Sonar pasa a los altavoces.",
        sub2="Encendidos de nuevo: el sonido vuelve a los auriculares.",
        chip="Bandeja de Windows · .NET", chipw=194,
        on="encendidos", off="apagados", wireless="inalámbricos", confirm="confirma 150 ms",
        headset="Auriculares", speakers="Altavoces", output="salida",
        toast="Auriculares desconectados → Altavoces",
        steps_aria="Cómo funciona NovaSwitch, en cinco pasos",
        steps=[("Encontrar GG", "coreProps.json · 127.0.0.1"),
               ("Leer el enlace de radio", "isConnected cada 500 ms"),
               ("Confirmar el cambio", "relee tras 150 ms"),
               ("Cambiar el monitoring", "PUT y relectura"),
               ("Mantenerse en sincronía", "resync 30 s · reintento 6 s")],
    ),
    "de": dict(
        aria="NovaSwitch: Sonar-Audio folgt deinem Arctis Nova Pro Headset",
        tag="Dein Sound folgt deinem Headset",
        sub1="Headset aus oder außer Reichweite: Sonar wechselt zu den Boxen.",
        sub2="Wieder an: Der Sound kommt zurück ins Headset.",
        chip="Windows-Infobereich · .NET", chipw=196,
        on="Headset an", off="Headset aus", wireless="kabellos", confirm="prüft 150 ms",
        headset="Headset", speakers="Boxen", output="Ausgabe",
        toast="Headset getrennt → Boxen",
        steps_aria="So funktioniert NovaSwitch, in fünf Schritten",
        steps=[("GG finden", "coreProps.json · nur 127.0.0.1"),
               ("Funkverbindung lesen", "isConnected alle 500 ms"),
               ("Wechsel bestätigen", "nach 150 ms erneut lesen"),
               ("Monitoring umschalten", "PUT, dann prüfen"),
               ("Synchron bleiben", "Abgleich 30 s · Retry 6 s")],
    ),
    "pt-BR": dict(
        aria="NovaSwitch: o áudio do Sonar segue o seu headset Arctis Nova Pro",
        tag="Seu som segue o seu headset",
        sub1="Headset desligado ou fora de alcance: o Sonar muda para as caixas.",
        sub2="Ligado de novo: o som volta para o headset.",
        chip="Bandeja do Windows · .NET", chipw=194,
        on="headset ligado", off="headset desligado", wireless="sem fio", confirm="confirma 150 ms",
        headset="Headset", speakers="Caixas", output="saída",
        toast="Headset desconectado → Caixas",
        steps_aria="Como o NovaSwitch funciona, em cinco passos",
        steps=[("Encontrar o GG", "coreProps.json · 127.0.0.1"),
               ("Ler o link de rádio", "isConnected a cada 500 ms"),
               ("Confirmar a mudança", "relê após 150 ms"),
               ("Trocar o monitoring", "PUT e releitura"),
               ("Manter sincronizado", "resync 30 s · repete 6 s")],
    ),
    "zh-CN": dict(
        aria="NovaSwitch：Sonar 音频跟随你的 Arctis Nova Pro 耳机",
        tag="声音跟着耳机走",
        sub1="耳机关闭或超出范围：Sonar 自动切换到扬声器。",
        sub2="耳机重新开启：声音回到耳机。",
        chip="Windows 托盘 · .NET", chipw=150,
        on="耳机已开启", off="耳机已关闭", wireless="无线", confirm="确认 150 ms",
        headset="耳机", speakers="扬声器", output="输出",
        toast="耳机已断开 → 扬声器",
        steps_aria="NovaSwitch 工作原理，共五步",
        steps=[("查找 GG", "coreProps.json · 仅 127.0.0.1"),
               ("读取无线连接", "每 500 ms 读取 isConnected"),
               ("确认变化", "150 ms 后再次读取"),
               ("切换 Sonar 监听", "PUT，然后回读确认"),
               ("保持同步", "30 s 同步 · 6 s 重试")],
    ),
}

ACCENT, AMBER, RED, GREEN = "#818cf8", "#f5a623", "#f85149", "#4ade80"
LOOP = 10  # seconds: connected 0-40 %, headset off 45-88 %, back on at 93 %

HEADSET = ('<g fill="none" stroke-linecap="round" stroke-linejoin="round">'
           '<path d="M4 14v-2a8 8 0 0 1 16 0v2" stroke-width="2.2"/>'
           '<rect x="3" y="13" width="5" height="7" rx="2" stroke-width="2.2"/>'
           '<rect x="16" y="13" width="5" height="7" rx="2" stroke-width="2.2"/></g>')
SPEAKER = ('<g fill="none" stroke-linecap="round" stroke-linejoin="round" stroke-width="2.2">'
           '<rect x="5" y="2" width="14" height="20" rx="3"/><circle cx="12" cy="14" r="4"/>'
           '<circle cx="12" cy="6.5" r="1"/></g>')

STYLE = f"""
  text {{ font-family: "Segoe UI", system-ui, -apple-system, "Microsoft YaHei", "PingFang SC", sans-serif; }}
  .h1 {{ font-size: 54px; font-weight: 700; fill: #f4f4f6; letter-spacing: -1px; }}
  .tag {{ font-size: 22px; fill: #e8e8f0; font-weight: 600; }}
  .sub {{ font-size: 16px; fill: #8b8b9e; }}
  .t {{ font-size: 14px; fill: #ececef; font-weight: 600; }}
  .m {{ font-size: 12px; fill: #8b8b9e; font-family: Consolas, ui-monospace, monospace; }}
  .s {{ font-size: 12px; fill: #8b8b9e; }}
  .on {{ animation: on {LOOP}s cubic-bezier(.22,1,.36,1) infinite; }}
  @keyframes on {{ 0%, 40% {{ opacity: 1; }} 45%, 88% {{ opacity: 0; }} 93%, 100% {{ opacity: 1; }} }}
  .off {{ opacity: 0; animation: off {LOOP}s cubic-bezier(.22,1,.36,1) infinite; }}
  @keyframes off {{ 0%, 40% {{ opacity: 0; }} 45%, 88% {{ opacity: 1; }} 93%, 100% {{ opacity: 0; }} }}
  .flow {{ stroke-dasharray: 6 8; animation: flow .8s linear infinite; }}
  @keyframes flow {{ to {{ stroke-dashoffset: -14; }} }}
  .wave {{ transform-box: fill-box; transform-origin: left center; animation: wave 1.6s ease-out infinite; }}
  @keyframes wave {{ 0% {{ opacity: 0; transform: scale(.6); }} 30% {{ opacity: 1; }} 100% {{ opacity: 0; transform: scale(1.25); }} }}
  .poll {{ animation: poll .5s ease-in-out infinite alternate; }}
  @keyframes poll {{ from {{ opacity: .35; }} to {{ opacity: 1; }} }}
  .confirm {{ opacity: 0; animation: confirm {LOOP}s ease-out infinite; }}
  @keyframes confirm {{ 0%, 40% {{ opacity: 0; }} 41%, 44% {{ opacity: 1; }} 46%, 88% {{ opacity: 0; }} 89%, 92% {{ opacity: 1; }} 94%, 100% {{ opacity: 0; }} }}
  .toast {{ opacity: 0; animation: toast {LOOP}s cubic-bezier(.22,1,.36,1) infinite; }}
  @keyframes toast {{ 0%, 45% {{ opacity: 0; transform: translateY(14px); }} 50%, 80% {{ opacity: 1; transform: none; }} 86%, 100% {{ opacity: 0; transform: translateY(14px); }} }}
  .breathe {{ transform-box: fill-box; transform-origin: center; animation: breathe 2.2s ease-in-out infinite; }}
  @keyframes breathe {{ 50% {{ transform: scale(1.35); }} }}
  @media (prefers-reduced-motion: reduce) {{
    .flow, .wave, .poll, .breathe, .confirm, .toast, .off {{ animation: none; }}
    .on {{ animation: none; opacity: 1; }}
  }}
"""


def icon(glyph, x, y, size, color, extra=""):
    return f'<svg x="{x}" y="{y}" width="{size}" height="{size}" viewBox="0 0 24 24" stroke="{color}" {extra}>{glyph}</svg>'


def card(x, y, w, h, title, sub, glyph=None, color=ACCENT, cls=""):
    g = icon(glyph, 14, (h - 26) / 2, 26, color) if glyph else ""
    tx = 52 if glyph else 16
    return (f'<g transform="translate({x} {y})" class="{cls}">'
            f'<rect width="{w}" height="{h}" rx="12" fill="#1a1a24" stroke="#262633"/>{g}'
            f'<text x="{tx}" y="{h / 2 - 2}" class="t">{title}</text>'
            f'<text x="{tx}" y="{h / 2 + 16}" class="m">{sub}</text></g>')


def lit(x, y, w, h, color, cls):
    """Coloured outline drawn over a card while it is the active one."""
    return (f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="12" fill="{color}" fill-opacity=".08" '
            f'stroke="{color}" stroke-width="1.5" class="{cls}"/>')


def scene(t):
    """The routing scene, drawn in a 560x384 box."""
    return f'''
  <rect width="560" height="384" rx="16" fill="#13131b" stroke="#262633"/>
  <text x="24" y="38" class="t">Sonar · monitoring</text>
  <g class="on"><rect x="414" y="20" width="122" height="26" rx="13" fill="{ACCENT}" fill-opacity=".14"/>
    <circle cx="430" cy="33" r="4.5" fill="{ACCENT}" class="breathe"/><text x="442" y="38" class="s" style="fill:{ACCENT};font-weight:600">{t["on"]}</text></g>
  <g class="off"><rect x="414" y="20" width="122" height="26" rx="13" fill="{RED}" fill-opacity=".14"/>
    <circle cx="430" cy="33" r="4.5" fill="{RED}"/><text x="442" y="38" class="s" style="fill:{RED};font-weight:600">{t["off"]}</text></g>

  <!-- headset and radio link -->
  <g transform="translate(24 76)">
    <rect width="150" height="96" rx="12" fill="#1a1a24" stroke="#262633"/>
    <g class="on">{icon(HEADSET, 14, 30, 34, ACCENT)}</g><g class="off">{icon(HEADSET, 14, 30, 34, "#4b4b5c")}</g>
    <text x="58" y="44" class="t">Nova Pro</text><text x="58" y="62" class="m">{t["wireless"]}</text>
  </g>
  <g class="on" stroke="{ACCENT}" stroke-width="2" fill="none" stroke-linecap="round">
    <path class="wave" d="M92 182 q8 12 0 24"/><path class="wave" style="animation-delay:.4s" d="M100 178 q12 16 0 32"/>
    <path class="wave" style="animation-delay:.8s" d="M108 174 q16 20 0 40"/>
  </g>
  <g class="off"><path d="M90 186 l16 16 M106 186 l-16 16" stroke="{RED}" stroke-width="2.4" stroke-linecap="round"/></g>
  <g transform="translate(24 222)">
    <rect width="150" height="80" rx="12" fill="#1a1a24" stroke="#262633"/>
    <text x="16" y="34" class="t">SteelSeries GG</text>
    <text x="16" y="56" class="m">isConnected:</text>
    <text x="108" y="56" class="m on" style="fill:{ACCENT}">true</text>
    <text x="108" y="56" class="m off" style="fill:{RED}">false</text>
  </g>

  <!-- GG -> NovaSwitch -->
  <path d="M174 262 H214" stroke="#3a3a4a" stroke-width="2"/>
  <path d="M174 262 H214" stroke="{ACCENT}" stroke-width="2" class="flow"/>
  <g transform="translate(214 214)">
    <rect width="130" height="96" rx="14" fill="#1a1a24" stroke="{ACCENT}" stroke-opacity=".5"/>
    <text x="65" y="40" class="t" text-anchor="middle">NovaSwitch</text>
    <circle cx="36" cy="62" r="3.5" fill="{ACCENT}" class="poll"/><text x="46" y="66" class="m">500 ms</text>
    <text x="65" y="86" class="m confirm" text-anchor="middle" style="fill:{AMBER}">{t["confirm"]}</text>
  </g>

  <!-- routes -->
  <path d="M344 250 C380 250 370 116 396 116" stroke="#2a2a38" stroke-width="2" fill="none"/>
  <path d="M344 274 C380 274 370 304 396 304" stroke="#2a2a38" stroke-width="2" fill="none"/>
  <path d="M344 250 C380 250 370 116 396 116" stroke="{ACCENT}" stroke-width="2.5" fill="none" class="flow on"/>
  <path d="M344 274 C380 274 370 304 396 304" stroke="{AMBER}" stroke-width="2.5" fill="none" class="flow off"/>
  {card(396, 76, 140, 80, t["headset"], t["output"], HEADSET, ACCENT)}
  {lit(396, 76, 140, 80, ACCENT, "on")}
  {card(396, 264, 140, 80, t["speakers"], t["output"], SPEAKER, AMBER)}
  {lit(396, 264, 140, 80, AMBER, "off")}

  <!-- toast -->
  <g transform="translate(24 318)"><g class="toast">
    <rect width="320" height="50" rx="10" fill="#202028" stroke="#ffffff" stroke-opacity=".1"/>
    {icon(SPEAKER, 12, 13, 24, AMBER)}
    <text x="46" y="22" class="t" style="font-size:13px">{t["toast"]}</text>
    <text x="46" y="39" class="m" style="font-size:11px">PUT /streamRedirections/monitoring</text>
  </g></g>
'''


def header(t):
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
  <g transform="translate(0 130)">
    <rect width="168" height="34" rx="9" fill="#ffffff" fill-opacity=".06" stroke="#ffffff" stroke-opacity=".08"/>
    <text x="16" y="22" class="sub" style="font-size:13px">Arctis Nova Pro Wireless</text>
    <rect x="178" width="{t["chipw"]}" height="34" rx="9" fill="#ffffff" fill-opacity=".06" stroke="#ffffff" stroke-opacity=".08"/>
    <text x="194" y="22" class="sub" style="font-size:13px">{t["chip"]}</text>
  </g>
</g>

<g transform="translate(600 28)">{scene(t)}</g>
</svg>
'''


def steps(t):
    """How it works: the five steps, lit one after another."""
    items = t["steps"]
    n, step = len(items), 1.6
    total = n * step
    out = []
    for i, (title, sub) in enumerate(items):
        x = 24 + i * 230
        a, b = i / n * 100, (i + 1) / n * 100
        out.append(f'''
  <style>@keyframes s{i} {{ 0%, {max(a - .1, 0):.1f}% {{ opacity: .3; }} {a + 2:.1f}%, {b - 2:.1f}% {{ opacity: 1; }} {b + 4:.1f}%, 100% {{ opacity: .3; }} }}
  .s{i} {{ animation: s{i} {total}s ease-in-out infinite; }}</style>
  <g transform="translate({x} 40)"><g class="s{i}">
    <rect width="210" height="110" rx="14" fill="#1a1a24" stroke="{ACCENT}" stroke-opacity=".45"/>
    <circle cx="30" cy="32" r="14" fill="{ACCENT}" fill-opacity=".15"/>
    <text x="30" y="37" class="t" text-anchor="middle" style="fill:{ACCENT}">{i + 1}</text>
    <text x="18" y="74" class="t">{title}</text>
    <text x="18" y="94" class="m" style="font-size:11px">{sub}</text>
  </g></g>''')
        if i < n - 1:
            out.append(f'<path d="M{x + 212} 95 H{x + 228}" stroke="{ACCENT}" stroke-width="2" class="flow"/>')
    return f'''<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1200 190" width="1200" height="190" role="img" aria-label="{t["steps_aria"]}">
<style>{STYLE}
  @media (prefers-reduced-motion: reduce) {{ {" ".join(f".s{i}" for i in range(n))} {{ animation: none; }} }}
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
