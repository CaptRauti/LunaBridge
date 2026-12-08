import os

# Die SVGs sind nur die QUELLE - sie gehoeren NICHT ins Plugin-Verzeichnis.
# Laege dort neben jedem .png ein gleichnamiges .svg, meldet der Validator
# "multiple files named X found" (er nimmt dann das SVG statt das PNG).
SRC = os.path.join(os.path.dirname(os.path.abspath(__file__)), "icons")
ACT = os.path.join(SRC, "actions")
PLG = os.path.join(SRC, "plugin")
os.makedirs(ACT, exist_ok=True)
os.makedirs(PLG, exist_ok=True)

GREY = "#9aa0a6"
DIM = "#5c6166"
RED = "#ff5252"
BLUE = "#4da3ff"
AMBER = "#ffb020"
GREEN = "#2fd17a"
FG = "#e8eaed"

def svg(body, bg="#1b1d20"):
    return f'''<svg xmlns="http://www.w3.org/2000/svg" width="144" height="144" viewBox="0 0 144 144">
<rect x="6" y="6" width="132" height="132" rx="26" fill="{bg}" stroke="#00000055" stroke-width="2"/>
{body}
</svg>'''

def rec(color):
    return svg(f'<circle cx="72" cy="72" r="34" fill="none" stroke="{color}" stroke-width="8"/>'
               f'<circle cx="72" cy="72" r="17" fill="{color}"/>')

def track(color):
    return svg(f'<circle cx="72" cy="72" r="30" fill="none" stroke="{color}" stroke-width="7"/>'
               f'<circle cx="72" cy="72" r="6" fill="{color}"/>'
               f'<path d="M72 24 v18 M72 102 v18 M24 72 h18 M102 72 h18" stroke="{color}" stroke-width="7" stroke-linecap="round"/>')

def patrol(color):
    return svg(f'<path d="M30 72 h84" stroke="{color}" stroke-width="8" stroke-linecap="round"/>'
               f'<path d="M46 54 L28 72 L46 90" fill="none" stroke="{color}" stroke-width="8" stroke-linecap="round" stroke-linejoin="round"/>'
               f'<path d="M98 54 L116 72 L98 90" fill="none" stroke="{color}" stroke-width="8" stroke-linecap="round" stroke-linejoin="round"/>'
               f'<circle cx="72" cy="72" r="7" fill="{color}"/>')

def replay(color):
    return svg(f'<path d="M108 72 a36 36 0 1 1 -14 -28" fill="none" stroke="{color}" stroke-width="8" stroke-linecap="round"/>'
               f'<path d="M96 30 L100 48 L82 50 Z" fill="{color}"/>')

def preset(color):
    return svg(f'<circle cx="72" cy="72" r="34" fill="none" stroke="{color}" stroke-width="6"/>'
               f'<circle cx="72" cy="72" r="16" fill="none" stroke="{color}" stroke-width="6"/>'
               f'<circle cx="72" cy="72" r="4" fill="{color}"/>'
               f'<path d="M72 26 v12 M72 106 v12 M26 72 h12 M106 72 h12" stroke="{color}" stroke-width="6" stroke-linecap="round"/>')

def battery(color, filled):
    seg = ""
    x = 34
    for i in range(filled):
        seg += f'<rect x="{x}" y="58" width="16" height="28" rx="3" fill="{color}"/>'
        x += 20
    return svg(f'<rect x="30" y="50" width="84" height="44" rx="10" fill="none" stroke="{color}" stroke-width="7"/>'
               f'<rect x="116" y="62" width="10" height="20" rx="3" fill="{color}"/>' + seg)

def openic(color):
    return svg(f'<rect x="26" y="34" width="92" height="76" rx="12" fill="none" stroke="{color}" stroke-width="7"/>'
               f'<path d="M62 56 L92 72 L62 88 Z" fill="{color}"/>')

ICONS = {
    "record_off": rec(DIM), "record_on": rec(RED), "record": rec(DIM),
    "tracking_off": track(DIM), "tracking_on": track(BLUE), "tracking": track(DIM),
    "patrol_off": patrol(DIM), "patrol_on": patrol(AMBER), "patrol": patrol(DIM),
    "replay": replay(FG),
    "preset": preset(FG),
    "status_ok": battery(GREEN, 3), "status_warn": battery(AMBER, 1), "status_off": battery(DIM, 0), "status": battery(GREEN, 3),
    "open": openic(FG),
}
for name, content in ICONS.items():
    with open(os.path.join(ACT, name + ".svg"), "w", encoding="utf-8") as f:
        f.write(content)

# Plugin-/Kategorie-Icons
plugin_icon = svg(
    f'<circle cx="72" cy="72" r="34" fill="none" stroke="{RED}" stroke-width="8"/>'
    f'<circle cx="72" cy="72" r="17" fill="{RED}"/>'
    f'<path d="M72 20 v14 M72 110 v14 M20 72 h14 M110 72 h14" stroke="{FG}" stroke-width="6" stroke-linecap="round"/>',
    bg="#101214")
with open(os.path.join(PLG, "icon.svg"), "w", encoding="utf-8") as f:
    f.write(plugin_icon)
with open(os.path.join(PLG, "category.svg"), "w", encoding="utf-8") as f:
    f.write(plugin_icon)

print("SVG geschrieben:", len(ICONS) + 2)
