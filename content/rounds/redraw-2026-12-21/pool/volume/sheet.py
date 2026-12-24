"""python3 sheet.py <out.png> P0906 P0908 …: a row a picture: the old one | the new one (pics/<code>.json) | the new one at phone size | the smooth model if any."""
import sys,json,os
from lib import *
from draw import cube
S=os.path.dirname(os.path.abspath(__file__));B=440;F2=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf',18)
def one(im,r,X,Y,b,px=None):
    px=px or max(2,(b-6)//max(len(r),len(r[0])));t=cube(r,PAL,px);im.paste(t,(X+(b-t.width)//2,Y+(b-t.height)//2))
def sheet3(out,codes):
    im=Image.new('RGB',(2*B+240+B//2+40,len(codes)*(B+30)),'white');d=ImageDraw.Draw(im)
    for i,c in enumerate(codes):
        o=next(o for o in ALL if o['id']==c);Y=i*(B+30);f=f'{S}/pics/{c}.json';h=f'{S}/pics/{c}-hi.png'
        for X,b in((0,B),(B+10,B),(2*B+20,230)): d.rectangle((X,Y,X+b,Y+b),fill=(221,212,196))
        one(im,o['rows'],0,Y,B)
        if os.path.exists(f): r=json.load(open(f))['rows'];one(im,r,B+10,Y,B);t=cube(r,PAL,8);k=215/max(t.size);t=t.resize((int(t.width*k),int(t.height*k)),Image.LANCZOS);im.paste(t,(2*B+20+(230-t.width)//2,Y+(230-t.height)//2))
        if os.path.exists(h): im.paste(Image.open(h).resize((B//2,B//2)),(2*B+260,Y))
        d.text((6,Y+B+4),f"{c} {o['title']}: old | new | phone size | model",fill='black',font=F2)
    im.save(out)
if __name__=='__main__': sheet3(sys.argv[1],sys.argv[2:])
