from easter_kit import *
PAL=dict(S='#9FE6FF',G='#5CC43A',D='#0B5C4A',O='#F58A1F',B='#8E4B22',Y='#FFD31A',P='#FF8FC0')
def pot(g,x,y,w,h,c='O',s='B'):
    p=set()
    for j in range(h-2): d=j*2//max(1,h-3);p|=g.rect(x+1+d,y+2+j,w-2-2*d,1)
    line(g,p);g.fill(p,c);g.fill({q for q in p if (q[0]+2,q[1]) not in p},s)
    r=g.rect(x,y,w,3);line(g,r);g.fill(r,c)
def draw():
    g=A(48,48,'S')
    # the trees outside, over the roof
    roof=lambda a:round(abs(a-23.5)*.7)+1
    g.fill({(a,y) for a in range(48) for y in range(roof(a)+1)},'D')
    for x,y,w,h in ((-4,-3,12,9),(41,-3,12,9),(-3,8,7,6),(44,8,7,6)): g.fill({p for p in E(x,y,w,h,2.2) if 0<=p[0]<48 and p[1]<=roof(p[0])},'G')
    # the glass house: white ribs
    W={(a,roof(a)+k) for a in range(48) for k in range(3)}|g.rect(0,19,48,2)|g.rect(8,13,2,30)|g.rect(38,13,2,30)|g.rect(23,3,2,40)
    g.fill(W,'W')
    # the floor
    f=g.rect(-1,42,50,8);line(g,f);g.fill(f,'B')
    # the hanging pot
    g.fill(g.rect(23,5,2,5),'K')
    m=bumps(g,17,9,14,6,6)|E(16,11,3,8,2.4)|E(29,11,3,7,2.4);line(g,m);g.fill(m,'G')
    pot(g,19,14,10,8)
    # the cactus
    c=E(20,28,8,14,2.6)|g.rect(17,33,3,3)|E(16,30,3,6,3)|g.rect(28,35,3,3)|E(29,32,3,6,3);line(g,c);g.fill(c,'G');g.fill(g.rect(22,31,1,7)|g.rect(25,31,1,7),'D')
    k=E(22,25,4,4);line(g,k);g.fill(k,'P');pot(g,18,38,12,9)
    # the big pot of flowers
    m=E(0,27,16,12);line(g,m);g.fill(m,'G');pot(g,1,35,14,12)
    for x,y in ((3,28),(12,29),(8,22)): flower(g,x,y,'P','Y',4)
    # the bench, its plants
    l=g.rect(34,38,4,9);line(g,l);g.fill(l,'O')
    b=g.rect(32,35,17,3);line(g,b);g.fill(b,'O')
    for q in (leaf(g,40,29,32.5,21,5.5),leaf(g,40,29,47.5,21,5.5),leaf(g,40,29,37,15,6.5),leaf(g,40,29,43.5,15,6.5)): line(g,q);g.fill(q,'G')
    pot(g,35,27,11,8,'P','P')
    daisy(g,40,40)
    return g
