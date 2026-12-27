from summer_kit import *
def draw():
    g=A(48,48,'S')
    cloud(g,1,2,14,7);cloud(g,34,3,13,7)
    # the hall, the curtain with its note
    g.fill(g.rect(1,16,46,26),'N')
    c=g.poly([(14,17),(34,17),(36,41),(12,41)]);line(g,c);g.fill(c,'V')
    for s in (1,-1):
        q=lambda x:24-s*(24-x)
        d=g.poly([(q(11),17),(q(21),17),(q(19),22),(q(15.5),27),(q(13.5),31),(q(15),35),(q(16),41),(q(11),41)]);line(g,d);g.fill(d,'Y')
    pic(g,16,25,NOTE)
    # the roof
    r=g.poly([(24,5),(48,15),(0,15)]);line(g,r)
    for x,y in r:
        t=(x+.5-24)/max(.5,(y+.5-5)*24/10);g.fill({(x,y)},'RWRWR'[min(4,max(0,int((t+1)/2*5)))])
    g.fill(g.rect(23,0,2,6),'K');f=g.poly([(25,0),(34,2.5),(25,5)]);line(g,f);g.fill(f,'Y')
    for k in range(8):
        m=g.rect(6*k,15,5,3)|g.rect(6*k+1,18,3,1);line(g,m);g.fill(m,'RY'[k%2])
    # the loudspeakers
    for x in (0,38): speaker(g,x,20,10,21,'P','N','K')
    # the floor, the steps, the flowers
    for x,y,w,h,c in ((0,41,48,2,'Y'),(0,44,48,4,'R')): m=g.rect(x,y,w,h);line(g,m);g.fill(m,c)
    for x in (-4,38): body(g,E(x,41,14,12),'G')
    for x in (0,39): pic(g,x,38,F9,dict(C='W',M='Y'))
    return g
