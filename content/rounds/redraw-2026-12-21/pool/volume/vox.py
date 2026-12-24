"""Volume first: a subject is built of solids (signed distances), lit from the upper left, turned a little to the viewer, and only then laid
out in cells: every cell takes its main material and that material's tone for the light it gets.

Axes: x to the right, y up, z towards the viewer. Units are free: the picture is fitted into the grid. A shape is a function P (n,3) -> distance."""
import numpy as np, json, os, collections, math
from PIL import Image
H=os.path.dirname(os.path.abspath(__file__));PAL=json.load(open(H+'/pal.json'))
hx=lambda h:tuple(int(h[i:i+2],16) for i in(1,3,5))
# ---- shapes -------------------------------------------------------------------------------------------------------------------------------
def ln(v): return np.sqrt((v*v).sum(-1))
def ball(r): return lambda P:ln(P)-r
def ell(a,b,c):
    r=np.array([a,b,c],float)
    def f(P): k0=ln(P/r);k1=ln(P/(r*r));return k0*(k0-1)/np.maximum(k1,1e-6)
    return f
def box(a,b,c,r=.0):
    """Half sizes a, b, c; the corners rounded by r."""
    h=np.array([a,b,c],float)-r
    def f(P): q=np.abs(P)-h;return ln(np.maximum(q,0))+np.minimum(q.max(-1),0)-r
    return f
def cyl(rad,half,r=.0,axis='y'):
    k={'x':0,'y':1,'z':2}[axis];o=[i for i in range(3) if i!=k]
    def f(P): d=np.stack([ln(P[:,o])-rad+r,np.abs(P[:,k])-half+r],-1);return np.minimum(d.max(-1),0)+ln(np.maximum(d,0))-r
    return f
def cone(r0,r1,half,r=.0):
    """A cone frustum along y: radius r0 at -half, r1 at +half (a good approximation of the distance)."""
    s=(r0-r1)/(2*half);k=1/math.sqrt(1+s*s)
    def f(P): R=r0+(r1-r0)*(P[:,1]+half)/(2*half);d=np.stack([(ln(P[:,[0,2]])-np.maximum(R,0)+r)*k,np.abs(P[:,1])-half+r],-1);return np.minimum(d.max(-1),0)+ln(np.maximum(d,0))-r
    return f
def cap(a,b,r,r2=None):
    """A capsule from point a to point b, radius r at a and r2 at b."""
    a=np.array(a,float);b=np.array(b,float);r2=r if r2 is None else r2
    def f(P): d=b-a;t=np.clip(((P-a)@d)/(d@d),0,1);return ln(P-a-t[:,None]*d)-(r+(r2-r)*t)
    return f
