"""How noisy a board picture is, and the painter of the readable ones (README.md): colour distance (CIEDE2000), patches and crumbs, the levels of
the game as they are, a cell painter with outlines, colours pushed apart."""
import json,glob,os,random,itertools,collections,math,subprocess
from PIL import Image,ImageDraw
B=os.path.abspath(os.path.dirname(os.path.abspath(__file__))+'/../../..')+'/'
def lab(h):
    r,g,b=[int(h[i:i+2],16)/255 for i in (1,3,5)]
    f=lambda c:c/12.92 if c<=.04045 else ((c+.055)/1.055)**2.4
    r,g,b=f(r),f(g),f(b)
    x=(.4124564*r+.3575761*g+.1804375*b)/.95047;y=.2126729*r+.7151522*g+.0721750*b;z=(.0193339*r+.1191920*g+.9503041*b)/1.08883
    k=lambda t:t**(1/3) if t>.008856 else 7.787*t+16/116
    x,y,z=k(x),k(y),k(z);return 116*y-16,500*(x-y),200*(y-z)
def de(p,q):
    L1,a1,b1=p;L2,a2,b2=q;C1=math.hypot(a1,b1);C2=math.hypot(a2,b2);Cb=(C1+C2)/2;G=.5*(1-math.sqrt(Cb**7/(Cb**7+25**7)))
    a1*=1+G;a2*=1+G;C1=math.hypot(a1,b1);C2=math.hypot(a2,b2);h1=math.degrees(math.atan2(b1,a1))%360;h2=math.degrees(math.atan2(b2,a2))%360
    dL=L2-L1;dC=C2-C1;dh=0 if C1*C2==0 else (h2-h1+180)%360-180;dH=2*math.sqrt(C1*C2)*math.sin(math.radians(dh/2))
    Lb=(L1+L2)/2;Cb=(C1+C2)/2;hb=h1+h2 if C1*C2==0 else ((h1+h2)/2 if abs(h1-h2)<=180 else ((h1+h2+360)/2 if h1+h2<360 else (h1+h2-360)/2))
    T=1-.17*math.cos(math.radians(hb-30))+.24*math.cos(math.radians(2*hb))+.32*math.cos(math.radians(3*hb+6))-.2*math.cos(math.radians(4*hb-63))
    dt=30*math.exp(-((hb-275)/25)**2);Rc=2*math.sqrt(Cb**7/(Cb**7+25**7));Sl=1+.015*(Lb-50)**2/math.sqrt(20+(Lb-50)**2);Sc=1+.045*Cb;Sh=1+.015*Cb*T;Rt=-math.sin(math.radians(2*dt))*Rc
    return math.sqrt((dL/Sl)**2+(dC/Sc)**2+(dH/Sh)**2+Rt*(dC/Sc)*(dH/Sh))
