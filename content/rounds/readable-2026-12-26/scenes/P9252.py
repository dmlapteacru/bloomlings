from valentine_kit import *
from lib import *
PAL=dict(V='#8A4FB8',M='#7A0F45',S='#7FDCFF',Y='#FFCF1F',P='#FF9ACB',G='#4FAE35',R='#EE1750')
def draw():
    g=A(40,38,'V')
    # the glow of the candles, the cloth
    g.fill(E(-6,-2,20,20)|E(27,-7,20,20),'P')
    g.fill(g.rect(0,21,40,17),'W');g.fill(g.rect(0,20,40,1),'K')
    candle(g,2,3,9);candle(g,32,1,18)
    # the box: lid, inside, cushion, front
    l=g.rect(13,8,16,19,1);line(g,l);g.fill(l,'R');g.fill(g.rect(15,10,12,17),'M')
    c=g.rect(12,24,18,4,1);line(g,c);g.fill(c,'P')
    f=g.rect(12,27,18,8)-g.rect(12,34,1,1)-g.rect(29,34,1,1);line(g,f);g.fill(f,'R');g.fill(g.rect(13,33,16,2),'M')
    y=g.rect(19,27,4,3);line(g,y);g.fill(y,'Y')
    # the ring with its stone
    r=E(15,15,12,12)-E(17,17,8,8);r={p for p in r if p[1]<24};g.fill(r,'Y')
    d=[ '.WSSSS.','WWSSSSS','WSSSSSS','.SSSSS.','..SSS..','...S...'];pix(g,18,10,d,'K')
    # a blossom and a petal on the cloth
    blossom(g,1,28,'P','Y','K',big=True)
    g.fill(hm(33,32,5),'R')
    return g
