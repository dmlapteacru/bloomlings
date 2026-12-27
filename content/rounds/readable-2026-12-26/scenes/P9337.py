from easter_kit import *
PAL=dict(S='#7FD6FF',G='#5CC43A',D='#0B5C4A',B='#8E4B22',Y='#FFD31A',P='#FFA6C9',V='#8A4FE0')
def draw():
    g=A(45,44,'S')
    g.fill(cloud(g,1,2,15,8),'W')
    h=E(-14,14,40,30,2.2)|E(14,18,48,30,2.2);line(g,h);g.fill(h,'D')
    picket(g,-1,18,3,8,gap=2)
    m=E(-16,27,80,40,2.4);line(g,m);g.fill(m,'G')
    # the windmill
    t=g.poly([(35.5,8),(40.5,8),(43,29),(33,29)]);line(g,t);g.fill(t,'B');g.fill(g.rect(36,22,4,6),'Y')
    c=(37,9)
    for dx,dy in ((1,1),(-1,1),(1,-1),(-1,-1)):
        q=set()
        for k in range(1,7): q|={(c[0]+(k if dx>0 else -k)+a,c[1]+(k if dy>0 else -k)+b) for a in (0,1,2) for b in (0,1)}
        line(g,q);g.fill(q,'Y')
    k=g.rect(36,8,4,4,1);line(g,k);g.fill(k,'V')
    # the lamb
    for x in (4,11): body(g,g.rect(x,34,5,8),'P');g.fill(g.rect(x,40,5,2),'B')
    w=puff(g,11.5,30,7.5,5.5,8,4,.2);body(g,w,'W','S',k=2)
    curl(g,2,26);curl(g,8,31)
    for x in (18,25): body(g,g.rect(x,34,5,8),'P');g.fill(g.rect(x,40,5,2),'B')
    c=puff(g,24,31.5,5.5,3.5,7,3.4,.3);body(g,c,'W','S')
    for m in (g.poly([(16,17),(16,22),(12,24),(8,23),(8,20),(11,17)]),g.poly([(32,17),(32,22),(36,24),(40,23),(40,20),(37,17)])): body(g,m,'P')
    w=puff(g,24,17,7,5,9,3.6,.1);body(g,w,'W')
    f=body(g,E(15,15,18,14,2.5),'P');q=E(17,8,14,11,2.2);g.fill(q&(f|w),'W')
    face(g,24,19,16,4,5,7,ck=None,nose='B')
    # the bow and the bell
    n=E(17,29,6,5,2.3)|E(25,29,6,5,2.3);line(g,n);g.fill(n,'V');b=E(21,29,6,6,2.4);line(g,b);g.fill(b,'Y')
    daisy(g,34,34,True)
    return g
