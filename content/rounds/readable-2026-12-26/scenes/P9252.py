from valentine_kit import *
from lib import *
PAL=dict(V='#8A4FB8',M='#7A0F45',S='#7FDCFF',Y='#FFCF1F',P='#FF9ACB',G='#4FAE35',R='#EE1750')
def draw():
    g=A(38,38,'V')
    # the candle's glow, the cloth
    g.fill(E(24,-5,20,20),'P')
    g.fill(g.rect(0,28,38,10),'W');g.fill(g.rect(0,27,38,1),'K')
    # the candle in its golden holder
    c=g.rect(32,10,4,12);line(g,c);g.fill(c,'W');g.fill(g.rect(34,14,2,8),'P')
    pix(g,31,1,['...Y..','..YY..','..YYY.','.YYYY.','.YYYY.','YYWWYY','YYWWYY','.YYYY.'],'K')
    h=g.rect(30,21,8,3)|g.rect(32,24,4,5)|g.rect(29,30,10,3,1)|g.rect(31,29,6,1);line(g,h);g.fill(h,'Y')
    # roses in a white vase
    v=E(-1,18,9,14)|g.rect(1,16,5,4);line(g,v);g.fill(v,'W');g.fill(hm(1,22,5),'P')
    leaf2(g,4,12,'G',dn=True);leaf2(g,-3,12,'G',True,True)
    rosy(g,-1,3,'P','R')
    # the box: lid, inside, cushion, front
    l=g.rect(11,8,16,19,1);line(g,l);g.fill(l,'R');g.fill(g.rect(13,10,12,17),'M')
    c=g.rect(10,24,18,4,1);line(g,c);g.fill(c,'P')
    f=g.rect(10,27,18,8)-g.rect(10,34,1,1)-g.rect(27,34,1,1);line(g,f);g.fill(f,'R');g.fill(g.rect(11,33,16,2),'M')
    y=g.rect(17,27,4,3);line(g,y);g.fill(y,'Y')
    # the ring with its stone
    r=E(13,15,12,12)-E(15,17,8,8);r={p for p in r if p[1]<24};g.fill(r,'Y')
    d=[ '.WSSSS.','WWSSSSS','WSSSSSS','.SSSSS.','..SSS..','...S...'];pix(g,16,10,d,'K')
    for x,y in ((1,33),(31,34)): g.fill(hm(x,y,5),'R')
    return g
