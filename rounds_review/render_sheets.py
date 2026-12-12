#!/usr/bin/env python3
"""Renders rounds_review/: a contact sheet of all playtest levels, the library pictures no level uses, and levels.tsv."""
import json, glob, os, re, collections
from PIL import Image, ImageDraw, ImageFont
R=os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..')); OUT=os.path.join(R,'rounds_review'); os.makedirs(OUT,exist_ok=True)
HEX={'leaf':'#ADCF42','moss':'#356557','flower':'#EF8DA5','violet_bud':'#512E97','water':'#3D82E0','dew':'#74F9F9','wood':'#551E0A','acorn':'#B55A11'}
GROUP={'green':'leaf','pink_purple':'flower','blue_cyan':'water','brown_orange':'acorn'}
GROUP2={'green':'moss','pink_purple':'violet_bud','blue_cyan':'dew','brown_orange':'wood'}
GROUND=(0xDC,0xD4,0xBD); STONE=(0x8C,0x8C,0x94)
def rgb(h): return tuple(int(h[i:i+2],16) for i in (1,3,5))
def light(c): return tuple(v+(255-v)*55//100 for v in c)
pics={}
for f in glob.glob(R+'/content/pictures/lib/*.json'):
    d=json.load(open(f)); pics[d['id']]=d
try: font=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf',15); small=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf',12)
except: font=small=ImageFont.load_default()
C=12; BOX=14*C
def render(pic, mapping, mirror=False, stones=()):
    w,h=pic['width'],pic['height']; g=pic['grid']; roles=pic['roles']
    im=Image.new('RGB',(w*C,h*C),GROUND); dr=ImageDraw.Draw(im)
    for y in range(h):
        for x in range(w):
            v=g[y][w-1-x if mirror else x]
            if v>=0:
                var=mapping.get(roles[v]['roleId']) if mapping is not None else None
                col=light(rgb(HEX[var])) if var else GROUND
            else: col=STONE if v==-2 else GROUND
            dr.rectangle([x*C,(h-1-y)*C,x*C+C-1,(h-1-y)*C+C-1],fill=col)
    for (x,y) in stones:
        dr.rounded_rectangle([x*C+1,(h-1-y)*C+1,x*C+C-2,(h-1-y)*C+C-2],radius=3,fill=STONE)
    return im
def default_mapping(pic):
    # two roles of the same color group get the two variants of that group, alternating
    used=collections.Counter(); m={}
    for r in pic['roles']:
        g=r['colorGroup']; m[r['roleId']]=(GROUP if used[g]%2==0 else GROUP2)[g]; used[g]+=1
    return m
def sheet(tiles, title, path, cols=10):
    TW,TH=BOX+16,BOX+44
    rows=(len(tiles)+cols-1)//cols
    S=Image.new('RGB',(cols*TW+16,rows*TH+56),(0xF7,0xF5,0xEE)); d=ImageDraw.Draw(S)
    d.text((12,14),title,fill=(0x33,0x38,0x3F),font=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf',22))
    for i,(im,l1,l2,flag) in enumerate(tiles):
        cx=8+(i%cols)*TW; cy=50+(i//cols)*TH
        S.paste(im,(cx+8+(BOX-im.width)//2, cy+(BOX-im.height)//2))
        d.text((cx+8,cy+BOX+4),l1,fill=(0xB3,0x33,0x33) if flag else (0x33,0x38,0x3F),font=font)
        d.text((cx+8,cy+BOX+22),l2,fill=(0x66,0x66,0x66),font=small)
    S.save(path); print(path,S.size)
levels=[]
for f in glob.glob(R+'/playtest/content/levels/*.json'):
    d=json.load(open(f)); levels.append(d)
levels.sort(key=lambda d:d['levelNumber'])
uses=collections.Counter(l['picture']['id'] for l in levels)
tiles=[]; rows=[]
for l in levels:
    pid=l['picture']['id']; pic=pics[pid]; mir=l['picture'].get('mirror')=='horizontal'
    stones=[(c['x'],c['y']) for c in l.get('overlays',{}).get('cells',[]) if c.get('stone')]
    mech=sorted({k for c in l.get('overlays',{}).get('cells',[]) for k in c if k not in('x','y')})
    tiles.append((render(pic,l['mapping'],mir,stones),f"L{l['levelNumber']}  {l['difficulty']['class']}", pid+(' ⇋' if mir else '')+(f' ×{uses[pid]}' if uses[pid]>1 else ''), uses[pid]>1))
    rows.append((l['levelNumber'],pid,pic['subject'],pic['width'],pic['height'],l['difficulty']['class'],mir,uses[pid],pic['review']['status']))
sheet(tiles,f"Bloomlings — все уровни в игре (playtest L1–L{levels[-1]['levelNumber']}, {len(levels)} шт.)",OUT+'/levels_all.png')
unused=sorted(p for p in pics if p not in uses)
t2=[(render(pics[p],default_mapping(pics[p])),p,f"{pics[p]['width']}×{pics[p]['height']} {pics[p]['review']['status']}",False) for p in unused]
sheet(t2,f"Картинки библиотеки, не попавшие ни в один уровень ({len(unused)} из {len(pics)})  · цвета условные",OUT+'/pictures_unused.png')
with open(OUT+'/levels.tsv','w') as f:
    f.write('level\tpicture\tsubject\tsize\tclass\tmirror\tuses\tstatus\n')
    for r in rows: f.write(f"{r[0]}\t{r[1]}\t{r[2]}\t{r[3]}x{r[4]}\t{r[5]}\t{r[6]}\t{r[7]}\t{r[8]}\n")
print('unused:',unused); print('repeated:',{k:v for k,v in uses.items() if v>1})
