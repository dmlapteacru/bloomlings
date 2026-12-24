"""owner.py <out.jpg> <head> codes…: the owner's sheet, before | after, with final() (nine colours)"""
import sys
from nine import *
out,head,*codes=sys.argv[1:];b=236;cols=4;FH=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf',34);FB=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf',18);FN=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf',17)
pw=2*b+6;im=Image.new('RGB',(cols*(pw+22)+22,86+-(-len(codes)//cols)*(b+58)),(250,247,240));d=ImageDraw.Draw(im);d.rectangle((0,0,im.width,66),fill=(40,96,140));d.text((22,13),head,fill='white',font=FH)
for i,c in enumerate(codes):
    o=next(o for o in ALL if o['id']==c);X=22+i%cols*(pw+22);Y=86+i//cols*(b+58)
    for j,r in enumerate((o['rows'],final(c))): d.rectangle((X+j*(b+6),Y,X+j*(b+6)+b,Y+b),fill=(221,212,196));one(im,r,X+j*(b+6),Y,b)
    t=o['title']
    while d.textlength(t,font=FN)>pw-70: t=t[:-2]+'…'
    d.text((X,Y+b+5),c,fill='black',font=FB);d.text((X+66,Y+b+6),t,fill=(70,60,50),font=FN)
im.save(out,quality=90);print(len(codes),im.size)