def tube(pts,r,r2=None,n=24):
    """A smooth tube through the points (Catmull-Rom), its radius going from r to r2."""
    p=[np.array(q,float) for q in pts];p=[2*p[0]-p[1]]+p+[2*p[-1]-p[-2]];c=[]
    m=max(2,n//(len(p)-3))
    for i in range(1,len(p)-2):
        for t in np.linspace(0,1,m,endpoint=False): c.append(.5*((2*p[i])+(p[i+1]-p[i-1])*t+(2*p[i-1]-5*p[i]+4*p[i+1]-p[i+2])*t*t+(3*p[i]-p[i-1]-3*p[i+1]+p[i+2])*t**3))
    c.append(p[-2]);r2=r if r2 is None else r2;k=len(c)-1
    s=[cap(c[i],c[i+1],r+(r2-r)*i/k,r+(r2-r)*(i+1)/k) for i in range(k)]
    return lambda P:np.min([g(P) for g in s],0)
def torus(R,r,axis='z'):
    k={'x':0,'y':1,'z':2}[axis];o=[i for i in range(3) if i!=k]
    return lambda P:np.hypot(ln(P[:,o])-R,P[:,k])-r
def plate(poly,half,r=.0):
    """A flat polygon in x, y, `half` thick each way along z, its edge rounded by r."""
    v=np.array(poly,float)
    def f(P):
        p=P[:,:2];d=np.full(len(p),1e9);s=np.ones(len(p));j=len(v)-1
        for i in range(len(v)):
            e=v[j]-v[i];w=p-v[i];b=w-e*np.clip((w@e)/(e@e),0,1)[:,None];d=np.minimum(d,(b*b).sum(-1))
            c=np.stack([p[:,1]>=v[i,1],p[:,1]<v[j,1],e[0]*w[:,1]>e[1]*w[:,0]]);s=np.where(c.all(0)|(~c).all(0),-s,s);j=i
        d=s*np.sqrt(d)+r;q=np.stack([d,np.abs(P[:,2])-half+r],-1);return np.minimum(q.max(-1),0)+ln(np.maximum(q,0))-r
    return f
def turned(prof,r=.0):
    """A body turned round y from its profile [(radius, y), ...] from the bottom to the top."""
    p=[(0,prof[0][1])]+list(prof)+[(0,prof[-1][1])];g=plate(p+[(-a,b) for a,b in reversed(p[1:-1])],1e3,r)
    return lambda P:g(np.stack([ln(P[:,[0,2]]),P[:,1],np.zeros(len(P))],-1))
# ---- putting together ---------------------------------------------------------------------------------------------------------------------
def rot(rx=0,ry=0,rz=0):
    a,b,c=(math.radians(v) for v in(rx,ry,rz));X=np.array([[1,0,0],[0,math.cos(a),-math.sin(a)],[0,math.sin(a),math.cos(a)]]);Y=np.array([[math.cos(b),0,math.sin(b)],[0,1,0],[-math.sin(b),0,math.cos(b)]])
    Z=np.array([[math.cos(c),-math.sin(c),0],[math.sin(c),math.cos(c),0],[0,0,1]]);return Z@Y@X
def at(f,x=0,y=0,z=0,rx=0,ry=0,rz=0,s=1.):
    """Shape f turned (degrees: rx, then ry, then rz), scaled by s and moved to x, y, z."""
    M=rot(rx,ry,rz);o=np.array([x,y,z],float);return lambda P:f(((P-o)@M)/s)*s
def local(x=0,y=0,z=0,rx=0,ry=0,rz=0,s=1.):
    """World points into a part's own axes: for a pattern that must follow a part placed with at()."""
    M=rot(rx,ry,rz);o=np.array([x,y,z],float);return lambda P:((P-o)@M)/s
def melt(k,*fs):
    """Shapes flowing into one another with a fillet of about k."""
    def f(P):
        d=fs[0](P)
        for g in fs[1:]: e=g(P);h=np.maximum(k-np.abs(d-e),0)/k;d=np.minimum(d,e)-h*h*k/4
        return d
    return f
def join(*fs): return lambda P:np.min([g(P) for g in fs],0)
def cut(f,*gs): return lambda P:np.max([f(P)]+[-g(P) for g in gs],0)
def both(*fs): return lambda P:np.max([g(P) for g in fs],0)
def mirror(f): return lambda P:f(np.stack([np.abs(P[:,0]),P[:,1],P[:,2]],-1))
class Mat:
    """ramp: palette letters from the darkest to the lightest; share: which part of the material's cells each tone takes, darkest first (the
    default leaves about 60 % to the body tone and a tenth to the light); at: instead, the light (0..1) at which each next tone begins; line: the outline's letter;
    gloss: how much of a round highlight takes the lightest tone (0 none, .1 small, .3 big); up: brighter by this; pattern: P -> array of indices into `subs`
    (-1 keeps this material), so that stripes, seeds and spots follow the surface; small: a thin detail which wins a cell from a third of it."""
    def __init__(s,ramp,share=None,at=None,line=None,gloss=0,up=0.,pattern=None,subs=(),small=False):
        n=len(ramp);s.ramp=ramp;s.fixed=at is not None;s.share=share or {1:(1,),2:(.36,.64),3:(.27,.61,.12),4:(.18,.27,.45,.10)}[n];s.at=list(at) if at else [(.34+.36*i/max(1,n-2)) if n>2 else .42 for i in range(n-1)];s.line=line or ramp[0];s.gloss=gloss;s.up=up;s.pattern=pattern;s.subs=list(subs);s.small=small
class Scene:
    def __init__(s,yaw=-28,pitch=16): s.parts=[];s.yaw=yaw;s.pitch=pitch;s.light=np.array([-.55,.72,.62]);s.light/=ln(s.light)
    def add(s,f,mat,shadow=True): s.parts.append((f,mat,shadow));s.b=None;return s
    def bounds(s,lo=-6.6,hi=6.6,n=34):
        """A ball round every part, so that a part far away is not worked out for a point."""
        g=np.linspace(lo,hi,n);G=np.stack(np.meshgrid(g,g,g),-1).reshape(-1,3);st=(hi-lo)/(n-1);s.b=[]
        for f,_,_ in s.parts:
            q=G[f(G)<st]
            if not len(q): s.b.append((np.zeros(3),1e3));continue
            c=(q.min(0)+q.max(0))/2;s.b.append((c,float(ln(q-c).max())+st*.4))
    def each(s,P):
        if s.b is None: s.bounds()
        d=np.full(len(P),1e9);w=np.zeros(len(P),int);L=[ln(P-c)-r for c,r in s.b];o=sorted(range(len(L)),key=lambda j:float(L[j].mean()))
        for j in o:
            i=np.nonzero(L[j]<d)[0]
            if not len(i): continue
            v=s.parts[j][0](P[i] if len(i)<len(P) else P);k=v<d[i];d[i[k]]=v[k];w[i[k]]=j
        return d,w
    def d(s,P): return s.each(P)[0]
    def who(s,P): return s.each(P)[1]
    def cam(s): return rot(rx=s.pitch)@rot(ry=s.yaw)          # world -> view
    def shoot(s,U,V,far=30.,steps=90):
        M=s.cam();n=len(U);o=np.stack([U,V,np.full(n,far/2)],-1)@M;D=np.array([0,0,-1.])@M;t=np.zeros(n);live=np.ones(n,bool)
        for _ in range(steps):
            i=np.nonzero(live)[0]
            if not len(i): break
            d=s.d(o[i]+t[i,None]*D);t[i]+=d*.9;live[i]=(d>.002)&(t[i]<far)
        P=o+t[:,None]*D;hit=(t<far)&(np.abs(s.d(P))<.02);return P,t,hit
    def light_at(s,P):
        e=.004;N=np.stack([s.d(P+np.eye(3)[k]*e)-s.d(P-np.eye(3)[k]*e) for k in range(3)],-1);N/=np.maximum(ln(N),1e-9)[:,None]
        M=s.cam();L=s.light@M;V=np.array([0,0,1.])@M;up=np.array([0,1.,0])
        lam=np.clip(N@L,-1,1);ao=np.ones(len(P));size=s.size
        for k in(.02,.05,.1): ao-=(k*size-np.minimum(s.d(P+N*k*size),k*size))/(k*size)*.22
        sh=np.ones(len(P));t=np.full(len(P),.03*size)
        for _ in range(26): h=s.d(P+N*.01*size+t[:,None]*L);sh=np.minimum(sh,np.clip(9*h/t,0,1));t+=np.clip(h,.015*size,.12*size)
        wrap=np.clip(lam*.62+.38,0,1);v=.12+.70*wrap*(.45+.55*sh)+.20*np.clip(N@up*.5+.5,0,1);v*=np.clip(ao,.25,1)*.45+.55
        hv=L+V;hv/=ln(hv);return np.clip(v,0,1),np.clip(N@hv,0,1)*(sh>.5),N
    def fit(s,W,Hh,lo=-6,hi=6,n=90):
        g=np.linspace(lo,hi,n);U,V=np.meshgrid(g,g);s.size=1.;_,_,h=s.shoot(U.ravel(),V.ravel(),steps=60);h=h.reshape(n,n);x=g[h.any(0)];y=g[h.any(1)];q=(hi-lo)/n
        a,b,c,d=x[0]-q/2,x[-1]+q/2,y[0]-q/2,y[-1]+q/2;s.size=max(b-a,d-c);k=min(W/(b-a),Hh/(d-c));return (a+b)/2,(c+d)/2,k
    def cells(s,W=40,Hh=40,ss=4,line=True,inner=True,smooth=True,edge=.045):
        """The picture's rows: W x Hh cells for the subject itself (its outline goes one cell round it)."""
        cx,cy,k=s.fit(W,Hh);w,h=W+4,Hh+4;m=ss*ss
        gx=((np.arange(w*ss)+.5)/ss-w/2)/k+cx;gy=cy-((np.arange(h*ss)+.5)/ss-h/2)/k;U,V=np.meshgrid(gx,gy)
        P,t,hit=s.shoot(U.ravel(),V.ravel());v=np.zeros(len(t));sp=np.zeros(len(t));id_=np.full(len(t),-1);mats=[]
        def idx(q):
            if q not in mats: mats.append(q)
            return mats.index(q)
        i=np.nonzero(hit)[0];v[i],sp[i],_=s.light_at(P[i]);own=s.who(P[i])
        for j,(f,q,_) in enumerate(s.parts):
            r=i[own==j]
            if not len(r): continue
            id_[r]=idx(q)
            if q.pattern is not None:
                z=q.pattern(P[r])
                for a,sub in enumerate(q.subs): id_[r[z==a]]=idx(sub)
        B=lambda a:a.reshape(h,ss,w,ss).transpose(0,2,1,3).reshape(h,w,m)
        I,V2,S2,T=B(id_),B(v),B(sp),B(t);g=np.full((h,w),-1);tone=np.zeros((h,w),int);dep=np.full((h,w),99.);lit=np.zeros((h,w));spc=np.zeros((h,w))
        for y in range(h):
            for x in range(w):
                c=collections.Counter(I[y,x][I[y,x]>=0].tolist())
                if sum(c.values())<m*.5: continue
                b=max(c,key=lambda z:c[z]*(1.9 if mats[z].small else 1));g[y,x]=b;o=I[y,x]==b;lit[y,x]=V2[y,x][o].mean()+mats[b].up;dep[y,x]=T[y,x][o].mean();spc[y,x]=S2[y,x][o].mean()
        for b,q in enumerate(mats):
            o=g==b
            if not o.any() or len(q.ramp)<2: continue
            lims=q.at if q.fixed else [np.quantile(lit[o],min(1,c)) for c in np.cumsum(q.share)[:-1]]
            tone[o]=sum((lit[o]>=a).astype(int) for a in lims)
            if q.gloss: tone[o&(spc>1-q.gloss*.12)]=len(q.ramp)-1
        if smooth:
            for _ in range(3):
                n2=tone.copy()
                for y in range(1,h-1):
                    for x in range(1,w-1):
                        if g[y,x]<0 or mats[g[y,x]].small: continue
                        nb=[tone[y+b,x+a] for a,b in((1,0),(-1,0),(0,1),(0,-1),(1,1),(-1,-1),(1,-1),(-1,1)) if g[y+b,x+a]==g[y,x]]
                        if len(nb)>=4:
                            z,cn=collections.Counter(nb).most_common(1)[0]
                            if nb.count(tone[y,x])<=2 and cn>=4: n2[y,x]=z
                tone=n2
        R=[['.' if g[y,x]<0 else mats[g[y,x]].ramp[tone[y,x]] for x in range(w)] for y in range(h)]
        if inner:                                                        # a part in front leaves a dark edge on what lies behind it
            lim=edge*s.size
            for y in range(h):
                for x in range(w):
                    if g[y,x]<0: continue
                    if any(g[y+b,x+a]>=0 and dep[y,x]-dep[y+b,x+a]>lim for a,b in((1,0),(-1,0),(0,1),(0,-1)) if 0<=x+a<w and 0<=y+b<h): R[y][x]=mats[g[y,x]].line
        if line:
            for y in range(h):
                for x in range(w):
                    if g[y,x]>=0: continue
                    nb=[g[y+b,x+a] for a,b in((0,1),(-1,0),(1,0),(0,-1)) if 0<=x+a<w and 0<=y+b<h and g[y+b,x+a]>=0]
                    if nb: R[y][x]=mats[nb[0]].line
        s.last=dict(cx=cx,cy=cy,k=k,w=w,h=h);return [''.join(r) for r in R]
    def cell(s,x,y,z):
        """The cell (column, row) of the untrimmed rows where a world point stands, to add an eye or a glint by hand."""
        p=s.cam()@np.array([x,y,z],float);l=s.last;return int((p[0]-l['cx'])*l['k']+l['w']/2),int(l['h']/2-(p[1]-l['cy'])*l['k'])
    def hi(s,out,px=210):
        """A smooth picture of the model, to check the form itself."""
        cx,cy,k=s.fit(px-20,px-20);g=(np.arange(px)+.5-px/2)/k;U,V=np.meshgrid(g+cx,cy-g);P,t,h=s.shoot(U.ravel(),V.ravel());im=np.full((px*px,3),(221,212,196),float);i=np.nonzero(h)[0];v,sp,_=s.light_at(P[i]);own=s.who(P[i])
        for j,(f,q,_) in enumerate(s.parts):
            r=np.nonzero(own==j)[0]
            if not len(r): continue
            qs=[q]*1;z=q.pattern(P[i[r]]) if q.pattern is not None else np.full(len(r),-1)
            for a,m in [(-1,q)]+list(enumerate(q.subs)):
                w=r[z==a]
                if len(w): c=np.array([hx(PAL[l]) for l in m.ramp],float);l=np.clip(v[w]+m.up,0,1)*(len(c)-1);b=np.minimum(l.astype(int),max(0,len(c)-2));f2=(l-b)[:,None];im[i[w]]=c[b]*(1-f2)+c[np.minimum(b+1,len(c)-1)]*f2
        Image.fromarray(im.clip(0,255).astype(np.uint8).reshape(px,px,3)).resize((2*px,2*px),0).save(out)
def trim(rows):
    r=list(rows)
    while set(r[0])=={'.'}: r.pop(0)
    while set(r[-1])=={'.'}: r.pop()
    a=min(len(q)-len(q.lstrip('.')) for q in r);b=max(len(q.rstrip('.')) for q in r);return [q[a:b] for q in r]
def specks(rows,least=3,keep=''):
    """Folds a patch of fewer than `least` cells into its commonest neighbour (letters in `keep` stay)."""
    g=[list(r) for r in rows];h,w=len(g),len(g[0]);seen=set()
    for y in range(h):
        for x in range(w):
            if (x,y) in seen or g[y][x]=='.': continue
            c=g[y][x];q=[(x,y)];k=[];seen.add((x,y))
            while q:
                a,b=q.pop();k.append((a,b))
                for u,v in((a+1,b),(a-1,b),(a,b+1),(a,b-1)):
                    if 0<=u<w and 0<=v<h and (u,v) not in seen and g[v][u]==c: seen.add((u,v));q.append((u,v))
            if len(k)<least and c not in keep:
                nb=collections.Counter(g[v][u] for a,b in k for u,v in((a+1,b),(a-1,b),(a,b+1),(a,b-1)) if 0<=u<w and 0<=v<h and g[v][u] not in('.',c))
                if nb:
                    for a,b in k: g[b][a]=nb.most_common(1)[0][0]
    return [''.join(r) for r in g]
def save(key,rows):
    """Writes vol/<key>.json (one empty cell round the picture) and prints its counts."""
    r=trim(rows);w=len(r[0]);r=['.'*(w+2)]+['.'+q+'.' for q in r]+['.'*(w+2)];c=collections.Counter(''.join(r));c.pop('.')
    json.dump(dict(rows=r),open(f'{H}/pics/{key}.json','w'));few={k:v for k,v in c.items() if v<6}
    print(key,f'{len(r[0])}x{len(r)} cells {sum(c.values())} colours {len(c)}',dict(c.most_common()),'| FEW '+str(few) if few else '','| TOO BIG' if len(r)>44 or len(r[0])>44 else '','| TOO MANY COLOURS' if len(c)>11 else '');return r
def run(key,scene,W=39,Hh=39,art=None,hi=True,**kw):
    """The end of a picture's script. `python3 P0906.py base` prints the model's cells as rows of letters (with a ruler) and writes pics/<key>-base.json;
    `hi` writes pics/<key>-hi.png, the smooth model; with neither, the finished rows (`art`, a text of rows you retouched) are saved, or the base while art is None."""
    import sys
    a=sys.argv[1:]
    if 'hi' in a: scene.hi(f'{H}/pics/{key}-hi.png');print('hi')
    if 'base' in a or (art is None and 'hi' not in a):
        r=trim(specks(scene.cells(W,Hh,**kw)));w=len(r[0]);print('   '+''.join(str(i//10) if i%10==0 else ' ' for i in range(w)));print('   '+''.join(str(i%10) for i in range(w)))
        for i,q in enumerate(r): print(f'{i:2d} '+q)
        json.dump(dict(rows=r),open(f'{H}/pics/{key}-base.json','w'))
        if art is None: save(key,r)
    if art is not None and 'base' not in a and 'hi' not in a:
        r=[q.split()[-1] for q in art.strip().splitlines()];bad=[(i,len(q)) for i,q in enumerate(r) if len(q)!=len(r[0])]
        if bad: print('ROWS OF UNEQUAL LENGTH (row, length), the first is',len(r[0]),bad);return
        save(key,r)
