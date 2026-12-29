"""The hundred pictures of 2026-12-28 (hundred.json): each picture is a scene (vox.py) and what is put on its cells by hand (eyes, small signs, corrections).

A file tNN.py holds ten: `@pic('P1224',38,38)` over a function that returns a Scene, then `@hand('P1224')` over a function of a Cells. The model's cells are
kept in work/h100 by the text of the scene function, so that a correction by hand costs nothing. python3 h100/tNN.py [codes…] builds (4 at a time) and writes pics/<code>.json;
python3 h100/look.py <out.png> <codes…> shows them with rulers."""
import sys,os,json,hashlib,inspect,pickle,collections
from concurrent.futures import ProcessPoolExecutor
V=os.path.dirname(os.path.dirname(os.path.abspath(__file__)));sys.path.insert(0,V)
from vox import *
import vox
CACHE='/tmp/claude-0/s/589535672954/scratchpad/h100cache' if os.path.isdir('/tmp/claude-0/s/589535672954/scratchpad') else V+'/h100/.cache'
os.makedirs(CACHE,exist_ok=True)
P={};HAND={}
class Scene(vox.Scene):
    """vox.Scene with a quieter inner line: only where another part stands clearly in front, or where one part really overlaps itself (never on a mere slope)."""
    def bounds(s,lo=-9.6,hi=9.6,n=49): super().bounds(lo,hi,n)
    def cells(s,W=40,Hh=40,ss=4,edge=.022,own_edge=.16,passes=3):
        s.bounds();cx,cy,k=s.fit(W,Hh,-9.,9.,136);w,h=W+4,Hh+4;m=ss*ss
        if s.yaw==0: cx=-(math.floor(w/2-cx*k)+.5-w/2)/k          # seen straight on: the middle x = 0 falls on the middle of a column, both sides mirror
        gx=((np.arange(w*ss)+.5)/ss-w/2)/k+cx;gy=cy-((np.arange(h*ss)+.5)/ss-h/2)/k;U,V=np.meshgrid(gx,gy)
        P,t,hit=s.shoot(U.ravel(),V.ravel());n=len(t);v=np.zeros(n);sp=np.zeros(n);id_=np.full(n,-1);pt=np.full(n,-1);mats=[]
        def idx(q):
            if q not in mats: mats.append(q)
            return mats.index(q)
        i=np.nonzero(hit)[0];v[i],sp[i],_=s.light_at(P[i]);own=s.who(P[i]);pt[i]=own
        for j,(f,q,_) in enumerate(s.parts):
            r=i[own==j]
            if not len(r): continue
            id_[r]=idx(q)
            if q.pattern is not None:
                z=q.pattern(P[r])
                for a,sub in enumerate(q.subs): id_[r[z==a]]=idx(sub)
        B=lambda a:a.reshape(h,ss,w,ss).transpose(0,2,1,3).reshape(h,w,m)
        I,V2,S2,T,O=B(id_),B(v),B(sp),B(t),B(pt);g=np.full((h,w),-1);tone=np.zeros((h,w),int);dep=np.full((h,w),99.);lit=np.zeros((h,w));spc=np.zeros((h,w));part=np.full((h,w),-1)
        for y in range(h):
            for x in range(w):
                c=collections.Counter(I[y,x][I[y,x]>=0].tolist())
                if not c or sum(c.values())<m*.5 and not any(mats[z].small and c[z]>=m*.38 for z in c): continue
                b=max(c,key=lambda z:c[z]*(1.9 if mats[z].small else 1));g[y,x]=b;o=I[y,x]==b;lit[y,x]=V2[y,x][o].mean()+mats[b].up;dep[y,x]=T[y,x][o].mean();spc[y,x]=S2[y,x][o].mean();part[y,x]=collections.Counter(O[y,x][o].tolist()).most_common(1)[0][0]
        for b,q in enumerate(mats):
            o=g==b
            if not o.any() or len(q.ramp)<2: continue
            lims=q.at if q.fixed else [np.quantile(lit[o],min(1,c)) for c in np.cumsum(q.share)[:-1]]
            tone[o]=sum((lit[o]>=a).astype(int) for a in lims)
            if q.gloss: tone[o&(spc>1-q.gloss*.12)]=len(q.ramp)-1
        for _ in range(passes):
            n2=tone.copy()
            for y in range(1,h-1):
                for x in range(1,w-1):
                    if g[y,x]<0 or mats[g[y,x]].small: continue
                    nb=[tone[y+b,x+a] for a,b in((1,0),(-1,0),(0,1),(0,-1),(1,1),(-1,-1),(1,-1),(-1,1)) if g[y+b,x+a]==g[y,x]]
                    if len(nb)>=4:
                        z,cn=collections.Counter(nb).most_common(1)[0]
                        if nb.count(tone[y,x])<=2 and cn>=4: n2[y,x]=z
            tone=n2
        R=[['.' if g[y,x]<0 else mats[g[y,x]].ramp[tone[y,x]] for x in range(w)] for y in range(h)];a1,a2=edge*s.size,own_edge*s.size
        for y in range(h):
            for x in range(w):
                if g[y,x]<0: continue
                for a,b in((1,0),(-1,0),(0,1),(0,-1)):
                    X,Y=x+a,y+b
                    if 0<=X<w and 0<=Y<h and g[Y,X]>=0:
                        dd=dep[y,x]-dep[Y,X]
                        if part[y,x]!=part[Y,X] and dd>a1 and not mats[g[Y,X]].noline or dd>a2: R[y][x]=mats[g[y,x]].line
        for y in range(h):
            for x in range(w):
                if g[y,x]>=0: continue
                nb=[g[y+b,x+a] for a,b in((0,1),(-1,0),(1,0),(0,-1)) if 0<=x+a<w and 0<=y+b<h and g[y+b,x+a]>=0]
                if nb: R[y][x]=mats[nb[0]].line
        s.last=dict(cx=cx,cy=cy,k=k,w=w,h=h);return [''.join(r) for r in R]
