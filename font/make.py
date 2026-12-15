# Makes menu.font, the menu's font, which the build puts inside MONOLITH.dll: regular and bold in a Unity asset bundle. That
# is the only way this game's Unity loads a font that is not installed (new Font(path) gives an empty one).
#
# The font is Iosevka by Renzhi Li, built to look like Consolas: its width, heights and strokes, and of every letter the form
# that is closest. No one build is closest for every letter, so there are PLANS builds, and letters.json says which of them
# each character comes from and how far it moves. All other characters come from the first build.
#
# Needs Node.js and fontTools. Unpack Iosevka 34.9.2 (https://github.com/be5invis/Iosevka/releases), run npm ci in it, then:
# python font/make.py <the Iosevka folder>
import io, json, os, re, struct, subprocess, sys
from fontTools.pens.recordingPen import DecomposingRecordingPen
from fontTools.pens.transformPen import TransformPen
from fontTools.pens.ttGlyphPen import TTGlyphPen
from fontTools.ttLib import TTFont

HERE = os.path.dirname(os.path.abspath(__file__))
LETTERS = json.load(open(HERE + '/letters.json', encoding='utf-8'))
# how far the ends of c, s, r bend in (of Iosevka's own), how round the arches are, the space beside a letter
PLANS = [(0.6, 1, 0.9), (1.1, 1.3, 0.5), (0.4, 1, 1), (0.8, 1.3, 0.65), (0.4, 1.3, 1.15), (0.8, 1.3, 0.15), (0.4, 1.3, 0.8), (0.6, 1.1, 1), (0.2, 1.3, 0.3), (0.6, 1.1, 0.65), (0.4, 1, 1.3), (0.2, 1, 0.8)]
WEIGHTS = {'regular': (450, 124, 148), 'bold': (750, 148, 176)}     # strokes, dot of an i, period
CHARACTERS = [[0x20, 0x7E], [0xA0, 0x24F], [0x370, 0x3FF], [0x400, 0x52F], [0x2010, 0x203A], [0x20AC, 0x20AC], [0x2116, 0x2122], [0x221A, 0x221A]]
# the color square, the arrows and the text cursor
SHAPES = {'■': [(0, 0), (0, 550), (550, 550), (550, 0)], '▲': [(0, 0), (275, 550), (550, 0)], '▼': [(0, 550), (550, 550), (275, 0)], '►': [(24, 100), (24, 452), (526, 276)], '▁': [(0, -222), (0, -56), (550, -56), (550, -222)]}

def name(weight, plan): return 'M%d%s' % (plan, weight)

def build(iosevka):
    params = {f: open(iosevka + '/params/' + f, encoding='utf-8').read() for f in ('shape-weight.toml', 'parameters.toml')}
    try:
        for hook in sorted({p[0] for p in PLANS}):      # not a setting of a build, so it is changed in Iosevka itself
            for f, t in params.items(): open(iosevka + '/params/' + f, 'w', encoding='utf-8', newline='\n').write(re.sub(r'(?m)^(\w*hook\s*=\s*)(\d+)', lambda m: m[1] + str(round(int(m[2]) * hook)), t))
            toml, names = '', []
            for i, (h, arch, side) in enumerate(PLANS):
                if h != hook: continue
                for w, (stroke, dot, period) in WEIGHTS.items():
                    n = name(w, i); names.append('ttf-unhinted::' + n)
                    toml += f'''[buildPlans.{n}]
family = "{n}"
spacing = "fixed"
serifs = "sans"
noCvSs = true
exportGlyphNames = false
[buildPlans.{n}.variants]
inherits = "ss03"
[buildPlans.{n}.variants.design]
{chr(10).join(f'{k} = "{v}"' for k, v in LETTERS['variants'].items())}
[buildPlans.{n}.weights.Regular]
shape = {stroke}
menu = 400
css = 400
[buildPlans.{n}.widths.Normal]
shape = 550
menu = 5
css = "normal"
[buildPlans.{n}.slopes.Upright]
angle = 0
shape = "upright"
menu = "upright"
css = "normal"
[buildPlans.{n}.subset.include]
ranges = {CHARACTERS}
[buildPlans.{n}.metricOverride]
cap = 638
ascender = 690
xHeight = 490
dotSize = {dot}
periodSize = {period}
symbolMid = {292 if arch == 1.1 else 266}
parenSize = {795 if arch == 1.1 else 930}
sb = "default_sb * {side}"
archDepth = "default_archDepth * {arch}"
smallArchDepth = "default_smallArchDepth * {arch}"
'''
            open(iosevka + '/private-build-plans.toml', 'w').write(toml)
            subprocess.run('npm run build -- ' + ' '.join(names), cwd=iosevka, shell=True, check=True)
    finally:
        for f, t in params.items(): open(iosevka + '/params/' + f, 'w', encoding='utf-8', newline='\n').write(t)

def assemble(iosevka, weight):
    fonts = [TTFont('%s/dist/%s/TTF-Unhinted/%s-Regular.ttf' % (iosevka, name(weight, i), name(weight, i))) for i in range(len(PLANS))]
    f = fonts[0]; drawn = {}
    for c, (plan, x, y) in LETTERS[weight].items():
        glyphs = fonts[plan].getGlyphSet(); lines = DecomposingRecordingPen(glyphs); glyphs[fonts[plan].getBestCmap()[ord(c)]].draw(lines)
        pen = TTGlyphPen(None); lines.replay(TransformPen(pen, (1, 0, 0, 1, x, y))); drawn[c] = pen.glyph()
    for c, points in SHAPES.items():
        pen = TTGlyphPen(None); pen.moveTo(points[0])
        for p in points[1:]: pen.lineTo(p)
        pen.closePath(); drawn[c] = pen.glyph()
    for c, glyph in drawn.items():
        n = 'own%04X' % ord(c); f['glyf'][n] = glyph; glyph.recalcBounds(f['glyf']); f['hmtx'][n] = (550, glyph.xMin)
        for t in f['cmap'].tables:
            if t.isUnicode(): t.cmap[ord(c)] = n
    for t in ('GSUB', 'GPOS', 'GDEF', 'gasp', 'fpgm', 'prep', 'cvt ', 'STAT'):
        if t in f: del f[t]
    for r in f['name'].names:
        if r.nameID in (1, 3, 4, 6, 16, 21): r.string = 'Monolith Mono' + (' Bold' if weight == 'bold' else '')
    f['hhea'].ascent, f['hhea'].descent, f['hhea'].lineGap = 743, -257, 171     # Consolas' line: the menu's row was made for it
    out = io.BytesIO(); f.save(out); return out.getvalue()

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
    build(sys.argv[1])
    open(HERE + '/menu.font', 'wb').write(bundle([(w, assemble(sys.argv[1], w)) for w in WEIGHTS]))
