"""The third hundred drawn again (the owner, 2026-12-28: «монализа слишком вытянута, плоская овечка … все пересмотреть надо»): chubby heroes of solids on the
kit of the two accepted hundreds (../h100/kit.py). Here are the ready parts of a hero, so that every one has the same good proportions: a wide round head of
about half the height, big shining eyes, a plump body, short thick arms and feet, light from the upper left on every big mass.

World units: a hero stands from y = -7 (feet) to y = 6 (crown), x = 0 is the middle column, z towards us."""
import sys,os;sys.path.insert(0,os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))),'h100'))
from kit import *
S=lambda p=5,y=0:Scene(yaw=y,pitch=p)
M=lambda ramp,*sh,**k:Mat(ramp,share=sh or None,**k)
# eyes (cells): E5 the hero's, E4 a smaller one's, SL half closed, CL closed smiling, UP closed the other way
E6='..JJ..|.JJJJ.|JWWJJJ|JWWJJJ|JJJJJJ|JJJJWJ|.JJJJ.|..JJ..'
E5='.JJJ.|JWWJJ|JWWJJ|JJJJJ|JJJWJ|.JJJ.'
E4='.JJ.|JWJJ|JWJJ|JJJJ|.JJ.'
E3='.J.|JWJ|JJJ|JJJ|.J.'
SL='EEEEE|JWJJJ|JJJJJ|.JJJ.'
CL='.JJJ.|J...J'
UP='J...J|.JJJ.'
ANG='E....|EEE..|JWWEE|JWJJJ|JJJJJ|.JJJ.'
HEART='.RR.RR.|RRRRRRR|RRRRRRR|.RRRRR.|..RRR..|...R...'
def on(s,f,m,x=0,y=0,z=0,**k): s.add(at(f,x,y,z,**k),m);return s
def two(s,f,m,x,y,z=0,rz=0,ry=0,rx=0):
    """The part on both sides, mirrored."""
    for q in(-1,1): s.add(at(f,q*x,y,z,rz=q*rz,ry=q*ry,rx=rx),m)
    return s
def head(s,m,y=2.4,r=(4.2,3.4,2.9),z=.4,x=0): return on(s,ell(*r),m,x,y,z)
def body(s,m,y=-3.2,r=(2.9,2.8,2.2),z=0,x=0): return on(s,ell(*r),m,x,y,z)
def feet(s,m,x=1.5,y=-6.0,r=(1.35,.8,1.6),z=.9): return two(s,ell(*r),m,x,y,z)
def arm(s,m,a,b,r=.95,r2=None,hand=None,hr=1.0,mid=None,cx=0):
    """An arm from a to b (through mid), a paw of material `hand` at its end; q = both sides when a is a list of one."""
    f=tube([a,mid,b],r,r2 or r) if mid else cap(a,b,r,r2 or r);s.add(f,m)
    if hand: s.add(at(ball(hr),*b),hand)
    return s
def arms(s,m,a,b,r=.95,r2=None,hand=None,hr=1.0,mid=None):
    f=lambda p,q:(p[0]*q,p[1],p[2])
    for q in(-1,1): arm(s,m,f(a,q),f(b,q),r,r2,hand,hr,f(mid,q) if mid else None)
    return s
def round_ears(s,m,inn=None,x=3.2,y=5.0,r=1.35,z=-.2):
    two(s,ell(r,r,.8),m,x,y,z)
    if inn: two(s,ell(r*.58,r*.58,.5),inn,x,y,z+.62)
    return s
def cat_ears(s,m,inn=None,x=2.6,y=5.2,k=1.0,rz=-16,z=-.1):
    two(s,plate([(-1.5*k,-1.4*k),(0,1.7*k),(1.5*k,-1.4*k)],.6,.25),m,x,y,z,rz=rz)
    if inn: two(s,plate([(-.7*k,-1.0*k),(0,.8*k),(.7*k,-1.0*k)],.3,.1),inn,x,y,z+.5,rz=rz)
    return s
