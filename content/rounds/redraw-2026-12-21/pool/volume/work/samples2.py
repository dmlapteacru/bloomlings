import sys,json,os
sys.path.insert(0,'/tmp/claude-0/s/053257380659/scratchpad/mem')
from poolsheets import *
from gsheets import SEND,FH,fit
Q='/tmp/claude-0/s/053257380659/scratchpad/mem/poolredraw/'
by={a['code']:a for a in fr}
C=['P0934','P0863','P1145','P0869','P1158','P1169','P0872','P1171','P0906']
box=300;pw=3*box+20;F3=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf',24);F4=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf',20)
def cell(im,rows,X,Y,b):
    d=ImageDraw.Draw(im);d.rectangle((X,Y,X+b,Y+b),fill=(221,212,196));px=max(2,(b-4)//max(len(rows),len(rows[0])));t=cube(rows,PAL,px);im.paste(t,(X+(b-t.width)//2,Y+(b-t.height)//2))
def page(cs,out,head):
    cols=2;im=Image.new('RGB',(cols*(pw+36)+20,96+-(-len(cs)//cols)*(box+66)),(250,247,240));d=ImageDraw.Draw(im);d.rectangle((0,0,im.width,76),fill=(40,96,140));d.text((22,16),head,fill='white',font=FH)
    for i,c in enumerate(cs):
        n=int(c[1:]);X=20+(i%cols)*(pw+36);Y=96+(i//cols)*(box+66)
        for j,r in enumerate((by[c]['rows'],json.load(open(f'{Q}out/main-{n}.json'))['rows'],json.load(open(f'{Q}vol/main-{n}.json'))['rows'])): cell(im,r,X+j*(box+10),Y,box)
        d.text((X+2,Y+box+8),fit(d,f"{c}  {by[c]['title']}",F3,pw),fill='black',font=F3)
    im.save(out)
def only(out,head):
    b=430;im=Image.new('RGB',(3*(b+16)+16,92+3*(b+50)),(250,247,240));d=ImageDraw.Draw(im);d.rectangle((0,0,im.width,76),fill=(40,96,140));d.text((22,16),head,fill='white',font=FH)
    for i,c in enumerate(C):
        X=16+(i%3)*(b+16);Y=92+(i//3)*(b+50);cell(im,json.load(open(f'{Q}vol/main-{int(c[1:])}.json'))['rows'],X,Y,b);d.text((X+2,Y+b+6),fit(d,by[c]['title'],F3,b),fill='black',font=F3)
    im.save(out)
t=sys.argv[1]
page(C,SEND+f'pool-obem-{t}-sravnenie.png','Было  |  плоская проба  |  объёмная');only(SEND+f'pool-obem-{t}.png','Объёмные картинки')
