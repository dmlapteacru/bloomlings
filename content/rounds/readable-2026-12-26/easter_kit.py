"""The Easter scenes' own things (P93..): the bunny's head, the chick, painted eggs, tulips, daisies, bushes, blossom, a woven basket.
x, y is the upper left corner of the body; the outline runs one cell outside it."""
from lib import *
from motifs import *
def move(m,dx,dy): return {(x+dx,y+dy) for x,y in m}
def flip(m,x0,w): return {(2*x0+w-1-x,y) for x,y in m}
def cut(m,f): return {p for p in m if f(*p)}
def ear(x,y,w,h,lean=0):
    """a long ear; lean: how many cells its top leans to the right (negative: left)"""
    m=set()
    for j in range(h):
        t=(j+.5)/h;r=w/2*(min(1,(1-((1-t/.38)**2.4 if t<.38 else 0)))**.5 if t<.38 else 1-.12*(t-.38)/.62)
        s=round(lean*(1-t))
        m|={(x+i+s,y+j) for i in range(w) if abs(i+.5-w/2)<=r+.01}
    return m
def ears(g,L,c='W',inn='P',sh=None):
    """L: (x, y, w, h, lean) for each ear, drawn before the head"""
    for x,y,w,h,l in L:
        m=ear(x,y,w,h,l);body(g,m,c)
        i={p for p in m if all((p[0]+a,p[1]+b) in m for a in (-1,0,1) for b in (-2,-1,0,1,2))} if w<8 else {p for p in m if all((p[0]+a,p[1]+b) in m for a in (-2,-1,0,1,2) for b in (-2,-1,0,1,2))}
        g.fill({p for p in i if p[1]<y+h-1},inn)
EY={(4,5):['.KK.','KWKK','KWKK','KKKK','.KK.'],(3,4):['.K.','KWK','KKK','.K.'],(4,4):['.KK.','KWKK','KKKK','.KK.'],(3,5):['.K.','KWK','KWK','KKK','.K.'],(5,5):['.KKK.','KWWKK','KWKKK','KKKKK','.KKK.'],(3,3):['KKK','KWK','KKK']}
def eye2(g,x,y,w,h,c='W'):
    """a round shining eye with its glint inside: for white and pale faces"""
    for j,r in enumerate(EY[(w,h)]):
        for i,q in enumerate(r):
            if q=='K': g.fill({(x+i,y+j)},'K')
            if q=='W': g.fill({(x+i,y+j)},c);g.keep.add((x+i,y+j))
def face(g,x,y,w,ew=3,eh=4,gap=9,ck='P',nose='P',mouth='w',ckw=3,down=0,shut=False):
    """eyes, cheeks, nose and mouth on a head whose face's middle column is x (w odd) ; y the eyes' top; gap the cells between the eyes"""
    a=x-gap//2-ew;b=x+gap//2+1
    if shut:
        for q in (a,b): g.fill({(q-1,y+2),(q+ew,y+2)}|g.rect(q,y+1,ew,1),'K')
    else: eye2(g,a,y,ew,eh);eye2(g,b,y,ew,eh)
    if ck: g.fill(g.rect(a-ckw+1,y+eh+down,ckw,2)|g.rect(b+ew-1,y+eh+down,ckw,2),ck)
    n=y+eh-1
    if mouth=='w':
        g.fill(g.rect(x-1,n,3,1)|{(x,n+1)},nose);g.fill({(x,n+2),(x-1,n+3),(x-2,n+3),(x+1,n+3),(x+2,n+3),(x-3,n+2),(x+3,n+2)},'K')
    if mouth=='o':
        g.fill(g.rect(x-1,n,3,1)|{(x,n+1)},nose);g.fill(g.rect(x-1,n+3,3,2),'K')
    if mouth=='smile':
        g.fill(g.rect(x-1,n,3,1)|{(x,n+1)},nose);g.fill(g.rect(x-2,n+3,5,1)|{(x-3,n+2),(x+3,n+2)},'K')
