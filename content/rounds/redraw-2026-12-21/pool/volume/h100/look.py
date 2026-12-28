"""python3 h100/look.py <out.png> [cols=3] [box=490] codes…: the pictures with rulers (rows and columns of the trimmed picture) and a small one at phone size."""
import sys,json,os
from PIL import Image,ImageDraw,ImageFont
V=os.path.dirname(os.path.dirname(os.path.abspath(__file__)));PAL=json.load(open(V+'/pal.json'));T={k:v for f in('hundred.json','hundred2.json','hundred3.json') for k,v in json.load(open(V+'/'+f))['list'].items()}
F=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf',15);f=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf',9)
hx=lambda h:tuple(int(h[i:i+2],16) for i in(1,3,5));BG=(221,212,196)
def cube(r,px):
    im=Image.new('RGB',(len(r[0])*px,len(r)*px),BG);d=ImageDraw.Draw(im)
    for y,q in enumerate(r):
        for x,c in enumerate(q):
            if c!='.':
                k=hx(PAL[c]);e=tuple(int(v*.84) for v in k);d.rectangle((x*px,y*px,x*px+px-1,y*px+px-1),fill=k)
                if px>5: d.line((x*px,y*px+px-1,x*px+px-1,y*px+px-1),fill=e);d.line((x*px+px-1,y*px,x*px+px-1,y*px+px-1),fill=e)
    return im
a=sys.argv[1:];out=a.pop(0);cols=3;B=490
if a and a[0].isdigit() and len(a[0])<3: cols=int(a.pop(0))
if a and a[0].isdigit() and len(a[0])==3: B=int(a.pop(0))
im=Image.new('RGB',(cols*(B+8),-(-len(a)//cols)*(B+26)),'white');d=ImageDraw.Draw(im)
for i,k in enumerate(a):
    X=i%cols*(B+8);Y=i//cols*(B+26);d.rectangle((X,Y,X+B,Y+B),fill=BG)
    if not os.path.exists(f'{V}/pics/{k}.json'): continue
    r=[q[1:-1] for q in json.load(open(f'{V}/pics/{k}.json'))['rows'][1:-1]];px=(B-18)//max(len(r),len(r[0]));t=cube(r,px);im.paste(t,(X+16,Y+14))
    for x in range(0,len(r[0]),5): d.text((X+16+x*px+1,Y+2),str(x),fill=(90,60,40),font=f)
    for y in range(0,len(r),5): d.text((X+1,Y+14+y*px),str(y),fill=(90,60,40),font=f)
    n=sum(c!='.' for q in r for c in q);d.text((X+3,Y+B+4),f'{k} {T[k][0]} {n}/{len(set("".join(r))-{"."})}',fill='black',font=F)
    t=cube(r,8);z=84/max(t.size);t=t.resize((int(t.width*z),int(t.height*z)),Image.LANCZOS);im.paste(t,(X+B-t.width-1,Y+B-t.height-1))
im.save(out);print(im.size)
