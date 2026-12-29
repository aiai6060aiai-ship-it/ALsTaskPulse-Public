# SPDX-License-Identifier: MPL-2.0
"""Optional rebuild of the bundled timer typeface with fontTools. No system install."""
from pathlib import Path
from fontTools.fontBuilder import FontBuilder
from fontTools.pens.ttGlyphPen import TTGlyphPen


# Seven by ten units. Outer contours run clockwise, counters counterclockwise.
box = "01 09 19 1A 6A 69 79 71 61 60 10 11"
forms = {
    "0": [box, "22 52 58 28"],
    "1": ["00 02 22 27 07 08 18 19 29 2A 4A 42 62 60"],
    "2": ["00 05 15 16 56 58 08 09 19 1A 6A 69 79 75 65 64 24 22 72 70"],
    "3": ["00 02 52 54 24 26 56 58 08 0A 6A 69 79 76 66 64 74 71 61 60"],
    "4": ["03 07 17 18 28 29 39 3A 6A 65 75 73 63 60 40 43", "25 45 48 38 37 27"],
    "5": ["00 02 52 54 04 0A 7A 78 28 26 66 65 75 71 61 60"],
    "6": ["01 09 19 1A 7A 78 28 26 66 65 75 71 61 60 10 11", "22 52 54 24"],
    "7": ["08 0A 7A 76 66 64 54 52 42 40 20 22 32 34 44 46 56 58"],
    "8": [box, "22 52 54 24", "26 56 58 28"],
    "9": ["00 02 52 54 14 15 05 09 19 1A 6A 69 79 71 61 60", "26 56 58 28"],
    ":": ["02 04 24 22", "06 08 28 26"],
    "+": ["04 06 26 28 48 46 66 64 44 42 22 24"],
    "/": ["00 02 12 14 24 26 36 38 48 4A 6A 68 58 56 46 44 34 32 22 20"],
    " ": [],
}

font = FontBuilder(1040, isTTF=True)
codes = {ord(c): f"uni{ord(c):04X}" for c in forms}
glyphs = {".notdef": TTGlyphPen(None).glyph()}
metrics = {".notdef": (720, 0)}
for char, paths in forms.items():
    pen = TTGlyphPen(None)
    for path in paths:
        points = [(80 + int(x) * 80, int(y, 16) * 80) for x, y in path.split()]
        pen.moveTo(points[0])
        for point in points[1:]:
            pen.lineTo(point)
        pen.closePath()
    name = codes[ord(char)]
    glyphs[name] = pen.glyph()
    metrics[name] = (320 if char in ": " else 720, 0 if char == " " else 80)

font.setupGlyphOrder(list(glyphs))
font.setupCharacterMap(codes)
font.setupGlyf(glyphs)
font.setupHorizontalMetrics(metrics)
font.setupHorizontalHeader(ascent=960, descent=-160)
font.setupNameTable(dict(familyName="Pulse Grid", styleName="Regular",
                        fullName="Pulse Grid Regular", psName="PulseGrid-Regular",
                        uniqueFontIdentifier="ALsTaskPulse-PulseGrid-1.0", version="Version 1.0"))
font.setupOS2(sTypoAscender=960, sTypoDescender=-160, usWinAscent=960, usWinDescent=160,
              fsType=0, sCapHeight=800)
font.setupPost()
font.font["head"].created = font.font["head"].modified = 3850000000
font.font.recalcTimestamp = False
font.save(Path(__file__).resolve().parents[1] / "src" / "Assets" / "PulseGrid.ttf")
