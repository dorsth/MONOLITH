# Puts the icons of the killfeed in one picture, killfeed.png, and where each is in it in killfeed.txt: name, left, bottom, width, height.
# Run after a change in the icons folder: python mods/KillfeedIcons/make.py. The build puts both files in the dll.
import glob, os
from PIL import Image
here = os.path.dirname(os.path.abspath(__file__))
WIDTH, GAP = 512, 2
icons = []
for f in glob.glob(os.path.join(here, 'icons', '*.png')):
    im = Image.open(f).convert('RGBA')
    if im.height > 64: im = im.resize((im.width * 64 // im.height, 64), Image.LANCZOS)
    icons.append((''.join(c for c in os.path.basename(f)[:-4].lower() if c.isalnum()), im))
icons.sort(key=lambda i: (-i[1].height, i[0]))
x = y = GAP; row = 0; spots = []
for name, im in icons:
    if x + im.width + GAP > WIDTH: x = GAP; y += row + GAP; row = 0
    spots.append((name, im, x, y)); x += im.width + GAP; row = max(row, im.height)
height = y + row + GAP
sheet = Image.new('RGBA', (WIDTH, height), (255, 255, 255, 0))
for name, im, x, y in spots: sheet.paste(im, (x, y))
sheet.save(os.path.join(here, 'killfeed.png'), optimize=True)
open(os.path.join(here, 'killfeed.txt'), 'w', newline='\n').write(''.join('%s %d %d %d %d\n' % (n, x, height - y - im.height, im.width, im.height) for n, im, x, y in spots))
print('%d icons, %d x %d' % (len(icons), WIDTH, height))
