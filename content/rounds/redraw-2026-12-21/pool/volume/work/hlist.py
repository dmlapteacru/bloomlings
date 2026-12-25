"""hlist.py <out.jpg> <head>: the owner's sheet of the 24 heroes, numbered 1-24"""
import sys,json
from sheet import *
T=[(a,b) for v in json.load(open(S+'/heroes24.json')).values() for a,b,_ in v];out,head=sys.argv[1:];b=330;cols=6
FH=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf',36);FB=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf',20)
im=Image.new('RGB',(cols*(b+16)+20,88+-(-len(T)//cols)*(b+50)),(250,247,240));d=ImageDraw.Draw(im);d.rectangle((0,0,im.width,68),fill=(40,96,140));d.text((20,13),head,fill='white',font=FH)
for i,(c,t) in enumerate(T):
    X=18+i%cols*(b+16);Y=86+i//cols*(b+50);d.rectangle((X,Y,X+b,Y+b),fill=(221,212,196));one(im,json.load(open(f'{S}/pics/{c}.json'))['rows'],X,Y,b);z=20
    while d.textlength(f'{i+1}. {t}',font=ImageFont.truetype(FB.path,z))>b: z-=1
    d.text((X,Y+b+7),f'{i+1}. {t}',fill='black',font=ImageFont.truetype(FB.path,z))
im.save(out,quality=91);print(im.size)
