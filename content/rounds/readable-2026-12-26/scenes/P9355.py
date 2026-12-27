from easter_kit import *
PAL=dict(S='#7FD6FF',G='#4DBB3C',B='#9A5226',Y='#FFD84A',P='#FF9CC8',R='#D6286B',V='#9A5FE8')
def cup(g,x,y,w):
    c=g.poly([(x-.2,y+8),(x+w+.2,y+8),(x+w-2,y+17),(x+2,y+17)]);line(g,c);g.fill(c,'Y');g.fill({p for p in c if (p[0]-x)%5 in (3,4)},'B')
def draw():
    g=A(48,46,'S')
    # bushes with daisies
    b=E(-6,17,18,24,2.3)|E(8,21,16,20,2.3)|E(23,11,18,28,2.3)|E(34,8,18,28,2.3)|g.rect(0,29,48,12);g.fill(b,'G')
    bunting(g,[1,9,17,25,33,41],0,['Y','V','P'],5,5,1)
    daisy(g,38,9)
    # the cloth
    t=g.rect(-1,40,50,10);line(g,t);g.fill(t,'P')
    for i in range(-1,7): g.fill(E(i*8,37,8,8,2.4)-g.rect(0,30,48,10),'W')
    g.fill(g.rect(0,40,48,2),'W')
    # the stand with two cakes
    s=g.rect(1,31,26,2);f=g.rect(12,33,4,5)|g.rect(8,38,12,3,1);line(g,s|f);g.fill(s,'W');g.fill(f,'S')
    cup(g,1,14,12);small_bunny(g,1,14,12,10,8,body_h=0,ew=2)
    cup(g,14,14,12);c=E(14,16,12,8)|E(16,12,8,7)|g.rect(19,10,2,4);line(g,c);g.fill(c,'P');k=E(18,7,4,4);line(g,k);g.fill(k,'R')
    g.fill(g.rect(17,16,2,3)|g.rect(21,16,2,3)|{(18,20),(19,21),(20,21),(21,20)},'K');g.fill(g.rect(14,19,3,2)|g.rect(23,19,3,2),'R')
    # the teapot
    h=E(36,23,12,11,2.4)-g.rect(40,26,6,5,1);line(g,h);g.fill(h,'V')
    s=g.poly([(27,20),(30,20),(32,28),(34,30),(33,35),(29,30)]);line(g,s);g.fill(s,'V');g.fill(cut(s,lambda i,j:j<22),'P')
    m=body(g,E(30,22,13,16,2.5),'V');l=g.rect(33,20,7,3,1);body(g,l,'P');k=g.rect(35,17,3,3);line(g,k);g.fill(k,'R')
    daisy(g,33,27,out=False)
    # an egg
    q=pegg(g,22,34,7,8,'Y');g.fill(g.rect(22,37,7,2)&q,'R')
    return g
