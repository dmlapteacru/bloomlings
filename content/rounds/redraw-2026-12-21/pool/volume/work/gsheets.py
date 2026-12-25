import sys,json
sys.path.insert(0,'/tmp/claude-0/s/053257380659/scratchpad/mem')
from poolsheets import *
G=json.load(open(O+'groups.json'));by={a['code']:a for a in fr}
SEND='/tmp/claude-0/s/053257380659/scratchpad/send/'
F1=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf',17);FH=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf',40)
def fit(d,t,f,w):
    if d.textlength(t,font=f)<=w: return t
    while d.textlength(t+'…',font=f)>w: t=t[:-1]
    return t.rstrip()+'…'
def big(codes,cols,box,head,color,out):
    rn=-(-len(codes)//cols);W=cols*(box+14)+14;im=Image.new('RGB',(W,90+rn*(box+56)),(250,247,240));d=ImageDraw.Draw(im)
    d.rectangle((0,0,W,72),fill=color);d.text((20,14),head,fill='white',font=FH)
    for i,c in enumerate(codes):
        a=by[c];px=max(2,box//max(a['w'],a['h']));t=cube(a['rows'],PAL,px);X=14+(i%cols)*(box+14);Y=90+(i//cols)*(box+56)
        d.rectangle((X,Y,X+box,Y+box),fill=(221,212,196));im.paste(t,(X+(box-t.width)//2,Y+(box-t.height)//2))
        d.text((X+2,Y+box+4),c,fill='black',font=F);d.text((X+2,Y+box+26),fit(d,a['title'],F1,box),fill=(70,60,50),font=F1)
    im.save(out,quality=88)
if __name__=='__main__':
    for k,h,c,n in(('own-keep','Чистые: можно брать как есть',(56,140,70),'1-chistye'),('own-touch','Нужна мелкая чистка',(214,140,20),'2-melkaya-chistka'),('own-redraw','Надо рисовать заново',(196,52,60),'3-pererisovat'),):
        big(G[k],10,190,f'{h} — {len(G[k])}',c,SEND+f'pool-{n}.jpg')
    e=sorted(G['ext-keep']+G['ext-touch']+G['ext-redraw']);big(e,12,160,f'Чужие персонажи и мемы: без твоего слова о правах в уровни не идут — {len(e)}',(90,90,110),SEND+'pool-4-chuzhie.jpg')