class Mat(vox.Mat):
    """noline: a part laid on another (a stripe, a button) which draws no line round itself."""
    def __init__(s,ramp,share=None,noline=False,line='E',**k): super().__init__(ramp,share=share,line=line,**k);s.noline=noline
def lean(s,rz,n=None):
    """The scene's first n parts (all) leaning by rz degrees."""
    M=rot(rz=rz);n=len(s.parts) if n is None else n;s.parts=[((lambda P,f=f:f(P@M)) if i<n else f,m,h) for i,(f,m,h) in enumerate(s.parts)];return s
def pic(key,W=38,Hh=38,least=3,**kw):
    def d(f): P[key]=(f,W,Hh,least,kw);return f
    return d
def hand(key):
    def d(f): HAND[key]=f;return f
    return d
def specks(rows,least=3):
    """Folds a patch of fewer than `least` cells into its commonest neighbour; cells touching by a corner are one patch, so a slanting outline stays."""
    g=[list(r) for r in rows];h,w=len(g),len(g[0]);seen=set()
    for y in range(h):
        for x in range(w):
            if (x,y) in seen or g[y][x]=='.': continue
            c=g[y][x];q=[(x,y)];k=[];seen.add((x,y))
            while q:
                a,b=q.pop();k.append((a,b))
                for u in(a-1,a,a+1):
                    for v in(b-1,b,b+1):
                        if 0<=u<w and 0<=v<h and (u,v) not in seen and g[v][u]==c: seen.add((u,v));q.append((u,v))
            if len(k)<least:
                nb=collections.Counter(g[v][u] for a,b in k for u,v in((a+1,b),(a-1,b),(a,b+1),(a,b-1)) if 0<=u<w and 0<=v<h and g[v][u] not in('.',c))
                if nb:
                    for a,b in k: g[b][a]=nb.most_common(1)[0][0]
    return [''.join(r) for r in g]
