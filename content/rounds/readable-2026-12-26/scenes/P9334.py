from easter_kit import *
PAL=dict(S='#9FE6FF',N='#1C78D6',G='#5CC43A',D='#0B5C4A',O='#F58A1F',Y='#FFD31A',V='#A36BF0')
def draw():
    g=A(38,38,'S')
    g.fill(cloud(g,9,0,13,6),'W')
    # hedges
    h=E(-9,15,22,24,2.3)|E(24,16,24,24,2.3);line(g,h);g.fill(h,'D')
    # the lamp
    g.fill(g.rect(4,13,2,16)|g.rect(3,13,4,1),'K')
    l=g.rect(2,6,6,6)|g.rect(3,12,4,1);line(g,l);g.fill(l,'Y');g.fill(g.rect(1,5,8,1)|g.rect(2,3,6,2)|g.rect(3,2,4,1)|g.rect(4,1,2,1),'K');g.fill(g.rect(3,7,2,2),'W')
    # the wisteria
    for x,y,W in ((26,3,(6,6,4)),(33,3,(6,6,6,4,2))):
        m=set()
        for k,w in enumerate(W): m|=E(x+(6-w)//2,y+k*3,w,4,2.6)
        line(g,m);g.fill(m,'V');g.fill({p for p in m if p[0]<=x+1 and (p[1]-y)%3==1},'W') if 0 else None
    m=bumps(g,22,-4,18,7,8);line(g,m);g.fill(m,'G')
    # water, bridge
    g.fill(g.rect(0,28,38,10),'N')
    o=E(-6,20,50,44,2.1);i=E(9,28,20,24,2.1);b=o-i;line(g,b);g.fill(b,'W')
    u={q for q in b if (q[0],q[1]-4) not in b};low=b-u
    g.fill({q for q in low if int((math.atan2(q[1]-39,q[0]-18.5)+math.pi)/(math.pi/9))%2==0},'S')
    g.fill({q for q in low if (q[0],q[1]-1) in u},'K')
    for x,y,k in ((13,31,5),(20,34,5)): g.fill(g.rect(x,y,k,2)&i,'S')
    # the basket
    h=E(12,6,14,18,2.2)-E(14,8,10,16,2.2);line(g,h);g.fill(h,'O')
    q=pegg(g,19,11,6,8,'Y');q=pegg(g,13,11,6,8,'V')
    basket(g,11,16,16,9,'O','Y')
    # the banks
    for x in (-8,30): m=E(x,30,16,14,2.3);line(g,m);g.fill(m,'G')
    bloom(g,1,32);bloom(g,32,32)
    return g
