import sys; sys.path.insert(0,'/home/user/bloomlings/content/rounds/redraw-2026-12-21')
import numpy as np, json
from clean import de00, lab, PAL
# vectorised de2000
def de(L1,L2):
    l1,a1,b1=L1[...,0],L1[...,1],L1[...,2]; l2,a2,b2=L2[...,0],L2[...,1],L2[...,2]
    C=(np.hypot(a1,b1)+np.hypot(a2,b2))/2; G=.5*(1-np.sqrt(C**7/(C**7+25**7)))
    a1=a1*(1+G);a2=a2*(1+G);C1=np.hypot(a1,b1);C2=np.hypot(a2,b2);h1=np.degrees(np.arctan2(b1,a1))%360;h2=np.degrees(np.arctan2(b2,a2))%360
    dh=(h2-h1+180)%360-180;dH=2*np.sqrt(C1*C2)*np.sin(np.radians(dh/2));Lm=(l1+l2)/2;Cm=(C1+C2)/2
    s=h1+h2;hm=np.where(abs(h1-h2)<=180,s/2,np.where(s<360,(s+360)/2,(s-360)/2))
    T=1-.17*np.cos(np.radians(hm-30))+.24*np.cos(np.radians(2*hm))+.32*np.cos(np.radians(3*hm+6))-.2*np.cos(np.radians(4*hm-63))
    R=-2*np.sqrt(Cm**7/(Cm**7+25**7))*np.sin(np.radians(60*np.exp(-((hm-275)/25)**2)))
    Sl=1+.015*(Lm-50)**2/np.sqrt(20+(Lm-50)**2);Sc=1+.045*Cm;Sh=1+.015*Cm*T
    x=(l2-l1)/Sl;y=(C2-C1)/Sc;z=dH/Sh; return np.sqrt(np.maximum(0,x*x+y*y+z*z+R*y*z))
def rgb2lab(r):
    r=np.clip(r,0,1); r=np.where(r<=.04045,r/12.92,((r+.055)/1.055)**2.4)
    M=np.array([[.4124,.3576,.1805],[.2126,.7152,.0722],[.0193,.1192,.9505]]); x=r@M.T/np.array([.9505,1,1.089]); f=np.where(x>.008856,np.cbrt(np.maximum(x,1e-9)),7.787*x+16/116)
    return np.stack([116*f[...,1]-16,500*(f[...,0]-f[...,1]),200*(f[...,1]-f[...,2])],-1)
def tune(hexes,drift,iters=60000,seed=0,w=None):
    rng=np.random.default_rng(seed);O=np.array([[int(h[i:i+2],16) for i in(1,3,5)] for h in hexes])/255.;X=O.copy();LO=rgb2lab(O);L=LO.copy();n=len(X)
    D=de(L[:,None],L[None]); D[np.arange(n),np.arange(n)]=99
    def sc(D): 
        m=np.sort(D.min(1)); return m[0]+.15*m[:8].mean()
    s=sc(D)
    for it in range(iters):
        i=int(rng.choice(np.argsort(D.min(1))[:6])) if rng.random()<.8 else int(rng.integers(n)); x=np.clip(X[i]+rng.normal(0,.035*(1-it/iters)+.006,3),0,1); l=rgb2lab(x)
        if de(l,LO[i])>drift: continue
        d=de(l[None],L); d[i]=99; D2=D.copy();D2[i]=d;D2[:,i]=d;s2=sc(D2)
        if s2>=s: X[i]=x;L[i]=l;D=D2;s=s2
    return ['#%02X%02X%02X'%tuple(int(round(v*255)) for v in x) for x in X],D
if __name__=='__main__':
    codes=list(PAL);h=[PAL[c] for c in codes]
    for dr in (0,4,6,8,10):
        r,D=tune(h,dr,40000 if dr else 1); m=D.min()
        print('drift',dr,'min',round(m,1),'near',[(codes[i]+codes[j],round(D[i,j],1)) for i in range(24) for j in range(i) if D[i,j]<max(m+.6,18)][:14])
        json.dump(dict(zip(codes,r)),open(f'pal{dr}.json','w'))
