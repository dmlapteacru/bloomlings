"""P1145: a die on two casino chips. The solid model (hi) set the view (yaw -36, pitch 27); the cells follow its construction exactly."""
import sys;sys.path.insert(0,__import__('os').path.dirname(__import__('os').path.dirname(__import__('os').path.abspath(__file__))))
from vox import *
W,HH=44,48;g=[['.']*W for _ in range(HH)]
OUT={}
def chip(cx,y0,rx,ry,h,ramp,line,phase,wide=21,glow=(0,0),dark=68):
    """ramp: shadow, body, light. The top: a flat disc, a thin ring round it, and the inserts only on the band outside the ring; the wall: the same
    inserts running down it under a rim line. Angles from the front (0), positive to the right."""
    dk,bd,lt=ramp;C=set()
    for y in range(HH):
        for x in range(W):
            u=(x-cx)/rx
            if abs(u)>1: continue
            f=y0+ry*math.sqrt(1-u*u);r=math.hypot(u,(y-y0)/ry);r2=math.hypot((x-cx)/(rx-4),(y-y0)/(ry-2.7));r3=math.hypot((x-cx)/(rx-3),(y-y0)/(ry-1.8))
            if r<=1:
                k=(math.degrees(math.atan2(u,(y-y0)/ry))+phase)%45<wide
                g[y][x]=lt if r2<1 else bd if r3<1 else 'W' if k else lt
                C.add((x,y))
            elif y0<=y<=f+h:
                a=math.degrees(math.asin(u));k=(a+phase)%45<wide;low=y>f+h-1.;rim=y<=f+1.
                g[y][x]=('X' if a>26 or rim or low and a>-22 else 'W') if k else (dk if a>dark else lt if glow[0]<a<glow[1] and not low else bd)
                C.add((x,y))
    for x,y in C:
        for a,b in((1,0),(-1,0),(0,1),(0,-1)):
            if (x+a,y+b) not in C: OUT.setdefault((x+a,y+b),line)
def flush():
    for (x,y),c in OUT.items(): g[y][x]=c
    OUT.clear()
Y1=22.0
chip(21.6,Y1+6.0,18.9,8.5,5.0,'NBS','N',32,glow=(-62,-36),dark=47);flush()
chip(20.4,Y1,18.9,8.5,5.0,'ERP','E',11);flush()
# --- the die: a cube of half side H standing on the red chip's middle, turned 36 degrees, seen from 27 degrees above ---
H,CX,CY=7.7,20.4,Y1-1;cy,sy,cp,sp=math.cos(math.radians(36)),math.sin(math.radians(36)),math.cos(math.radians(27)),math.sin(math.radians(27))
def pr(x,y,z): z2=sy*x+cy*z;return CX+cy*x-sy*z,CY-y*cp+z2*sp
def inpoly(pts,x,y,grow=0.):
    c=(sum(p[0] for p in pts)/len(pts),sum(p[1] for p in pts)/len(pts));m=1e9
    for (ax,ay),(bx,by) in zip(pts,pts[1:]+pts[:1]):
        n=(by-ay,ax-bx);l=math.hypot(*n);d=((x-ax)*n[0]+(y-ay)*n[1])/l;s_=1 if ((c[0]-ax)*n[0]+(c[1]-ay)*n[1])>0 else -1;m=min(m,d*s_)
    return m+grow