def long_ears(s,m,inn=None,x=1.6,y=5.0,l=4.2,r=.95,rz=-9,z=-.2):
    for q in(-1,1):
        a=math.radians(rz)*q;e=(q*x+l*-math.sin(a),y+l*math.cos(a),z);s.add(cap((q*x,y,z),e,r),m)
        if inn: s.add(cap((q*x+.25*l*-math.sin(a),y+.3*l*math.cos(a),z+.65),(q*x+l*-math.sin(a)*.95,y+l*math.cos(a)*.95,z+.65),r*.45),inn)
    return s
def side_ears(s,m,inn=None,x=4.6,y=2.8,r=(1.7,.95,.7),rz=-18,z=0):
    two(s,ell(*r),m,x,y,z,rz=rz)
    if inn: two(s,ell(r[0]*.6,r[1]*.55,.4),inn,x,y,z+r[2]*.75,rz=rz)
    return s
def wool(s,m,pts,r=1.3):
    for p in pts: s.add(at(ball(p[3] if len(p)>3 else r),p[0],p[1],p[2]),m)
    return s
def ringed(cx,cy,rx,ry,n,a0=0,a1=360,z=0): return [(cx+rx*math.sin(math.radians(a0+(a1-a0)*i/max(1,n-1 if a1-a0<360 else n))),cy+ry*math.cos(math.radians(a0+(a1-a0)*i/max(1,n-1 if a1-a0<360 else n))),z) for i in range(n)]
CROWN=lambda w=2.6,h=2.4,n=5,d=.7:plate([(-w*.86,-h/2),(-w,h*.42)]+[(-w+2*w*(i+.5)/(n-1)-(0),(-h*.02 if i%1==0 else 0)) if k==0 else (-w+2*w*(i+1)/(n-1),h*(.62 if i+1==(n-1)/2 else .42)) for i in range(n-1) for k in(0,1)]+[(w*.86,-h/2)],d,.08)
def P_(c): return len(c.g[0]),len(c.g)
def bg(c,f,w=None,h=None,ax=.5,ay=1.,band=None,line='E',bw=1,dy=0,dx=0):
    """The cut picture c laid on a sheet of w x h cells whose empty cells take f(x, y) (x from the middle, y from the top): a landscape behind a hero; what
    comes out of the sheet below is cut off. band: a frame's letter, bw cells wide, between two outlines. '.' of f leaves a cell empty."""
    c.cut();a,b=P_(c);w=w or a;h=h or b;X=round((w-a)*ax)+dx;Y=round((h-b)*ay)+dy;g=[[f(x-(w-1)/2,y) for x in range(w)] for y in range(h)]
    for j in range(b):
        for i in range(a):
            if c.g[j][i]!='.' and 0<=Y+j<h and 0<=X+i<w: g[Y+j][X+i]=c.g[j][i]
    if band:
        e=lambda q,ch:[[ch]*(len(q[0])+2)]+[[ch]+r+[ch] for r in q]+[[ch]*(len(q[0])+2)]
        g=e(g,line)
        for _ in range(bw): g=e(g,band)
        g=e(g,line)
    c.g=g;return c
def edge(c,line='E'):
    """An outline round whatever was put on by hand: every empty cell beside a filled one (by a side) whose filled neighbour is no outline."""
    w,h=P_(c);g=[['.']*(w+2)]+[['.']+r+['.'] for r in c.g]+[['.']*(w+2)];o=[r[:] for r in g]
    for y in range(h+2):
        for x in range(w+2):
            if g[y][x]=='.' and any(0<=x+a<w+2 and 0<=y+b<h+2 and g[y+b][x+a] not in('.',line) for a,b in((1,0),(-1,0),(0,1),(0,-1))): o[y][x]=line
    c.g=o;return c
def scaled(s,k,dx=0,dy=0):
    """The whole scene k times its size, moved: a scene must lie within 9 units of the middle."""
    s.parts=[((lambda P,f=f:f((P-np.array([dx,dy,0.]))/k)*k),m,h) for f,m,h in s.parts];return s
def sc(k,x,y,z=0,dx=0,dy=0): return x*k+dx,y*k+dy,z*k
