"""Ready things for the scenes, drawn on lib.A: every one has the shared dark outline K and its light and shade in the picture's own shades.
x, y is the upper left corner of the body (the outline runs one cell outside it). All return the body's cells."""
from lib import E,line
import math
def body(g,m,c,shade=None,light=None,k=2,out=True,lk=2):
    """a solid thing: outline, body, a shade band on its lower right (k cells), a light band on its upper left"""
    if out: line(g,m)
    g.fill(m,c)
    if shade: g.fill({p for p in m if (p[0]+k,p[1]+k) not in m},shade)
    if light: g.fill({p for p in m if (p[0]-lk,p[1]-lk) not in m and (p[0]+1,p[1]+1) in m},light)
    return m
def ball(g,x,y,w,h,c,shade=None,glint=None,p=2.35,out=True):
    m=body(g,E(x,y,w,h,p),c,shade,out=out)
    if glint: g.fill(g.rect(x+max(1,w//5),y+max(1,h//5),max(1,w//7),2),glint)
    return m
def heart_mask(x,y,w,h):
    r=w/4+.35;m=set()
    for j in range(h):
        for i in range(w):
            a=(i+.5-w/2)/(w/2);b=(j+.5)/h
            if b<.34: ok=min(abs(abs(a)-.5)/.52,9)**2+((.34-b)/.36)**2<=1
            else: ok=abs(a)<=1.02*(1-((b-.34)/.68)**1.45)
            if ok: m.add((x+i,y+j))
    return m
def heart(g,x,y,w,h,c,shade=None,glint=None,out=True):
    m=body(g,heart_mask(x,y,w,h),c,shade,out=out)
    if glint: g.fill(g.rect(x+max(1,w//6),y+max(1,h//6),max(1,w//8),2),glint)
    return m
def cloud(g,x,y,w,h,c='W'):
    m=E(x,y+h//3,w//2+2,h-h//3)|E(x+w//4,y,w//2,h)|E(x+w//2-1,y+h//4,w-w//2+1,h-h//4);m={p for p in m if p[1]<y+h-1 or True}
    g.fill(m|g.rect(x+w//6,y+h-2,w-w//3,2),c);return m
def egg(g,x,y,w,h,c,bands=(),shade=None):
    """bands: (row from the top, height, colour), each running right across the egg"""
    m=set()
    for j in range(h):
        t=(j+.5)/h;r=(w/2)*math.sqrt(max(0,1-((t-.58)/.6)**2)) if t<.58 else (w/2)*math.sqrt(max(0,1-((t-.58)/.45)**2))
        for i in range(w):
            if abs(i+.5-w/2)<=r: m.add((x+i,y+j))
    body(g,m,c,shade)
    for a,b,k in bands: g.fill({p for p in m if y+a<=p[1]<y+a+b},k)
    return m
def flower(g,cx,cy,c,mid,r=4,out=True):
    """five round petals about the cell cx, cy; r the reach (4: nine cells across)"""
    m=set();q=r*.62
    for k in range(5):
        a=-math.pi/2+k*2*math.pi/5;x=cx+.5+math.cos(a)*(r-q*.75);y=cy+.5+math.sin(a)*(r-q*.75)
        m|={(i,j) for j in range(cy-r-1,cy+r+2) for i in range(cx-r-1,cx+r+2) if (i+.5-x)**2+(j+.5-y)**2<=q*q}
    if out: line(g,m)
    g.fill(m,c);s=1 if r>=4 else 0;g.fill(g.rect(cx-s,cy-s,2*s+1,2*s+1),mid);return m
def star(g,x,y,w,h,c,shade=None,out=True):
    P=[]
    for k in range(10):
        a=-math.pi/2+k*math.pi/5;r=1 if k%2==0 else .5;P.append((x+w/2+math.cos(a)*r*w/2*1.04,y+h*.54+math.sin(a)*r*h*.56))
    return body(g,g.poly(P),c,shade,out=out)
def bunting(g,xs,y,cols,w=5,h=5,sag=0):
    """hanging triangles, their tops on a rope of K; xs their left ends"""
    n=len(xs)
    for i,x in enumerate(xs):
        yy=y+round(sag*(1-(2*i/(n-1)-1)**2)) if n>1 else y
        m={(x+a,yy+1+j) for j in range(h) for a in range(j*w//(2*h),w-j*w//(2*h))};line(g,m);g.fill(m,cols[i%len(cols)])
def tree(g,x,y,w,h,c,trunk,tx,ty,tw,th,shade=None):
    """a crown of three round masses over a trunk"""
    body(g,g.rect(tx,ty,tw,th),trunk)
    m=E(x,y+h//4,w*6//10,h*3//4)|E(x+w*4//10,y+h//4,w-w*4//10,h*3//4)|E(x+w//5,y,w*6//10,h*3//4);return body(g,m,c,shade,k=3)
def eyes(g,x1,x2,y,w=2,h=3):
    """two big shiny eyes; the glint is one white cell at the upper left of each"""
    for x in (x1,x2): g.fill(g.rect(x,y,w,h),'K');g.fill({(x,y)},'W');g.keep.add((x,y))
def fence(g,x,y,n,h,c='W',gap=1,w=3):
    """n pointed boards on two rails"""
    m=set()
    for k in range(n):
        a=x+k*(w+gap);m|=g.rect(a,y+1,w,h-1)|g.rect(a+w//3,y,max(1,w-2*(w//3)),1)
    m|=g.rect(x,y+h//3,n*(w+gap)-gap,1)|g.rect(x,y+2*h//3,n*(w+gap)-gap,1);line(g,m);g.fill(m,c);return m
