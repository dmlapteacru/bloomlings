import json,os,numpy as np
from PIL import Image,ImageDraw,ImageFont
S=os.path.dirname(os.path.abspath(__file__)); R=os.path.abspath(S+'/../../..')+'/'
SP={'.':(221,212,196),'#':(160,160,160),'~':(90,150,200),'b':(90,150,200)}
PAL=json.load(open(S+'/pal.json')); ALL=json.load(open(S+'/all.json'))
EP={s:json.load(open(R+f'content/events/{s}/game/palette.json')) for s in('valentine','easter','summer-fest')}
def palof(o): return EP[o['set']].get(o['id'],PAL) if o['set']!='main' else PAL
def hx(h): h=h.lstrip('#'); return tuple(int(h[i:i+2],16) for i in(0,2,4))
def render(rows,pal,px,bg=(221,212,196)):
    h,w=len(rows),len(rows[0]); a=np.zeros((h,w,3),np.uint8)
    for y,r in enumerate(rows):
        for x,c in enumerate(r): a[y,x]=SP.get(c) or hx(pal[c])
    return Image.fromarray(a).resize((w*px,h*px),0)
F=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf',13) if os.path.exists('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf') else ImageFont.load_default()
def sheet(items,cols,box,out):
    n=len(items); rn=-(-n//cols); im=Image.new('RGB',(cols*(box+8),rn*(box+24)),'white'); d=ImageDraw.Draw(im)
    for i,(rows,pal,cap) in enumerate(items):
        px=max(1,box//max(len(rows),len(rows[0]))); t=render(rows,pal,px); x,y=(i%cols)*(box+8),(i//cols)*(box+24)
        im.paste(t,(x+(box-t.width)//2,y+(box-t.height)//2)); d.text((x+2,y+box+2),cap[:34],fill='black',font=F)
    im.save(out)
