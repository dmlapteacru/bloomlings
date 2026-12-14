import json, glob, os, sys
from PIL import Image, ImageDraw, ImageFont
src, out = sys.argv[1], sys.argv[2]; os.makedirs(out, exist_ok=True)
codes='GPBACDVYOLMRKNSETUFHXWZJ'
cols=['#6DBE45','#EB799C','#36B7DA','#A45F28','#F5E6BD','#334B48','#7851A5','#F6CB3E','#EF8A32','#CDEB5E','#2F7D45','#D8394B','#F9C6D6','#2C5AA8','#A8E2F5','#6A3A1E','#22A88C','#84892C','#C8329C','#B39CE3','#8E959D','#F3F7FC','#DFB48F','#1F1F26']
PAL={c:tuple(int(h[i:i+2],16) for i in (1,3,5)) for c,h in zip(codes,cols)}
PAL['#']=(0x5B,0x6B,0x7A); PAL['b']=(0xC9,0x8E,0x4E)
B='/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf'; Rg='/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf'
def draw(p, box):
    rows=p['rows']; h=len(rows); w=max(len(r) for r in rows); c=max(1,box//max(w,h))
    im=Image.new('RGB',(w*c,h*c),(255,255,255)); d=ImageDraw.Draw(im)
    for y,r in enumerate(rows):
        for x,ch in enumerate(r):
            if ch in PAL: d.rectangle([x*c,y*c,x*c+c-1,y*c+c-1],fill=PAL[ch])
    return im
def page(items,title,path,ncol=10,box=200):
    fb=ImageFont.truetype(B,15); fr=ImageFont.truetype(Rg,13)
    TW=box+14; TH=box+60; nrow=(len(items)+ncol-1)//ncol
    im=Image.new('RGB',(ncol*TW+20,nrow*TH+70),(0xF7,0xF5,0xEE)); d=ImageDraw.Draw(im)
    d.text((14,18),title,fill=(0x33,0x38,0x3F),font=ImageFont.truetype(B,24))
    for i,p in enumerate(items):
        x=10+(i%ncol)*TW; y=64+(i//ncol)*TH; pic=draw(p,box)
        im.paste(pic,(x+7+(box-pic.width)//2,y+(box-pic.height)//2))
        d.text((x+7,y+box+3),f"{p['id']} v{p['version']}",fill=(0xB3,0x33,0x33) if p['status']=='rejected' else (0xC0,0x7A,0x00),font=fb)
        t=p['title']
        while d.textlength(t,font=fr)>box and len(t)>3: t=t[:-2]+'…'
        d.text((x+7,y+box+21),t,fill=(0x33,0x38,0x3F),font=fr)
        note=(p.get('batch') or '')+f" · {p['N']} кл · {p['colours'] if isinstance(p['colours'],int) else len(p['colours'])} цв"
        d.text((x+7,y+box+38),note[:34],fill=(0x77,0x77,0x77),font=fr)
    im.save(path,quality=88); print(path,im.size)
ps=[json.load(open(f)) for f in sorted(glob.glob(src+'/P*.json'))]
for st,name,ttl in (('draft','drafts','Черновики — ждут решения (не одобрены, не отклонены)'),('rejected','rejected','Отклонённые картинки')):
    it=[p for p in ps if p['status']==st]
    page(it,f"{ttl}: {len(it)} шт.",f"{out}/{name}.jpg")
    with open(f"{out}/{name}.tsv",'w') as f:
        f.write('code\tversion\ttitle\tbatch\tcells\tcolours\tnote\n')
        for p in it: f.write(f"{p['id']}\t{p['version']}\t{p['title']}\t{p.get('batch')}\t{p['N']}\t{p['colours'] if isinstance(p['colours'],int) else len(p['colours'])}\t{(p.get('note') or '').replace(chr(9),' ').replace(chr(10),' ')}\n")
