"""A small painter for cell pictures: parts are layers put one on another, each with a line one cell thick round it."""
import math
class Layer:
    def __init__(s,W,H): s.W,s.H,s.c=W,H,{}
    def fill(s,pred,c,on=None):
        for y in range(s.H):
            for x in range(s.W):
                if pred(x+.5,y+.5) and (on is None or s.c.get((x,y)) is not None and s.c[x,y] in on): s.c[x,y]=c
        return s
    def ell(s,cx,cy,rx,ry,c,on=None): return s.fill(lambda x,y:((x-cx)/rx)**2+((y-cy)/ry)**2<=1,c,on)
    def rect(s,x0,y0,x1,y1,c,on=None): return s.fill(lambda x,y:x0<=x<=x1 and y0<=y<=y1,c,on)
    def poly(s,p,c,on=None):
        def ins(x,y):
            r=False;j=len(p)-1
            for i in range(len(p)):
                (a,b),(u,v)=p[i],p[j]
                if (b>y)!=(v>y) and x<(u-a)*(y-b)/(v-b)+a: r=not r
                j=i
            return r
        return s.fill(ins,c,on)
    def line(s,x0,y0,x1,y1,w,c,on=None):
        d=(x1-x0)**2+(y1-y0)**2
        def near(x,y):
            t=max(0,min(1,((x-x0)*(x1-x0)+(y-y0)*(y1-y0))/d)) if d else 0
            return math.hypot(x-x0-t*(x1-x0),y-y0-t*(y1-y0))<=w/2
        return s.fill(near,c,on)
    def dots(s,c,*p):
        for x,y in p: s.c[x,y]=c
        return s
    def grid(s,x0,y0,rows):
        for j,r in enumerate(rows):
            for i,c in enumerate(r):
                if c!=' ': s.c[x0+i,y0+j]=c
        return s
    def shade(s,a,b,dx=2,dy=2):
        """The colour a becomes b where the layer ends within (dx, dy): the shadow's side, or the light's with negative steps."""
        k=[(x,y) for (x,y),c in s.c.items() if c in a and ((x+dx,y) not in s.c or (x,y+dy) not in s.c)]
        for p in k: s.c[p]=b
        return s
    def mirror(s,axis):
        """The left half onto the right one, about the line x = axis."""
        for (x,y),c in list(s.c.items()):
            u=round(2*axis-1-x)
            if x+.5<axis and 0<=u<s.W: s.c[u,y]=c
        return s
class Pic:
    def __init__(s,W,H,bg='.'): s.W,s.H=W,H;s.g=[[bg]*W for _ in range(H)]
    def layer(s): return Layer(s.W,s.H)
    def put(s,l,line=None,eight=False):
        N=[(1,0),(-1,0),(0,1),(0,-1)]+([(1,1),(1,-1),(-1,1),(-1,-1)] if eight else [])
        if line:
            for x,y in l.c:
                for a,b in N:
                    u,v=x+a,y+b
                    if (u,v) not in l.c and 0<=u<s.W and 0<=v<s.H: s.g[v][u]=line
        for (x,y),c in l.c.items():
            if 0<=x<s.W and 0<=y<s.H: s.g[y][x]=c
        return s
    def rows(s):
        r=[''.join(q) for q in s.g]
        while r and set(r[0])=={'.'}: r.pop(0)
        while r and set(r[-1])=={'.'}: r.pop()
        a=min(len(q)-len(q.lstrip('.')) for q in r);b=max(len(q.rstrip('.')) for q in r);return [q[a:b] for q in r]