def zig(m,y,h,per=6,amp=2,x0=0):
    """a zigzag band of m: h high, its teeth amp deep, one tooth per cells wide"""
    o=set()
    for i,j in m:
        k=(i-x0)%per;t=min(k,per-1-k);d=round(t*amp/((per-1)//2)) if per>2 else 0
        if y-d<=j-amp<y-d+h: o.add((i,j))
    return o
def dots(g,m,L,c):
    for x,y in L: g.fill(g.rect(x,y,2,2)&m,c)
def eggm(x,y,w,h):
    m=set()
    for j in range(h):
        t=(j+.5)/h;r=(w/2)*max(0,1-abs((t-.58)/.585)**2.15)**.5 if t<.58 else (w/2)*max(0,1-abs((t-.58)/.44)**2.3)**.5
        m|={(x+i,y+j) for i in range(w) if abs(i+.5-w/2)<=r}
    return m
def pegg(g,x,y,w,h,c,shade=None,k=2,glint='W',keepglint=False):
    """an egg's body to paint bands on; returns its mask. Paint, then call shine()"""
    m=eggm(x,y,w,h);body(g,m,c,shade,k=k);return m
TU=['P..P..P','PP.P.PP','PPPPPPP','PPPPPPP','PPPPPPP','PPPPPPP','.PPPPP.','..PPP..']
def tulip(g,x,y,c,sh,stem=0,sc='G',leaf=True):
    m={(x+i,y+j) for j,r in enumerate(TU) for i,q in enumerate(r) if q!='.'}
    if stem:
        s=g.rect(x+3,y+8,1,stem)|g.rect(x+2,y+8,2,stem);l=set()
        if leaf: l=E(x-2,y+10,5,stem,2)|E(x+4,y+9,5,stem,2)
        if leaf=='v': L=globals()['leaf'];l=L(g,x+3,y+9+stem,x-3,y+10,4.6)|L(g,x+4,y+9+stem,x+10,y+10,4.6)
        line(g,s|l);g.fill(s|l,sc)
    line(g,m);g.fill(m,c)
    if sh: g.fill({p for p in m if p[0]>=x+5 or p[1]>=y+6} if sh!=c else set(),sh)
    return m
D9=['..WW.WW..','.WWWWWWW.','WWWWWWWWW','WWWYYYWWW','.WWYYYWW.','WWWYYYWWW','WWWWWWWWW','.WWWWWWW.','..WW.WW..']
D7=['.WW.WW.','WWWWWWW','WWYYYWW','.WYYYW.','WWYYYWW','WWWWWWW','.WW.WW.']
def daisy(g,x,y,big=False,c='W',mid='Y',out=True):
    R=D9 if big else D7;m={(x+i,y+j) for j,r in enumerate(R) for i,q in enumerate(r) if q!='.'}
    if out: line(g,m)
    g.fill(m,c);g.fill({(x+i,y+j) for j,r in enumerate(R) for i,q in enumerate(r) if q=='Y'},mid);return m
def bumps(g,x,y,w,r,h):
    """a bush's top: round masses r wide side by side over a block down to y+h"""
    m=set();n=max(1,round(w/(r*.8)))
    for k in range(n): m|=E(x+round(k*(w-r)/max(1,n-1)),y+(0 if k%2 else 2),r,r)
    return {p for p in m|g.rect(x+1,y+r//2+2,w-2,h-r//2-2) if p[1]<y+h}
def basket(g,x,y,w,h,c,sh,rim=3,lean=2,look='stave'):
    """a woven basket: a thick rim over a body narrowing to its foot, bricks of the shade"""
    b=set()
    for j in range(h-rim):
        d=round(lean*j/(h-rim-1)) if h-rim>1 else 0;b|=g.rect(x+1+d,y+rim+j,w-2-2*d,1)
    if True: b-={(min(p[0] for p in b if p[1]==y+h-1),y+h-1),(max(p[0] for p in b if p[1]==y+h-1),y+h-1)}
    line(g,b);g.fill(b,c)
    if look=='stave':
        k=(w-2-3)//5;o=x+1+((w-2)-(5*k+3))//2;g.fill({p for p in b if (p[0]-o)%5>=3},sh)
    if look=='brick':
        for r in range(0,h-rim,2): g.fill({p for p in b if p[1]-y-rim in (r,r+1) and (p[0]-x-1+(r//2%2)*3)%6>=3},sh)
    r=g.rect(x,y,w,rim,1);line(g,r);g.fill(r,c);g.fill(cut(r,lambda i,j:j==y+rim-1),sh) if sh else None
    return b|r
def chick(g,x,y,w,h,c='Y',sh='O',beak='O',ck='P',look=0,wing=True,feet=True,tuft=True,ew=2,eh=3,k=2):
    """a round chick from the front; look moves its face sideways"""
    if feet:
        for q in (x+w//2-5,x+w//2+2): f=g.rect(q,y+h,4,2);line(g,f);g.fill(f,beak)
    if tuft: t={(x+w//2-1,y-2),(x+w//2,y-2),(x+w//2,y-1),(x+w//2-1,y-1),(x+w//2+1,y-3),(x+w//2+1,y-2)};line(g,t);g.fill(t,c)
    if wing:
        for q in (E(x-3,y+h//2,6,h*2//5),E(x+w-3,y+h//2,6,h*2//5)): body(g,q,c)
    m=body(g,E(x,y,w,h,2.4),c,sh,k=k)
    if tuft: g.fill(t,c);g.fill({(x+w//2-1,y),(x+w//2,y)},c)
    cx=x+w//2+look;e=y+h//3-1;a=cx-2-ew-1;b=cx+3
    eyes(g,a,b,e,ew,eh);bk=g.rect(cx-1,e+eh-1,3,1)|g.rect(cx-2,e+eh,5,1)|g.rect(cx-1,e+eh+1,3,1);g.fill(bk,beak)
    if ck: g.fill(g.rect(a-2,e+eh,2,2)|g.rect(b+ew,e+eh,2,2),ck)
    return m
def picket(g,x,y,n,h,c='W',w=3,gap=2,cols=None):
    """a pale fence on a dark hedge, without outline: n boards with two rails"""
    m=set()
    for k in range(n): a=x+k*(w+gap);m|=g.rect(a,y,w,h)-{(a,y),(a+w-1,y)}
    W=n*(w+gap)-gap;m|=g.rect(x-gap,y+3,W+2*gap,2)|g.rect(x-gap,y+h-4,W+2*gap,2);g.fill(m,c);return m
LE=['...GG...','GG.GG.GG','GG.GG.GG','GG.GG.GG','.GGGGGG.','..GGGG..']
def carrot(g,x,y,h=12,w=8,out=False):
    """a carrot in the ground: its leaves (six rows above y), its shoulders at y, its tip at y+h"""
    m=set()
    for j in range(h): r=w/2*(1-(j/h)**1.7);m|={(x+i,y+j) for i in range(w) if abs(i+.5-w/2)<=max(r,1)}
    m-={(x,y),(x+w-1,y)}
    t={(x+i,y-6+j) for j,r in enumerate(LE) for i,q in enumerate(r) if q!='.'}
    if out: line(g,t)
    g.fill(t,'G');line(g,m);g.fill(m,'O')
    g.fill(g.rect(x,y+3,4,1)|g.rect(x+w-4,y+5,3,1)|g.rect(x+2,y+8,2,1),'B');g.fill(g.rect(x+1,y+1,3,1),'Y');return m
def staves(g,b,c,sh,x0=0,a=3,s=2):
    """upright staves of a basket: a cells of c, s of its shade"""
    g.fill(b,c);g.fill({p for p in b if (p[0]-x0)%(a+s)>=a},sh)
def canopy(g,w,h,c='P',sh='R',r=11,out=True,off=0,step=8):
    """a blossoming crown hanging over the top edge: round masses, their feet at about h"""
    m=g.rect(-2,-2,w+4,h-5)
    for i,x in enumerate(range(-4+off,w,step)): m|=E(x,h-r-(i%2)*2,r,r,2.2)
    m={p for p in m if p[1]>=-2}
    if out: line(g,m)
    g.fill(m,c);g.fill({p for p in m if (p[0]+1,p[1]+2) not in m},sh);return m
def bloom(g,x,y,c='W',mid='Y',big=False):
    """a small blossom without outline, for a crown or a meadow"""
    R=['.WW.WW.','WWW.WWW','.WYYYW.','WWYYYWW','WWWWWWW','.WW.WW.'] if big else ['.WWW.','WWYWW','WYYYW','WWYWW','.WWW.']
    for j,r in enumerate(R):
        for i,q in enumerate(r):
            if q!='.': g.fill({(x+i,y+j)},c if q=='W' else mid)
def leaf(g,x1,y1,x2,y2,w,p=.75,bend=0):
    """a plump leaf between two points, w across its middle; bend pushes its middle sideways"""
    m=set();d=math.hypot(x2-x1,y2-y1);ux=(x2-x1)/d;uy=(y2-y1)/d
    for j in range(-4,g.h+4):
        for i in range(-4,g.w+4):
            a=i+.5-x1;b=j+.5-y1;t=(a*ux+b*uy)/d
            if 0<=t<=1:
                s=math.sin(math.pi*t);q=-a*uy+b*ux-bend*s
                if abs(q)<=w/2*s**p: m.add((i,j))
    return m
def sprig(g,x,y,face='L',hair='G',light='L',look=0,mouth='P',ck='P'):
    """Sprig's head, about 30 wide and 28 high: plump leaves of hair over a pale face; x, y its box's upper left"""
    F=lambda *a:leaf(g,x+a[0],y+a[1],x+a[2],y+a[3],*a[4:])
    def put(m,*lit):
        line(g,m);g.fill(m,hair)
        for q in lit: g.fill(q&m,light)
    put(F(14,8,25,-3,8,.7,1))
    put(F(15,8,33,8,9,.65,-2),F(21,5,29,6,2.4))
    put(F(13,8,-3,6,9,.65,1),F(8,5,1,5,2.4))
    put(F(19,5,30,24,11,.65,-2));put(F(11,5,1,24,11,.65,2))
    h=body(g,E(x+4,y+9,23,19,2.5),face,hair,k=2)
    put(F(3,14,27,10,11,.6,-4),F(9,7,18,6,2.6))
    c=x+15+look
    for q in (c-8,c+5): g.fill(E(q,y+15,4,6,3),'K');g.fill(g.rect(q+1,y+16,2,2),'W')
    g.fill(g.rect(c-11,y+21,3,2)|g.rect(c+9,y+21,3,2),ck)
    g.map(c-3,y+21,[r.replace('#',mouth) for r in ('KKKKKKK','K#####K','.K###K.','..KKK..')])
    return h
def small_bunny(g,x,y,w=13,h=11,eh=9,sh='S',inn='P',body_h=9,look=0,bw=None,bc='W',bs=None,ew=3,lean=0,c0='W',ck=None,near=0):
    """a little sitting bunny; x, y the head's upper left (its ears stand eh above)"""
    e=4 if w<15 else 5
    for a,l in ((x+1+near,-lean),(x+w-1-e,lean)):
        m=ear(a,y-eh,e,eh+3,l);body(g,m,c0)
        g.fill({p for p in m if (p[0]-1,p[1]) in m and (p[0]+1,p[1]) in m and y-eh+2<=p[1]<y},inn)
    if body_h: b=bw or w-2;body(g,E(x+(w-b)//2,y+h-3,b,body_h+3,2.5),bc,bs or sh)
    m=body(g,E(x,y,w,h,2.5),c0,sh,k=1 if w<14 else 2)
    c=x+w//2+look;v=y+(h-1)//2-2
    for q in (c-2-ew,c+3):
        g.fill(g.rect(q,v,ew,4 if ew>2 else 3)-({(q,v),(q+ew-1,v),(q,v+3),(q+ew-1,v+3)} if ew>3 else set()),'K')
        if ew>2: g.fill({(q+1,v+1)},'W');g.keep.add((q+1,v+1))
    g.fill(g.rect(c-1,v+3,3,1),inn);g.fill({(c-1,v+5),(c,v+4),(c+1,v+5)},'K')
    g.fill(g.rect(c-3-ew,v+4,3,2)|g.rect(c+1+ew,v+4,3,2),ck or inn);return m
CH=['....YYYY....','..YYYYYYYY..','.YYYYYYYYYY.','.YYYYYYYYYO.','YYWKYYYYWKYO','YYKKYYYYKKYO','YYKKYBBYKKYO','YPPYBBBBYPPO','YPPYYBBYYPPO','YYYYYYYYYYYO','YKYYYYYYYYKO','YYKYYYYYYKYO','.YKYYYYYOKO.','.KYYYYOOOOK.','...OOOOOO...']
def chick_s(g,x,y,beak='O',feet=True):
    """a small chick, 12 wide and 15 high, its feet under it"""
    m={(x+i,y+j) for j,r in enumerate(CH) for i,q in enumerate(r) if q!='.'}
    if feet:
        for q in (x+2,x+7): f=g.rect(q,y+15,3,2);line(g,f);g.fill(f,beak)
    line(g,m);g.map(x,y,[r.replace('B',beak) for r in CH])
    for q in (x+2,x+8): g.keep.add((q,y+4))
    return m
def hat(g,x,y,c,d,w=8,h=8,top='W'):
    """a party hat, w wide at its foot, with a pompon; y its tip"""
    m=set()
    for j in range(h): r=(j+1)*w/h/2;m|={(x+i,y+j) for i in range(w) if abs(i+.5-w/2)<=max(r,.9)}
    line(g,m);g.fill(m,c);g.fill(cut(m,lambda i,j:j-y in (h//2,h//2+1)),d);p=g.rect(x+w//2-2,y-3,4,3,1);line(g,p);g.fill(p,top)
def puff(g,cx,cy,rx,ry,n,r,a0=0):
    """a woolly mass: an ellipse with n round bumps on its edge"""
    m=g.ell(cx,cy,rx,ry)
    for k in range(n): a=a0+k*2*math.pi/n;m|=g.ell(cx+rx*math.cos(a),cy+ry*math.sin(a),r,r)
    return m
def curl(g,x,y,c='S',f=1):
    """a curl in the wool"""
    for j,r in enumerate(['##....##','.##..##.','..####..']): g.fill({(x+i,y+j) for i,q in enumerate(r) if q=='#'},c)
def sprig_s(g,x,y,face='L',hair='G',light='L',mouth='P',ck='P'):
    """Sprig's head for a smaller place, about 23 wide and 21 high"""
    F=lambda *a:leaf(g,x+a[0],y+a[1],x+a[2],y+a[3],*a[4:])
    def put(m,*lit):
        line(g,m);g.fill(m,hair)
        for q in lit: g.fill(q&m,light)
    put(F(10.5,5,18,-2,6,.7,1));put(F(12,5,24.5,6,7,.65,-1.5));put(F(9.5,5,-2,5,7,.65,1))
    put(F(14,3,22,18,8.5,.65,-1.5));put(F(8,3,1,18,8.5,.65,1.5))
    h=body(g,E(x+3,y+6,17,15,2.5),face,hair,k=1)
    put(F(2,10,20,8,8.5,.6,-3),F(7,5,13,4.4,2.4))
    c=x+11
    for q in (c-6,c+4): g.fill(g.rect(q,y+12,3,4),'K');g.fill({(q,y+12),(q,y+13)} if 0 else {(q+1,y+12),(q+1,y+13)},'W');g.keep|={(q+1,y+12),(q+1,y+13)}
    g.fill(g.rect(c-8,y+16,2,2)|g.rect(c+7,y+16,2,2),ck)
    g.map(c-2,y+16,[r.replace('#',mouth) for r in ('KKKKK','K###K','.KKK.')]);return h
def duck(g,x,y,c='W',sh='S',beak='O',s=1,ck='P'):
    """a swimming duck looking left, 26 wide and 18 high at s=1, its belly in the water; x, y its box's upper left"""
    q=lambda *a:E(x+round(a[0]*s),y+round(a[1]*s),round(a[2]*s),round(a[3]*s),2.3)
    b=q(6,8,19,11)|g.poly([(x+17*s,y+12*s),(x+26*s,y+5*s),(x+25*s,y+14*s)]);h=q(3,0,12,12)
    k=g.rect(x-round(1*s),y+round(6*s),round(5*s),round(3*s),1 if s>.8 else 0);line(g,k);g.fill(k,beak)
    line(g,b|h);g.fill(b|h,c)
    if sh: g.fill({p for p in b if (p[0]+1,p[1]+2) not in b},sh)
    return b,h
