# Makes menu.font, the menu's font for a PC without Consolas, which the build puts inside MONOLITH.dll: Noto Sans Mono,
# regular and bold, in a Unity asset bundle. That is the only way this game's Unity loads a font that is not installed
# (new Font(path) gives an empty one).
# The font: unhinted/variable/NotoSansMono[wdth,wght].ttf in NotoSansMono-v2.014.zip from https://github.com/notofonts/latin-greek-cyrillic/releases
# Needs fontTools. Run: python font/make.py "NotoSansMono[wdth,wght].ttf"
import io, struct, sys
from fontTools.subset import Options, Subsetter
from fontTools.ttLib import TTFont
from fontTools.varLib.instancer import instantiateVariableFont
from fontTools.pens.ttGlyphPen import TTGlyphPen

X, Y = 0.55 / 0.6, 0.638 / 0.714            # letter width and height of a capital, Consolas / Noto Sans Mono

UNITY, WINDOWS = b'2021.3.45f2\0', 19       # the game's Unity version and build target: a bundle for another one may be refused
MATERIAL, TEXTURE, FONT, BUNDLE = 21, 28, 128, 142
# Unity's mark of how each of these is laid out in this version, as in the game's own files
LAYOUT = {MATERIAL: 'c60098ac66a28b50aa0580db11bf018c', TEXTURE: '0d08414cfd5bdb0d22792011bda9ab26', FONT: '6a15532222689268bc8a148f4e84e7ab', BUNDLE: '97da5f4688e45a57c8b42d4f42497297'}

def blob(b): return struct.pack('<i', len(b)) + b + b'\0' * (-len(b) % 4)
def text(t): return blob(t.encode())
def ref(pid, file=0): return struct.pack('<iq', file, pid)
def ints(*n): return struct.pack('<%di' % len(n), *n)
def floats(*n): return struct.pack('<%df' % len(n), *n)
def pad(b, n): return b + b'\0' * (-len(b) % n)

# what every font of a Unity game has beside it: a material with Unity's own text shader, and an empty texture
def material(texture):
    return text('Font Material') + ref(10101, 1) + ints(0, 0, 4, 0, -1, 0, 0, 1) + text('_MainTex') + ref(texture) + floats(1, 1, 0, 0) + ints(0, 0, 1) + text('_Color') + floats(1, 1, 1, 1) + ints(0)
def texture():
    return text('Font Texture') + ints(4, 0, 0, 0, 0, 0, 4, 1, 0, 0, 0, 2, 1, 1) + ints(*[0] * 12)

def font(name, ttf, material, texture):
    at = {ttf[i:i + 4]: struct.unpack_from('>I', ttf, i + 8)[0] for i in range(12, 12 + 16 * struct.unpack_from('>H', ttf, 4)[0], 16)}
    size = 16; px = size / struct.unpack_from('>H', ttf, at[b'head'] + 18)[0]
    # no descent, as Unity has it for an installed font: text then stands on the same pixel
    up, down, gap = (v * px for v in struct.unpack_from('>3h', ttf, at[b'hhea'] + 4))
    return (text(name) + floats(up - down + gap) + ref(material) + floats(size) + ref(texture) + ints(0) + floats(1) + ints(0, 1, -2, 0, 0) + floats(0.1)
        + blob(ttf) + floats(up, 0) + ints(0, 1) + text(name) + ints(0, 0) + b'\0\1')

