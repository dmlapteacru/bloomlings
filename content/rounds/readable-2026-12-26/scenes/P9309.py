import json,os
from easter_kit import *
PAL=dict(S='#AAE0F8',G='#57B43B',D='#205C2F',P='#FD90BE',R='#EF3854',V='#9B6FEB',Y='#FDC11D')
def draw():
    """the owner's wreath as it was, on a round window in a pink wall, its ring, eggs and daisies cleaned"""
    R=json.load(open(os.path.dirname(os.path.abspath(__file__))+'/../was.json'))['P9309']['rows'];g=A(37,37,'P')
    g.fill(E(-3,-3,43,43,2.0),'S')
    # the ring of leaves
    m=set()
    for k in range(16): a=k*math.pi/8+.2;m|=g.ell(18.5+13.4*math.cos(a),19.2+13.4*math.sin(a),4.2,4.2)
    line(g,m,'D');g.fill(m,'G');n={p for p in m if (p[0]-18)**2+(p[1]-19)**2<11.6**2};g.fill(n,'D')
    # the bow and its ribbons from the old picture
    for y,r in enumerate(R[:18]):
        for x,c in enumerate(r):
            if c in 'RJ' and (c=='R' or 5<=x<=31): g.a[y][x]='K' if c=='J' else 'R'
            if c=='E': g.a[y][x]='R'
            if c=='W' and y<6: g.a[y][x]='W'
    g.fill(g.rect(8,9,6,1)|g.rect(23,9,6,1),'R') if 0 else None
    # daisies and eggs
    daisy(g,1,12);daisy(g,29,12)
    q=pegg(g,4,21,9,13,'P');g.fill(cut(q,lambda i,j:j in (25,26,29,30)),'W')
    q=pegg(g,24,21,9,13,'V');g.fill(cut(q,lambda i,j:j in (25,26,29,30)),'W')
    q=pegg(g,14,22,9,13,'Y');g.fill(cut(q,lambda i,j:j in (26,27,30,31)),'W')
    return g
