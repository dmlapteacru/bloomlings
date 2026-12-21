import sys
from lib import *
import heapq
def lab(h):
    r=np.array(hx(h))/255.; r=np.where(r<=.04045,r/12.92,((r+.055)/1.055)**2.4)
    M=np.array([[.4124,.3576,.1805],[.2126,.7152,.0722],[.0193,.1192,.9505]]); x=M@r/np.array([.9505,1,1.089])
    f=np.where(x>.008856,np.cbrt(x),7.787*x+16/116); return np.array([116*f[1]-16,500*(f[0]-f[1]),200*(f[1]-f[2])])
def de00(h1,h2):
    import math
    L1,a1,b1=lab(h1);L2,a2,b2=lab(h2);C1=math.hypot(a1,b1);C2=math.hypot(a2,b2);Cm=(C1+C2)/2
    G=.5*(1-math.sqrt(Cm**7/(Cm**7+25**7)));a1p=(1+G)*a1;a2p=(1+G)*a2;C1p=math.hypot(a1p,b1);C2p=math.hypot(a2p,b2)
    h1p=math.degrees(math.atan2(b1,a1p))%360;h2p=math.degrees(math.atan2(b2,a2p))%360
    dL=L2-L1;dC=C2p-C1p;dh=0 if C1p*C2p==0 else (h2p-h1p+180)%360-180
    dH=2*math.sqrt(C1p*C2p)*math.sin(math.radians(dh/2));Lm=(L1+L2)/2;Cpm=(C1p+C2p)/2
    hm=h1p+h2p if C1p*C2p==0 else ((h1p+h2p)/2 if abs(h1p-h2p)<=180 else (h1p+h2p+360)/2 if h1p+h2p<360 else (h1p+h2p-360)/2)
    T=1-.17*math.cos(math.radians(hm-30))+.24*math.cos(math.radians(2*hm))+.32*math.cos(math.radians(3*hm+6))-.2*math.cos(math.radians(4*hm-63))
    Rt=-2*math.sqrt(Cpm**7/(Cpm**7+25**7))*math.sin(math.radians(60*math.exp(-((hm-275)/25)**2)))
    Sl=1+.015*(Lm-50)**2/math.sqrt(20+(Lm-50)**2);Sc=1+.045*Cpm;Sh=1+.015*Cpm*T
    return math.sqrt((dL/Sl)**2+(dC/Sc)**2+(dH/Sh)**2+Rt*(dC/Sc)*(dH/Sh))
def comps(g):
    h,w=len(g),len(g[0]); id_=[[-1]*w for _ in range(h)]; cs=[]
    for y in range(h):
        for x in range(w):
            if id_[y][x]>=0: continue
            k=len(cs);c=g[y][x];id_[y][x]=k;q=[(x,y)];cells=[]
            while q:
                a,b=q.pop();cells.append((a,b))
                for u,v in((a+1,b),(a-1,b),(a,b+1),(a,b-1)):
                    if 0<=u<w and 0<=v<h and id_[v][u]<0 and g[v][u]==c: id_[v][u]=k;q.append((u,v))
            cs.append((c,cells))
    return cs,id_
def clean(rows,pal,lam,keep=()):
    """Folds a patch into the neighbour it costs least to recolour to: ΔE × cells against λ × the border it saves."""
    g=[list(r) for r in rows];h,w=len(g),len(g[0]);D={}
    def d(a,b):
        if (a,b) not in D:
            e=de00(pal[a],pal[b]);D[a,b]=D[b,a]=e if e<24 else e+(e-24)*1.6  # near shades fold easily, contrasting details stay
        return D[a,b]
    for step in (lam*.4,lam*.7,lam):
      for _ in range(40):
        cs,id_=comps(g);best=[]
        for c,cells in cs:
            if len(cells)>60: continue
            nb={}
            for a,b in cells:
                for u,v in((a+1,b),(a-1,b),(a,b+1),(a,b-1)):
                    if 0<=u<w and 0<=v<h and g[v][u]!=c: nb[g[v][u]]=nb.get(g[v][u],0)+1
            if not nb: continue
            t=min(nb,key=lambda z:d(c,z)*len(cells)-step*nb[z]);cost=d(c,t)*len(cells)-step*nb[t]
            if cost<0: best.append((cost,len(cells),cells,t))
        if not best: break
        best.sort(key=lambda z:z[1]);done=set()
        for cost,n,cells,t in best:
            if any((a,b) in done for a,b in cells): continue
            for a,b in cells:
                g[b][a]=t
                for u in(-1,0,1):
                    for v in(-1,0,1): done.add((a+u,b+v))
    return [''.join(r) for r in g]
def stats(rows):
    cs,_=comps(rows); n=len(rows)*len(rows[0]); return len(cs),sum(len(c) for _,c in cs if len(c)<=2)/n
