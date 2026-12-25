"""review.py <out.png> <cols> <box> codes…: the new pictures alone with their titles"""
import sys,json,os
from sheet import *
out,cols,b,*codes=sys.argv[1:];cols=int(cols);b=int(b);codes=[c for c in codes if os.path.exists(f'{S}/pics/{c}.json')]
im=Image.new('RGB',(cols*(b+10),-(-len(codes)//cols)*(b+30)),'white');d=ImageDraw.Draw(im)
for i,c in enumerate(codes):
    X=i%cols*(b+10);Y=i//cols*(b+30);d.rectangle((X,Y,X+b,Y+b),fill=(221,212,196));r=json.load(open(f'{S}/pics/{c}.json'))['rows'];one(im,r,X,Y,b);d.text((X+3,Y+b+4),(c+' '+next(o for o in ALL if o['id']==c)['title'])[:28],fill='black',font=F)
im.save(out);print(len(codes))