# Noto Sans Mono in the size of Consolas, with only the characters a menu needs.
def fit(file, weight):
    f = instantiateVariableFont(TTFont(file), {'wght': weight, 'wdth': 100})
    s = Subsetter(Options(layout_features=[], hinting=False, notdef_outline=True, name_IDs=['*']))
    s.populate(unicodes=[*range(0x20, 0x250), *range(0x400, 0x530), *range(0x2010, 0x2040), 0x221A, 0x2581, 0x25A0, 0x25B2, 0x25BA, 0x25BC]); s.subset(f)
    glyf, width, names = f['glyf'], f['hmtx'], f.getBestCmap()
    for n in glyf.keys():
        g = glyf[n]
        if g.isComposite():
            for c in g.components: c.x, c.y = round(c.x * X), round(c.y * Y)
        elif g.numberOfContours: g.coordinates.scale((X, Y)); g.coordinates.toInt()
    # the square and the arrows as large as in Consolas
    for c, points in {0x25A0: [(0, 0), (0, 550), (550, 550), (550, 0)], 0x25B2: [(0, 0), (275, 550), (550, 0)], 0x25BC: [(0, 550), (550, 550), (275, 0)], 0x25BA: [(24, 100), (24, 452), (526, 276)]}.items():
        pen = TTGlyphPen(None); pen.moveTo(points[0])
        for p in points[1:]: pen.lineTo(p)
        pen.closePath(); glyf[names[c]] = pen.glyph()
    for n in glyf.keys(): glyf[n].recalcBounds(glyf); width[n] = (550, getattr(glyf[n], 'xMin', 0))
    f['hhea'].ascent, f['hhea'].descent, f['hhea'].lineGap = 743, -257, 171     # Consolas' line, so the text stands on the same pixel
    out = io.BytesIO(); f.save(out); return out.getvalue()

def bundle(fonts):
    objects = []                            # (id, class, data); 1 is the list of what is in the bundle
    for i, (name, ttf) in enumerate(fonts):
        f = 2 + 3 * i; objects += [(f, FONT, font(name, ttf, f + 1, f + 2)), (f + 1, MATERIAL, material(f + 2)), (f + 2, TEXTURE, texture())]
    ids = [o[0] for o in objects]
    listed = b''.join(text(name) + ints(3 * i, 3) + ref(2 + 3 * i) for i, (name, _) in enumerate(fonts))
    objects.insert(0, (1, BUNDLE, text('') + ints(len(ids)) + b''.join(map(ref, ids)) + ints(len(fonts)) + listed + ints(0, 0) + ref(0) + ints(1) + text('menu.font') + ints(0, 0, 0, 0, 0)))

    kinds = sorted(LAYOUT); table = data = b''
    for pid, kind, b in objects:
        data = pad(data, 16); table += struct.pack('<qqIi', pid, len(data), len(b), kinds.index(kind)); data += b
    meta = UNITY + ints(WINDOWS) + b'\0' + ints(len(kinds)) + b''.join(struct.pack('<iBh', k, 0, -1) + bytes.fromhex(LAYOUT[k]) for k in kinds) + ints(len(objects))
    meta = pad(b'\0' * 48 + meta, 4)[48:] + table + ints(0, 1) + b'\0' + bytes(8) + bytes.fromhex('0e00000000000000') + ints(0) + b'library/unity default resources\0' + ints(0) + b'\0'
    start = len(pad(b'\0' * (48 + len(meta)), 16)); total = start + len(data)
    file = pad(struct.pack('>IIIIIIqqq', 0, 0, 22, 0, 0, len(meta), total, start, 0) + meta, 16) + data

    info = bytes(16) + struct.pack('>IIIH', 1, len(file), len(file), 0) + struct.pack('>IqqI', 1, 0, len(file), 4) + b'CAB-menu.font\0'
    head = b'UnityFS\0' + struct.pack('>I', 7) + b'5.x.x\0' + UNITY
    body = lambda size: pad(head + struct.pack('>qIII', size, len(info), len(info), 0x40), 16) + info
    return body(len(body(0)) + len(file)) + file

if __name__ == '__main__':
    fonts = [('regular', fit(sys.argv[1], 450)), ('bold', fit(sys.argv[1], 650))]    # strokes as thick as in Consolas
    open(__file__.replace('make.py', 'menu.font'), 'wb').write(bundle(fonts))
