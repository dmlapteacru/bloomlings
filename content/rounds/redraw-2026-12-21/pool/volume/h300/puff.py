"""The third hundred (../hundred3.json): pictures laid out straight in cells. A part is a flat shape in cell units (x to the right, y down) which is puffed up
like a cushion, lit from the upper left and cut into clean tones; a later part lies in front and draws its one-cell line on what is behind it. So a whole
composition (a framed portrait, a wave, a tower) is placed to the cell and mirrored exactly, with the volume of ../STYLE.md.

    @pic(1424,41,41)                 the canvas, at most 42 x 42; an odd width has a middle column; k=.8 draws the whole composition smaller, its hand stamps in their own size
    def _(a): a.o(20.5,12,9,8,'XW') ...
`python3 h300/a1.py [1424 ...]` builds them into ../pics/P####.json; `python3 h100/look.py out.png 3 P1424 ...` shows them."""
import sys,os,math,collections,traceback
import numpy as np
V=os.path.dirname(os.path.dirname(os.path.abspath(__file__)));sys.path[:0]=[V,V+'/h100']
from kit import least8,specks,EYE,BIG,EYE3,EYEW,EYE2,BOLT,BOW
from vox import save,trim
SS=4;L=np.array([-.55,-.72,.62]);L=L/np.linalg.norm(L);P={}
SH={1:(1,),2:(.3,.7),3:(.25,.6,.15),4:(.18,.27,.42,.13)}
def pic(n,W=41,H=41,least=3,k=1.):
    def d(f): P[n]=(f,W,H,least,k);return f
    return d
def smooth(pts,k,closed=True):
    p=[np.array(q,float) for q in pts];n=len(p);c=[]
    if k<2 or n<3: return p
    r=range(n) if closed else range(n-1);g=lambda i:p[i%n] if closed else (p[i] if 0<=i<n else 2*p[0]-p[1] if i<0 else 2*p[-1]-p[-2])
    for i in r:
        a,b,d,e=g(i-1),g(i),g(i+1),g(i+2)
        for t in np.linspace(0,1,k,endpoint=False): c.append(.5*(2*b+(d-a)*t+(2*a-5*b+4*d-e)*t*t+(3*b-a-3*d+e)*t**3))
    return c if closed else c+[p[-1]]
