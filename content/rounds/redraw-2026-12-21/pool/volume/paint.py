"""Hand painting in cells: masks from smooth shapes, tones clipped to a part, one-cell outlines."""
import numpy as np
class C:
    def __init__(s,w,h): s.g=np.full((h,w),'.');s.Y,s.X=np.mgrid[0:h,0:w]+.5
    def ell(s,cx,cy,rx,ry,a=0):
        t=np.radians(a);x=s.X-cx;y=s.Y-cy;u=x*np.cos(t)+y*np.sin(t);v=-x*np.sin(t)+y*np.cos(t);return (u/rx)**2+(v/ry)**2<=1
    def poly(s,pts,smooth=0):
        p=[np.array(q,float) for q in pts]
        if smooth:
            n=len(p);c=[]
            for i in range(n):
                a,b,d,e=p[i-1],p[i],p[(i+1)%n],p[(i+2)%n]
                for t in np.linspace(0,1,smooth,endpoint=False): c.append(.5*(2*b+(d-a)*t+(2*a-5*b+4*d-e)*t*t+(3*b-a-3*d+e)*t**3))
            p=c
        m=np.zeros(s.X.shape,bool);j=len(p)-1
        for i in range(len(p)):
            a,b=p[i],p[j]
            if a[1]!=b[1]: m^=((a[1]>s.Y)!=(b[1]>s.Y))&(s.X<(b[0]-a[0])*(s.Y-a[1])/(b[1]-a[1])+a[0])
            j=i
        return m
    def line(s,pts,w=1.,smooth=8):
        """A stroke of width w through the points."""
        p=[np.array(q,float) for q in pts]
        if smooth and len(p)>2:
            q=[2*p[0]-p[1]]+p+[2*p[-1]-p[-2]];c=[]
            for i in range(1,len(q)-2):
                a,b,d,e=q[i-1:i+3]
                for t in np.linspace(0,1,smooth,endpoint=False): c.append(.5*(2*b+(d-a)*t+(2*a-5*b+4*d-e)*t*t+(3*b-a-3*d+e)*t**3))
            p=c+[q[-2]]
        m=np.zeros(s.X.shape,bool)
        for a,b in zip(p,p[1:]):
            d=b-a;t=np.clip(((s.X-a[0])*d[0]+(s.Y-a[1])*d[1])/max(1e-9,d@d),0,1);m|=np.hypot(s.X-a[0]-t*d[0],s.Y-a[1]-t*d[1])<=w/2
        return m
    def put(s,m,c,on=None):
        if on is not None: m=m&on
        s.g[m]=c;return m
    @staticmethod
    def grow(m):
        r=m.copy();r[1:]|=m[:-1];r[:-1]|=m[1:];r[:,1:]|=m[:,:-1];r[:,:-1]|=m[:,1:];return r
    def rim(s,m,c,out=True):
        """The one-cell outline: outside the part (out) or its own border cells."""
        e=(s.grow(m)&~m) if out else (m&s.grow(~m));s.g[e]=c;return e
    @staticmethod
    def shift(m,dx,dy):
        r=np.zeros_like(m);h,w=m.shape
        r[max(0,dy):h+min(0,dy),max(0,dx):w+min(0,dx)]=m[max(0,-dy):h+min(0,-dy),max(0,-dx):w+min(0,-dx)];return r
    def rows(s): return [''.join(r) for r in s.g]