hx3=[pr(-H,0,H),pr(H,0,H),pr(H,0,-H),pr(H,2*H,-H),pr(-H,2*H,-H),pr(-H,2*H,H)]
R_=2.2
def hexd(x,y):                                                        # rounded silhouette
    d=inpoly(hx3,x,y)
    if d>R_: return d
    # distance to the hexagon shrunk by R_, then grown again
    c=(sum(p[0] for p in hx3)/6,sum(p[1] for p in hx3)/6);L=[]
    for (ax,ay),(bx,by) in zip(hx3,hx3[1:]+hx3[:1]):
        n=(by-ay,ax-bx);l=math.hypot(*n);n=(n[0]/l,n[1]/l)
        if (c[0]-ax)*n[0]+(c[1]-ay)*n[1]<0: n=(-n[0],-n[1])
        L.append((n[0],n[1],n[0]*ax+n[1]*ay+R_))
    v=[]
    for i in range(6):
        a1,b1,c1=L[i-1];a2,b2,c2=L[i];D=a1*b2-a2*b1;v.append(((c1*b2-c2*b1)/D,(a1*c2-a2*c1)/D))
    m=1e9
    if min(a*x+b*y-c for a,b,c in L)>=0: return R_
    for (ax,ay),(bx,by) in zip(v,v[1:]+v[:1]):
        t=max(0,min(1,((x-ax)*(bx-ax)+(y-ay)*(by-ay))/((bx-ax)**2+(by-ay)**2)));m=min(m,math.hypot(x-ax-t*(bx-ax),y-ay-t*(by-ay)))
    return R_-m
front=pr(H,2*H,H);lft=pr(-H,2*H,H);rgt=pr(H,2*H,-H)
DIE=set()
# the die's shadow on the chip: the base slid to the right and a little back; it stays inside the ring, so the lit rim runs all the way round
sh=[pr(H-1,0,H-1),pr(H+6,0,-H+6),pr(H+6,0,-H-1),pr(H-1,0,-H)]
for y in range(HH):
    for x in range(W):
        if inpoly(sh,x+.5,y+.5)>0 and math.hypot((x-20.4)/14.9,(y-Y1)/5.8)<1 and g[y][x]=='P': g[y][x]='R'
for y in range(HH):
    for x in range(W):
        n=sum(hexd(x+(i+.5)/4,y+(j+.5)/4)>0 for i in range(4) for j in range(4))
        if n<8: continue
        DIE.add((x,y));X,Y=x+.5,y+.5
        e=lft if X<front[0] else rgt;yl=front[1]+(e[1]-front[1])*(X-front[0])/(e[0]-front[0])
        g[y][x]='W' if Y<yl else ('C' if X<front[0] else 'Z')
for x,y in DIE:
    for a,b in((1,0),(-1,0),(0,1),(0,-1)):
        if (x+a,y+b) not in DIE: g[y+b][x+a]='E'
def stamp(rows,cx,cy,c='J'):
    h,w=len(rows),len(rows[0]);X0=int(round(cx-w/2));Y0=int(round(cy-h/2))
    for j,r in enumerate(rows):
        for i,q in enumerate(r):
            if q!='.': g[Y0+j][X0+i]=c
lo={x:max(y for a,y in DIE if a==x) for x in {a for a,_ in DIE}};fx=int(front[0])
for x,y in DIE:                                                       # the left face falls into shade at its foot and its far edge
    if g[y][x]=='C' and (y>lo[x]-2 or (x-1,y) not in DIE): g[y][x]='Z'
o=.58*H
for u,v in((-o,-o),(o,-o),(-o,o),(o,o),(0,0)): stamp(('JJ.','JJJ','JJJ','.JJ'),*pr(u,H+v,H))
for z,v in((o,-o),(0,0),(-o,o)): stamp(('.J','JJ','JJ','J.'),*pr(H,H+v,z))
stamp(('.JJJJ.','JJJJJJ','.JJJJ.'),*pr(0,2*H,0))
for y in range(HH):                                                      # the light on the front edge
    if g[y][fx] in 'CZ' and front[1]+1<y<front[1]+H*1.35: g[y][fx]='W'
top=min(y for y in range(HH) if 'E' in g[y]);x0=g[top].index('E')                    # the far corner rounded
if g[top].count('E')==1: g[top][x0]='.';g[top+1][x0]='E'
if __name__=='__main__':
    r=specks([''.join(q) for q in g],2,keep='WPREZCJBNS');save('main-1145',r)
