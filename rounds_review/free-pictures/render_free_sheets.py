import json, glob, os, sys
from PIL import Image, ImageDraw, ImageFont
src, out = sys.argv[1], sys.argv[2]; os.makedirs(out, exist_ok=True)
B='/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf'; Rg='/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf'
pics=[json.load(open(f)) for f in sorted(glob.glob(src+'/pool/*.json'))]
free=[p for p in pics if p['state']=='free']
def page(items, title, path, cols, box, labels=True):
    fb=ImageFont.truetype(B, max(11,box//13)); fr=ImageFont.truetype(Rg, max(10,box//15))
    TW=box+14; TH=box+(int(box*0.32) if labels else int(box*0.16))
    rows=(len(items)+cols-1)//cols
    W=cols*TW+20; im=Image.new('RGB',(W,rows*TH+70),(0xF7,0xF5,0xEE)); d=ImageDraw.Draw(im)
    d.text((14,18),title,fill=(0x33,0x38,0x3F),font=ImageFont.truetype(B,26))
    for i,p in enumerate(items):
        x=10+(i%cols)*TW; y=64+(i//cols)*TH
        pic=Image.open(f"{src}/pool/{p['code']}.png").convert('RGBA'); pic.thumbnail((box,box),Image.NEAREST if max(pic.size)<box else Image.LANCZOS)
        bg=Image.new('RGBA',pic.size,(255,255,255,255)); bg.alpha_composite(pic)
        im.paste(bg.convert('RGB'),(x+7+(box-pic.width)//2,y+(box-pic.height)//2))
        d.text((x+7,y+box+3),p['code'],fill=(0x2E,0x7D,0x32),font=fb)
        if labels:
            t=p['title']; 
            while d.textlength(t,font=fr)>box and len(t)>3: t=t[:-2]+'…' if not t.endswith('…') else t[:-2]+'…'
            d.text((x+7,y+box+3+fb.size+2),t,fill=(0x33,0x38,0x3F),font=fr)
            d.text((x+7,y+box+3+fb.size+fr.size+5),f"{p['N']} кл · {p['colours'] if isinstance(p['colours'],int) else len(p['colours'])} цв",fill=(0x77,0x77,0x77),font=fr)
    im.save(path, quality=88); print(path, im.size)
N=len(free); per=120
for k in range(0,N,per):
    ch=free[k:k+per]
    page(ch,f"Свободные картинки (ещё не в раундах): {ch[0]['code']}–{ch[-1]['code']}  ·  {k+1}–{k+len(ch)} из {N}",f"{out}/free-{k//per+1}-{ch[0]['code']}-{ch[-1]['code']}.jpg",12,190)
page(free,f"Все свободные картинки пула — {N} шт. (в раундах: {len(pics)-N} из пула + 3 закреплённые за L1–L3)",f"{out}/free-all.jpg",28,110,labels=False)
