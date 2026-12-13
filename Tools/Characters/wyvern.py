# python wyvern.py /path/to/flare-game
from pathlib import Path
from PIL import Image
import re,sys
root=Path(sys.argv[1])/'mods/fantasycore'
out=Path(__file__).resolve().parents[2]/'Assets/Resources/BossRoom'
text=(root/'animations/enemies/wyvern_water.txt').read_text()
images={key:root/path for path,key in re.findall(r'^image=([^,]+),(\w+)',text,re.M)}
atlas=Image.new('RGBA',(384*8,336*5))
for row,name in enumerate(['stance','run','cast','hit','die']):
 section=text.split('['+name+']')[1].split('[')[0]
 with Image.open(images[name]) as im:
  frames=re.findall(r'^frame=(\d+),7,(.*)',section,re.M)
  assert len(frames)==8
  for j,values in frames:
   x,y,w,h,px,py=map(int,values.split(',')[:6])
   atlas.paste(im.crop((x,y,x+w,y+h)).convert('RGBA'),(384*int(j)+168-px,336*row+276-py))
atlas.save(out/'WyvernWater.bytes','PNG')
