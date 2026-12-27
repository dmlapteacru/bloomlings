from summer_kit import *
FIRE=['....R....','...RR....','...RRR.R.','.R.RRRRR.','.RRRRRRRR','RRRROORRR','RRROOOORR','RROOYYORR','RROYYYORR','.ROYYYOR.','..RROORR.']
PACK=['....OOOO....','....O..O....','..NNNNNNNN..','.NNNNNNNNNN.','NNNNNNNNNNNN','NNNNNNNNNNNN','KKKKKKKKKKKK','NNNNNYYNNNNN','NNNNNYYNNNNN','NNRRRRRRRRNN','NNRRRRRRRRNN','NNRRRRRRRRNN','NNRRRRRRRRNN','.NNNNNNNNNN.']
def pine(g,cx,y,w,h,c,shade=None):
    """a fir of three tiers, cx its middle"""
    m=set();t=h/3
    for k in range(3):
        a=y+k*t*.8;ww=w*(.55+.225*k);m|=g.poly([(cx,a),(cx+ww/2,a+t*1.4),(cx-ww/2,a+t*1.4)])
    line(g,m);g.fill(m,c);return m
def draw():
    g=A(39,39,'N')
    # the moon, the firs
    for cx,y,w,h,c in ((33,6,19,24,'D'),(1,5,15,26,'D'),(12,9,16,21,'D')): pine(g,cx,y,w,h,c)
    g.fill(g.rect(0,25,39,14),'G');g.fill(g.rect(0,24,39,1),'K')
    # the bulbs
    P=bez((-1,-2),(19.5,7),(40,-2));rope(g,P,'K',.5)
    for x,y in ((5,2),(13,3),(22,3),(30,2)): bulb(g,x,y,'Y',4,4)
    # the tent
    m=g.poly([(20.5,10),(36,33),(5,33)]);line(g,m);g.fill(m,'W')
    m=g.poly([(20,15),(27,33),(13,33)]);line(g,m);g.fill(m,'O')
    m=g.poly([(20,21),(23.5,33),(16.5,33)]);line(g,m);g.fill(m,'B')
    # the fire, the backpack
    m=g.rect(0,36,11,3,1);line(g,m);g.fill(m,'B');pic(g,1,25,FIRE)
    pic(g,26,24,PACK)
    return g
