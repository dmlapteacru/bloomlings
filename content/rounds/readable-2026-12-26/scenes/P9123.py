from summer_kit import *
def draw():
    g=A(48,48,'S')
    cloud(g,1,2,14,7);cloud(g,34,1,13,7)
    # the hall, the curtain with its note
    g.fill(g.rect(2,14,44,29),'N')
    c=g.poly([(15,17),(33,17),(37,40),(11,40)]);line(g,c);g.fill(c,'V')
    pic(g,18,23,NOTE,dict(W='W'))
    # the roof
    r=g.poly([(24,3),(47.5,14),(.5,14)]);line(g,r)
    for x,y in r:
        t=(x+.5-24)/max(.5,(y+.5-3)*23.5/11);g.fill({(x,y)},'RWRWR'[min(4,max(0,int((t+1)/2*5)))])
    g.fill(g.rect(23,0,2,4),'K');f=g.poly([(25,0),(32,2),(25,4)]);line(g,f);g.fill(f,'Y')
    for k in range(8):
        m=g.rect(6*k,14,5,3)|g.rect(6*k+1,17,3,1);line(g,m);g.fill(m,'RY'[k%2])
    # the lamps
    for x in (14,22,30): bulb(g,x,19,'Y',4,3)
    # the loudspeakers
    for x in (1,37): speaker(g,x,21,10,20,'P','N')
    # the floor and the steps
    for x,y,w,c in ((0,41,48,'Y'),(8,44,32,'R')): m=g.rect(x,y,w,2);line(g,m);g.fill(m,c)
    m=g.rect(0,46,48,2);line(g,m);g.fill(m,'G')
    return g