STAR=lambda r,k=.46,n=5:plate([(r*(1 if i%2==0 else k)*math.sin(i*math.pi/n),r*(1 if i%2==0 else k)*math.cos(i*math.pi/n)) for i in range(2*n)],.25)
# stamps: '.' leaves the cell as it is, '_' empties it
EYE='.JJ.|JWJJ|JWJJ|JJJJ|.JJ.'
BIG='.JJJ.|JWWJJ|JWWJJ|JJJJJ|JJJJJ|.JJJ.'
EYE3='JJJ|JWJ|JJJ|JJJ'
EYEW='.WWW.|WWJJW|WWJJW|.WWW.'
EYE2='WJ|JJ|JJ'
BOLT='..EEEE|.EYYE.|EYYEE.|EYYYYE|EEYYE.|.EYE..|.EE...'
BOW='.EEE.....EEE.|EPPPE.E.EPPPE|EPPPPEREPPPPE|EPPPRRRRRPPPE|ERRPERRREPRRE|.EEERRRRREEE.|..EPPE.EPPE..|..EPRE.ERPE..|..EEE...EEE..'
WINK='.JJJ.|J...J'
class Cells:
    def __init__(s,rows,last,cam): s.g=[list(r) for r in rows];s.l=last;s.c=cam
    def p(s,x,y,z):
        q=s.c@np.array([x,y,z],float);l=s.l;return (q[0]-l['cx'])*l['k']+l['w']/2,l['h']/2-(q[1]-l['cy'])*l['k']
    def st(s,x,y,z,t,dx=0,dy=0):
        """A stamp with its middle where the world point stands."""
        r=t.split('|');a,b=s.p(x,y,z);X=round(a-len(r[0])/2)+dx;Y=round(b-len(r)/2)+dy
        for j,q in enumerate(r):
            for i,ch in enumerate(q):
                if ch!='.' and 0<=Y+j<len(s.g) and 0<=X+i<len(s.g[0]): s.g[Y+j][X+i]='.' if ch=='_' else ch
        return s
    def col(s,x,y,z): return math.floor(s.p(x,y,z)[0]+1e-6)
    def dab(s,X,Y,r):
        for j,q in enumerate(r):
            for i,ch in enumerate(q):
                if ch!='.' and 0<=Y+j<len(s.g) and 0<=X+i<len(s.g[0]): s.g[Y+j][X+i]='.' if ch=='_' else ch
        return s
    def mid(s,y,z,t,cx=0,dy=0):
        """A stamp of odd width exactly on the middle column (of the thing standing at x = cx)."""
        r=t.split('|');n=max(map(len,r));assert n%2,('odd width',t);return s.dab(s.col(cx,y,z)-n//2,round(s.p(cx,y,z)[1]-len(r)/2)+dy,r)
    def pair(s,x,y,z,t,cx=0,flip=False,dy=0):
        """The same stamp on both sides, its places mirrored to the cell; flip: the left one mirrored too."""
        r=t.split('|');n=max(map(len,r));r=[q.ljust(n,'.') for q in r];X=round(s.p(cx+x,y,z)[0]-n/2);Y=round(s.p(cx,y,z)[1]-len(r)/2)+dy;a=s.col(cx,y,z)
        s.dab(2*a-X-n+1,Y,[q[::-1] for q in r] if flip else r);return s.dab(X,Y,r)
    def disc(s,x,y,z,*rings):
        """True circles round one cell, largest first: (radius in cells, letter)."""
        a,b=s.col(x,y,z),math.floor(s.p(x,y,z)[1])
        for r,ch in rings:
            r=math.floor(r)+.5 if r>=2 else r          # a half: no single cell sticks out at the four ends
            for j in range(-int(r)-1,int(r)+2):
                for i in range(-int(r)-1,int(r)+2):
                    if i*i+j*j<=r*r and 0<=b+j<len(s.g) and 0<=a+i<len(s.g[0]): s.g[b+j][a+i]=ch
        return s
    def rect(s,x,y,z,w,h,ch,line=None):
        """A straight w x h rectangle of cells round a point, with a line round it."""
        X=s.col(x,y,z)-w//2;Y=math.floor(s.p(x,y,z)[1])-h//2
        if line: s.dab(X-1,Y-1,[line*(w+2)]*(h+2))
        return s.dab(X,Y,[ch*w]*h)
    def eyes(s,x,y,z,t=EYE,dx=0,dy=0,x2=None):
        s.st(-x,y,z,t,-dx,dy);s.st(x if x2 is None else x2,y,z,t,dx,dy);return s
    def cut(s): s.g=[list(r) for r in trim([''.join(r) for r in s.g])];return s
    def put(s,y,x,t):
        """Rows of letters from the cell (row y, column x) of the trimmed picture, as the rulers of look.py show them."""
        for j,q in enumerate(t.split('|')):
            for i,ch in enumerate(q):
                if ch!='.':
                    while y+j>=len(s.g): s.g.append(['.']*len(s.g[0]))
                    while x+i>=len(s.g[0]):
                        for r in s.g: r.append('.')
                    s.g[y+j][x+i]='.' if ch=='_' else ch
        return s
    def swap(s,a,b,box=None):
        for y,r in enumerate(s.g):
            for x,c in enumerate(r):
                if c==a and (box is None or (box[0]<=y<=box[1] and box[2]<=x<=box[3])): r[x]=b
        return s
LAB={}
def lab(c):
    if c not in LAB:
        r=np.array(hx(PAL[c]))/255.;r=np.where(r>.04045,((r+.055)/1.055)**2.4,r/12.92);x=np.array([[.4124,.3576,.1805],[.2126,.7152,.0722],[.0193,.1192,.9505]])@r/np.array([.9505,1,1.089]);f=np.where(x>.008856,np.cbrt(x),7.787*x+16/116);LAB[c]=np.array([116*f[1]-16,500*(f[0]-f[1]),200*(f[1]-f[2])])
    return LAB[c]
def least8(rows):
    """A colour on fewer than 8 cells goes over to the nearest one the picture has (an eye's glint to its lightest)."""
    n=collections.Counter(''.join(rows));n.pop('.',None);big=[c for c in n if n[c]>=8]
    for c in [c for c in n if n[c]<8]:
        t=max(big,key=lambda b:lab(b)[0]) if c=='W' else min(big,key=lambda b:np.linalg.norm(lab(b)-lab(c)));rows=[r.replace(c,t) for r in rows]
    return rows
def model(key):
    f,W,Hh,least,kw=P[key];h=hashlib.sha1((inspect.getsource(f)+open(V+'/vox.py').read()+inspect.getsource(Scene)+repr((W,Hh,kw))).encode()).hexdigest()[:16];c=f'{CACHE}/{key}-{h}.pkl'
    if os.path.exists(c): return pickle.load(open(c,'rb'))
    s=f();r=s.cells(W,Hh,**kw);o=(r,s.last,s.cam());pickle.dump(o,open(c,'wb'));return o
def one(key):
    try:
        r,l,cam=model(key);least=P[key][3];c=Cells(specks(r,least),l,cam)
        if key in HAND: HAND[key](c)
        rows=least8([''.join(q) for q in c.g]);return key,trim(rows),None
    except Exception as e:
        import traceback;return key,None,traceback.format_exc()[-600:]
def main():
    ks=[k for k in (sys.argv[1:] or P) if k in P]
    os.environ['OMP_NUM_THREADS']='1'
    with ProcessPoolExecutor(4) as ex:
        for k,r,e in ex.map(one,ks):
            if e: print(k,'ERROR',e)
            else: save(k,r)