class Art:
    def __init__(s,W,H,k=1.): s.W,s.H,s.k=W,H,k;s.g=np.full((H,W),'.');s.Y,s.X=(np.mgrid[0:H*SS,0:W*SS]+.5)/SS/k;s.kept=np.zeros((H,W),bool)
    # ---- shapes: true where the shape is, on the fine grid
    def ell(s,cx,cy,rx,ry,rot=0):
        t=math.radians(rot);x=s.X-cx;y=s.Y-cy;u=x*math.cos(t)+y*math.sin(t);v=-x*math.sin(t)+y*math.cos(t);return (u/rx)**2+(v/ry)**2<=1
    def poly(s,pts,sm=6):
        p=smooth(pts,sm);m=np.zeros(s.X.shape,bool);j=len(p)-1
        for i in range(len(p)):
            a,b=p[i],p[j]
            if a[1]!=b[1]: m^=((a[1]>s.Y)!=(b[1]>s.Y))&(s.X<(b[0]-a[0])*(s.Y-a[1])/(b[1]-a[1])+a[0])
            j=i
        return m
    def line(s,pts,w,w2=None,sm=6):
        p=smooth(pts,sm,False);m=np.zeros(s.X.shape,bool);n=len(p)-1;w2=w if w2 is None else w2
        for i,(a,b) in enumerate(zip(p,p[1:])):
            d=b-a;t=np.clip(((s.X-a[0])*d[0]+(s.Y-a[1])*d[1])/max(1e-9,d@d),0,1);m|=np.hypot(s.X-a[0]-t*d[0],s.Y-a[1]-t*d[1])<=(w+(w2-w)*(i+t)/n)/2
        return m
    def rect(s,x0,y0,x1,y1,r=1.):
        cx,cy,hx,hy=(x0+x1)/2,(y0+y1)/2,(x1-x0)/2,(y1-y0)/2;r=min(r,hx,hy);qx=np.abs(s.X-cx)-hx+r;qy=np.abs(s.Y-cy)-hy+r
        return np.hypot(np.maximum(qx,0),np.maximum(qy,0))+np.minimum(np.maximum(qx,qy),0)<=r
    def ring(s,cx,cy,r1,r2,k=1.): return s.ell(cx,cy,r1,r1*k)&~s.ell(cx,cy,r2,r2*k)
    def star(s,cx,cy,r,k=.46,n=5,rot=0): return s.poly([(cx+(r if i%2==0 else r*k)*math.sin(i*math.pi/n+math.radians(rot)),cy-(r if i%2==0 else r*k)*math.cos(i*math.pi/n+math.radians(rot))) for i in range(2*n)],0)
    def heart(s,cx,cy,r): return s.ell(cx-r*.48,cy-r*.25,r*.56,r*.56)|s.ell(cx+r*.48,cy-r*.25,r*.56,r*.56)|s.poly([(cx-r*1.0,cy-r*.05),(cx+r*1.0,cy-r*.05),(cx,cy+r*1.05)],0)
    def flip(s,m): return m[:,::-1]                     # about the canvas' own middle
    # ---- putting a part down
    def cells(s,m): return m.reshape(s.H,SS,s.W,SS).mean((1,3))>=.5
    def add(s,m,ramp,line='E',sh=None,on=None,puff=99.,sym=False,under=False,out=None):
        """m: the shape; ramp: letters, darkest first; line: its outline (None: none); on: only on these cells; puff: how deep the rounding goes, in cells (small: a flat
        top with round edges); sym: the mirrored one too; under: only where nothing is yet; out: the line only on this kind of cell ('.': only the silhouette)."""
        if sym: m=m|s.flip(m)
        c=s.cells(m)
        if on is not None: c=c&on
        if under: c=c&(s.g=='.')
        if not c.any(): return c
        if len(ramp)>1:
            pad=np.pad(m,1);e=pad[1:-1,1:-1]&~(pad[:-2,1:-1]&pad[2:,1:-1]&pad[1:-1,:-2]&pad[1:-1,2:]);ey,ex=np.nonzero(e);iy,ix=np.nonzero(m);d=np.zeros(m.shape)
            for k in range(0,len(iy),4000): a,b=iy[k:k+4000],ix[k:k+4000];d[a,b]=np.sqrt(((a[:,None]-ey)**2+(b[:,None]-ex)**2).min(1))/SS
            R=max(1.,min(puff,d.max()));q=np.minimum(d,R)/R;h=np.sqrt(np.maximum(0,1-(1-q)**2))*R
            for _ in range(2): h=(h+np.roll(h,1,0)+np.roll(h,-1,0)+np.roll(h,1,1)+np.roll(h,-1,1))/5
            gy,gx=np.gradient(h,1/SS);n=np.sqrt(gx*gx+gy*gy+1);v=(-gx*L[0]-gy*L[1]+L[2])/n;w=np.where(m,v,0).reshape(s.H,SS,s.W,SS).sum((1,3))/np.maximum(1,m.reshape(s.H,SS,s.W,SS).sum((1,3)))
            yy,xx=np.nonzero(c);w=w-.004*(np.arange(s.W)[None]+1.3*np.arange(s.H)[:,None]);z=sh or SH[len(ramp)];t=np.zeros(c.shape,int)
            for f in np.cumsum(z)[:-1]: t+=(w>=np.quantile(w[c],min(1,f)))
            for _ in range(3):
                t2=t.copy()
                for y,x in zip(yy,xx):
                    nb=[t[y+j,x+i] for i,j in((1,0),(-1,0),(0,1),(0,-1),(1,1),(-1,-1),(1,-1),(-1,1)) if 0<=y+j<s.H and 0<=x+i<s.W and c[y+j,x+i]]
                    if len(nb)>=4:
                        b,k=collections.Counter(nb).most_common(1)[0]
                        if nb.count(t[y,x])<=2 and k>=4: t2[y,x]=b
                t=t2
            s.g[c]=np.array(list(ramp))[np.minimum(t[c],len(ramp)-1)]
        else: s.g[c]=ramp
        s.kept&=~c
        if line: s.rim(c,line,out,under)
        return c
    def rim(s,c,ch,only=None,under=False):
        p=np.pad(c,1);o=(p[:-2,1:-1]|p[2:,1:-1]|p[1:-1,:-2]|p[1:-1,2:])&~c
        if only is not None: o&=np.isin(s.g,list(only))
        if under: o&=s.g=='.'
        s.g[o]=ch;return o
    def o(s,cx,cy,rx,ry,ramp,rot=0,**k): return s.add(s.ell(cx,cy,rx,ry,rot),ramp,**k)
    def p(s,pts,ramp,sm=6,**k): return s.add(s.poly(pts,sm),ramp,**k)
    def l(s,pts,w,ramp,w2=None,sm=6,**k): return s.add(s.line(pts,w,w2,sm),ramp,**k)
    def r(s,x0,y0,x1,y1,ramp,rad=1.,**k): return s.add(s.rect(x0,y0,x1,y1,rad),ramp,**k)
    # ---- by hand: '.' leaves a cell as it is, '_' empties it
    def s(s,x,y,t):
        r=t.split('|')
        if s.k!=1: n=max(map(len,r));x=int(math.floor((x+n/2)*s.k-n/2+.5));y=int(math.floor((y+len(r)/2)*s.k-len(r)/2+.5))
        for j,q in enumerate(r):
            for i,ch in enumerate(q):
                if ch!='.' and 0<=y+j<s.H and 0<=x+i<s.W: s.g[y+j,x+i]='.' if ch=='_' else ch;s.kept[y+j,x+i]=True
        return s
    def m(s,y,t,x=None):
        """A stamp of odd width with its middle on the middle column (or on column x)."""
        n=max(map(len,t.split('|')));x=int(s.W/s.k/2) if x is None else x;return s.s(x-n//2,y,t)
    def d(s,dx,y,t,flip=False,x=None):
        """The stamp on both sides of the middle column (or column x): its inner edge dx cells away from it; as written on the right, mirrored on the left when flip."""
        r=t.split('|');n=max(map(len,r));r=[q.ljust(n,'.') for q in r];x=int(s.W/s.k/2) if x is None else x;s.s(x+dx,y,'|'.join(r));return s.s(x-dx-n+1,y,'|'.join(q[::-1] for q in r) if flip else '|'.join(r))
    def back(s,f):
        """The background: f(x, y) -> a letter, wherever nothing is yet."""
        for y in range(s.H):
            for x in range(s.W):
                if s.g[y,x]=='.': s.g[y,x]=f(x,y)
        return s
    def frame(s,ramp='EAYOE',x0=0,y0=0,x1=None,y1=None,corner=None):
        """A picture frame, laid last over the edges: one ring a letter from the outside in, the light falling from the upper left; what is outside it is emptied."""
        x1=s.W-1 if x1 is None else x1;y1=s.H-1 if y1 is None else y1
        for y in range(s.H):
            for x in range(s.W):
                k=min(x-x0,x1-x,y-y0,y1-y)
                if k<0: s.g[y,x]='.'
                elif k<len(ramp): s.g[y,x]=ramp[k]
        if corner:
            for cx in(x0+2,x1-2):
                for cy in(y0+2,y1-2): s.g[cy-1:cy+2,cx-1:cx+2]=corner
        return s
    def base(s,top=True):
        """Closes what the canvas cuts off: an outline along its edges, so that no colour stands open there."""
        for q in(((0,slice(None)),) if top else ())+((-1,slice(None)),(slice(None),0),(slice(None),-1)): e=s.g[q];e[e!='.']='E';s.g[q]=e
        return s
    def swap(s,a,b,x0=0,y0=0,x1=99,y1=99): q=s.g[y0:y1+1,x0:x1+1];q[q==a]=b;return s
    def on(s,l): return np.isin(s.g,list(l))
def main():
    ks=[int(k.strip('P')) for k in sys.argv[1:]] or list(P)
    for k in ks:
        if k not in P: continue
        f,W,H,least,z=P[k]
        try: a=Art(W,H,z);f(a);g=np.array([list(r) for r in specks([''.join(r) for r in a.g],least)]);g[a.kept]=a.g[a.kept];save(f'P{k}',trim(least8([''.join(r) for r in g])))
        except Exception: print(k,'ERROR',traceback.format_exc()[-500:])
