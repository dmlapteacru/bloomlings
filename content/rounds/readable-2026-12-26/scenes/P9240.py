from valentine_kit import *
from lib import *
PAL=dict(N='#2F74E0',S='#A6E8FF',B='#8A4A1F',G='#58B82C',Y='#FFD021')
def leaf(g,x,y,fl=False,up=False):
    R=['.....GGGG','...GGGGGG','..GGGGKGG','.GGGGKGG.','GGGGKGGG.','GGGKGGG..','GGGGGG...','.GGG.....']
    pix(g,x,y,R[::-1] if up else R,'K',fl)
BIRD=['.....CCCCC......','...CCCCCCCCC....','..CCCCCCCCCCC...','.CCCCCCCCCCCCC..','.CCCCCCCCCCCCC..','CCCCCCCCCCCCCC..','CCCCCCCCCCCCCCY.','CCCCCCCCCCCCCCYY','CCCCCCCCCDDDCCY.','CCCCCCCCWDDDWC..','CCCCCCCWWWWWWW..','CCCCCCCWWWWWWW..','CCCCCCWWWWWWWW..','CCCCCCWWWWWWWW..','CCCCCCWWWWWWWW..','.CCCCCWWWWWWW...','.CCCCCWWWWWWW...','...CCCCWWWWW....']
def draw():
    g=A(38,38,'S')
    cl(g,-5,12,'M');cl(g,33,9,'M')
    hrt(g,14,0,10,'R')
    # leaves of the boughs above and below
    leaf(g,-2,0,True);leaf(g,31,0);leaf(g,20,31,False);leaf(g,1,32,True,True)
    # the bough
    b=g.poly([(-1,26),(12,27),(26,27),(39,25),(39,29),(26,32),(12,32),(-1,31)]);line(g,b);g.fill(b,'B')
    g.fill(g.rect(12,30,5,1)|g.rect(1,28,3,1),'K')
    blossom(g,28,28,'P','Y','K',big=True)
    # two birds, beak to beak
    for fl,c,w,ck in ((False,'N','S','P'),(True,'P','R','R')):
        f=lambda m:{(37-x,y) for x,y in m} if fl else m
        t=f(g.poly([(5,18),(6,25),(-1,26),(-1,21)]));line(g,t);g.fill(t,c)
        pix(g,19 if fl else 3,9,[r.replace('C',c).replace('D',ck) for r in BIRD],'K',fl)
        q=f(g.poly([(3,17),(9,17),(10,20),(8,23),(5,25),(3,23)]));line(g,q);g.fill(q,c);g.fill({p for p in q if p[1]>=21},w)
        g.fill(f(g.rect(11,13,3,3)),'K');dots(g,{(11,13)} if not fl else {(24,13)},'W')
    return g