def metrics(rows,pal=None):
    h=len(rows);w=len(rows[0]);seen=[[0]*w for _ in rows];P=[]
    for y in range(h):
        for x in range(w):
            c=rows[y][x]
            if not c.isupper() or seen[y][x]: continue
            q=[(x,y)];seen[y][x]=1;n=0
            while q:
                a,b=q.pop();n+=1
                for i,j in ((a+1,b),(a-1,b),(a,b+1),(a,b-1)):
                    if 0<=i<w and 0<=j<h and not seen[j][i] and rows[j][i]==c: seen[j][i]=1;q.append((i,j))
            P.append((c,n))
    N=sum(n for _,n in P);cols=collections.Counter(c for c,_ in P)
    e=d=0
    for y in range(h):
        for x in range(w):
            if not rows[y][x].isupper(): continue
            for i,j in ((x+1,y),(x,y+1)):
                if i<w and j<h and rows[j][i].isupper(): e+=1;d+=rows[y][x]!=rows[j][i]
    r=dict(N=N,k=len(cols),patches=len(P),per100=100*len(P)/N,small=sum(n for _,n in P if n<=3)/N,tiny=sum(1 for _,n in P if n<=3),edge=d/e,ppc=len(P)/len(cols),med=sorted(n for _,n in P)[len(P)//2])
    if pal:
        L={c:lab(pal[c]) for c in cols};D=sorted((de(L[a],L[b]),a,b) for a,b in itertools.combinations(cols,2))
        r['mind']=D[0][0] if D else 99;r['close30']=sum(1 for x in D if x[0]<30);r['near']=sum(min(x[0] for x in D if c in x[1:]) for c in cols)/len(cols) if D else 99
    return r
def sets():
    out=[]
    for ev in ('valentine','easter','summer-fest'):
        g=B+f'content/events/{ev}/game';pal=json.load(open(g+'/palette.json'))
        for f in sorted(glob.glob(g+'/levels/*.json')):
            e=json.load(open(f));c=e['picture'].get('code') or e['picture'].get('id');p=json.load(open(f'{g}/pictures/{c}.json'));out.append((ev,e['number'],c,p['title'],p['rows'],pal[c]))
    q=json.loads(subprocess.check_output(['node','-e',"console.log(JSON.stringify(require('"+B+"tools/rounds/engine/palette.cjs').palette('normal')))"]));mp={k:v['color'] for k,v in q.items()}
    g=B+'content/game/rounds'
    for f in sorted(glob.glob(g+'/levels/*.json')):
        e=json.load(open(f));c=e['picture'].get('code') or e['picture'].get('id');p=json.load(open(f'{g}/pictures/{c}.json'));out.append(('main',e['number'],c,p['title'],p['rows'],mp))
    return out

# ---- drawing ----
class A:
    def __init__(s,w,h,bg): s.w=w;s.h=h;s.a=[[bg]*w for _ in range(h)];s.keep=set()  # keep: single cells tidy() must leave (glints, seeds)
    # a mask is a set of cells (x, y), y down; build one with rect, poly, ell or lib.E and join with | and -
    def ell(s,cx,cy,rx,ry): return {(i,j) for j in range(-6,s.h+6) for i in range(-6,s.w+6) if ((i+.5-cx)/rx)**2+((j+.5-cy)/ry)**2<=1}
    def rect(s,x,y,w,h,r=0): return {(x+i,y+j) for j in range(h) for i in range(w) if min(i,w-1-i)+min(j,h-1-j)>=r}
    def poly(s,P):
        o=set()
        for j in range(-6,s.h+6):
            for i in range(-6,s.w+6):
                x=i+.5;y=j+.5;v=False
                for k in range(len(P)):
                    (x1,y1),(x2,y2)=P[k],P[k-1]
                    if (y1>y)!=(y2>y) and x<(x2-x1)*(y-y1)/(y2-y1)+x1: v=not v
                if v: o.add((i,j))
        return o
    def fill(s,m,c):
        for i,j in m:
            if 0<=i<s.w and 0<=j<s.h: s.a[j][i]=c
    def ring(s,m): return {(i+a,j+b) for i,j in m for a,b in ((1,0),(-1,0),(0,1),(0,-1))}-m
    def solid(s,m,c,light=None,shade=None,line='K',lw=2,sw=2,sdir=(1,1)):
        if line: s.fill(s.ring(m),line)
        s.fill(m,c)
        if shade: s.fill({(i,j) for i,j in m if (i+sw*sdir[0],j+sw*sdir[1]) not in m and (i-lw,j) in m},shade)
        if light: s.fill({(i,j) for i,j in m if (i-lw,j-lw) not in m and (i-1,j) in m and (i,j-1) in m and (i+1,j+1) in m},light)
    def map(s,x,y,rows):
        for j,r in enumerate(rows):
            for i,c in enumerate(r):
                if c!='.': s.fill({(x+i,y+j)},c)
    def rows(s): return [''.join(r) for r in s.a]


def load(ev,c):
    g=B+f'content/events/{ev}/game';p=json.load(open(f'{g}/pictures/{c}.json'));pal=json.load(open(g+'/palette.json'))[c];return p['title'],[r for r in p['rows']],pal
def comps(R):
    h=len(R);w=len(R[0]);idx=[[-1]*w for _ in R];C=[]
    for y in range(h):
        for x in range(w):
            if idx[y][x]>=0 or not R[y][x].isupper(): continue
            c=R[y][x];q=[(x,y)];idx[y][x]=len(C);cells=[]
            while q:
                a,b=q.pop();cells.append((a,b))
                for i,j in ((a+1,b),(a-1,b),(a,b+1),(a,b-1)):
                    if 0<=i<w and 0<=j<h and idx[j][i]<0 and R[j][i]==c: idx[j][i]=len(C);q.append((i,j))
            C.append((c,cells))
    return idx,C
def draw(R,pal,s=12):
    h=len(R);w=len(R[0]);im=Image.new('RGB',(w*s,h*s),'#ddd4c6');d=ImageDraw.Draw(im)
    for y in range(h):
        for x in range(w):
            c=R[y][x]
            if c.isupper():
                q=tuple(int(pal[c][i:i+2],16) for i in (1,3,5));d.rectangle((x*s,y*s,x*s+s-1,y*s+s-1),fill=tuple(int(v*.82) for v in q));d.rectangle((x*s,y*s,x*s+s-2,y*s+s-3),fill=q)
    return im
def tidy(R,keep,mn=3):
    R=[list(r) for r in R];h=len(R);w=len(R[0])
    for _ in range(6):
        idx,C=comps(R);ch=False
        for k,(c,cs) in enumerate(C):
            if c=='K' or len(cs)>=mn or any(p in keep for p in cs): continue
            nb=collections.Counter()
            for a,b in cs:
                for i,j in ((a+1,b),(a-1,b),(a,b+1),(a,b-1)):
                    if 0<=i<w and 0<=j<h and R[j][i]!=c: nb[R[j][i]]+=1
            t=nb.most_common(1)[0][0]
            for a,b in cs: R[b][a]=t
            ch=True
        if not ch: break
    return [''.join(r) for r in R]
def patches8(R):
    h=len(R);w=len(R[0]);seen=set();P=[]
    for y in range(h):
        for x in range(w):
            if (x,y) in seen: continue
            c=R[y][x];q=[(x,y)];seen.add((x,y));n=0
            while q:
                a,b=q.pop();n+=1
                for i in (-1,0,1):
                    for j in (-1,0,1):
                        if (c=='K' or i*j==0) and 0<=a+i<w and 0<=b+j<h and (a+i,b+j) not in seen and R[b+j][a+i]==c: seen.add((a+i,b+j));q.append((a+i,b+j))
            P.append(n)
    return len(P),sum(1 for n in P if n<=3)
def hx(v): return '#%02X%02X%02X'%tuple(v)
def hue(l): return math.degrees(math.atan2(l[2],l[1]))%360
def tune(base,cols,goal=29,maxmove=14,it=6000,seed=3,turn=None):  # turn: a colour's hue may turn by so many degrees at most (brown must not go olive)
    r=random.Random(seed);cur={c:[int(base[c][i:i+2],16) for i in (1,3,5)] for c in cols};L0={c:lab(base[c]) for c in cols};L=dict(L0)
    def score(L):
        s=0
        for a,b in itertools.combinations(cols,2):
            d=de(L[a],L[b])
            if d<goal: s+=(goal-d)**2
        return s+.12*sum(de(L[c],L0[c])**2 for c in cols)
    s=score(L)
    for k in range(it):
        c=r.choice(cols)
        if c=='W': continue
        o=cur[c][:];st=24 if k<it/2 else 8
        n=[min(255,max(0,v+r.randint(-st,st))) for v in o];l=lab(hx(n))
        if de(l,L0[c])>maxmove: continue
        if turn and math.hypot(*L0[c][1:])>14 and abs((hue(l)-hue(L0[c])+180)%360-180)>(min(turn,4) if 25<hue(L0[c])<75 and L0[c][0]<62 else turn): continue
        if turn and not .72*math.hypot(*L0[c][1:])-4<math.hypot(*l[1:])<1.3*math.hypot(*L0[c][1:])+7: continue  # nor fade to grey, nor glare
        q=dict(L);q[c]=l;t=score(q)
        if t<s: s=t;L=q;cur[c]=n
    P={c:hx(cur[c]) for c in cols};D=sorted((round(de(L[a],L[b]),1),a+b) for a,b in itertools.combinations(cols,2))
    return P,D[:4]

def E(x,y,w,h,p=2.35):
    cx=x+w/2;cy=y+h/2
    return {(i,j) for j in range(y,y+h) for i in range(x,x+w) if abs((i+.5-cx)/(w/2))**p+abs((j+.5-cy)/(h/2))**p<=1}
def line(g,m,c='K',only=None):
    g.fill({p for p in g.ring(m) if only is None or only(p)},c)
def awn(g,y,h,cols,x0,wd,inset,shade,sc=2):
    """stripes wd wide from x0, leaning in by inset at the top, round teeth sc deep"""
    n=len(cols);al=set();S=[]
    for k,c in enumerate(cols):
        m=set()
        for j in range(h):
            t=1-(j+.5)/h;cx=x0+n*wd/2;f=1-2*inset*t/(n*wd)
            a=round(cx+(x0+k*wd-cx)*f);b=round(cx+(x0+(k+1)*wd-cx)*f)
            m|={(i,y+j) for i in range(a,b)}
        for j in range(sc): m|={(i,y+h+j) for i in range(x0+k*wd+j,x0+(k+1)*wd-j)}
        S.append((m,c));al|=m
    g.fill(g.ring(al),'K')
    for m,c in S:
        g.fill(m,c)
        if c in shade: g.fill({p for p in m if p[1]>=y+h-1},shade[c])
PAL=dict(K='#3A1730',W='#FFFDF5',Y='#FFD31A',O='#F47B20',R='#E3203F',G='#4DBB3C',D='#0B5C4A',S='#7FD6FF',B='#8E4B22',V='#7A3FD0',N='#1B62C9',P='#FF8FC0')


if __name__=="__main__":
    A=[(s,n,c,t,metrics(r,p)) for s,n,c,t,r,p in sets()];med=lambda v:sorted(v)[len(v)//2]
    for name,v in [(s+k,[m for x,*_,m in A if x==s and f(m['N'])]) for s in ('main','valentine','easter','summer-fest') for k,f in ((' small',lambda n:n<1340),(' large',lambda n:n>=1340))]:
        if v: print(f"{name:20s} {len(v):3d} levels, medians: cells {med([m['N'] for m in v])}, shades {med([m['k'] for m in v])}, patches {med([m['patches'] for m in v])}, crumbs {med([m['tiny'] for m in v])}, closest pair {med([m['mind'] for m in v]):.1f}")
