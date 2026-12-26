"""Things of the Summer Fest scenes (P9121-P9145), over motifs.py: leaves and palms by a brush, sunflowers, waves, bulbs, sails."""
from motifs import *
from lib import *
import math
def bez(a,b,c,n=24):
    return [((1-t)**2*a[0]+2*(1-t)*t*b[0]+t*t*c[0],(1-t)**2*a[1]+2*(1-t)*t*b[1]+t*t*c[1]) for t in (i/n for i in range(n+1))]
def brush(g,P,R):
    """the cells within a radius of a path; R the radii along it, evenly spread"""
    D=[]
    for (x1,y1),(x2,y2) in zip(P,P[1:]):
        k=max(1,int(math.hypot(x2-x1,y2-y1)*3));D+=[(x1+(x2-x1)*i/k,y1+(y2-y1)*i/k) for i in range(k)]
    P=D+[P[-1]];o=set();n=len(P)-1
    for i,(x,y) in enumerate(P):
        t=i/n*(len(R)-1);k=min(int(t),len(R)-2);r=R[k]+(R[k+1]-R[k])*(t-k)
        for b in range(int(y-r)-1,int(y+r)+2):
            for a in range(int(x-r)-1,int(x+r)+2):
                if (a+.5-x)**2+(b+.5-y)**2<=r*r: o.add((a,b))
    return o
def leaf(g,a,b,c,w=2.4,tip=.5,c1='G',shade=None,root=1.2):
    """a curved plump leaf from a over b to c, w its half width; shade its lower band"""
    m=brush(g,bez(a,b,c),(root,w,w*.9,tip));line(g,m);g.fill(m,c1)
    if shade: g.fill({p for p in m if (p[0],p[1]+2) not in m and (p[0],p[1]-1) in m},shade)
    return m
def trunk(g,a,b,c,r0,r1,col,rings=None,step=5):
    m=brush(g,bez(a,b,c,40),(r0,r1));line(g,m);g.fill(m,col)
    if rings: 
        ys=sorted({p[1] for p in m})
        for y in ys[3::step]: g.fill({p for p in m if p[1]==y},rings)
    return m
def disc(cx,cy,r): return {(i,j) for j in range(int(cy-r)-2,int(cy+r)+3) for i in range(int(cx-r)-2,int(cx+r)+3) if (i+.5-cx)**2+(j+.5-cy)**2<=r*r}
def sunflower(g,cx,cy,r,mid='B',c='Y',shade='O',n=10,core=.5,ring=None):
    """cx, cy the middle (may be a half)"""
    q=r*.36;m=disc(cx,cy,r*.72)
    for k in range(n):
        a=-math.pi/2+k*2*math.pi/n;m|=disc(cx+math.cos(a)*(r-q),cy+math.sin(a)*(r-q),q)
    line(g,m);g.fill(m,c)
    if shade: g.fill({p for p in m if (p[0]+1,p[1]+2) not in m and (p[0]-1,p[1]-2) in m},shade)
    k=disc(cx,cy,r*core);line(g,k,ring or 'K');g.fill(k,mid);return m
def wave(g,x,y,w,c='W'):
    """a flat double stroke of a wave"""
    g.fill(g.rect(x+1,y,w-3,1)|g.rect(x,y+1,w-1,1),c)
def crop(g,x,y,w,h):
    B=A(w,h,'K');B.a=[r[x:x+w] for r in g.a[y:y+h]];B.keep={(a-x,b-y) for a,b in g.keep};return B
def bulb(g,x,y,c,w=4,h=5,cap='K',glint=False):
    """a hanging bulb, x, y the body's corner; its cap one row above"""
    m=E(x,y,w,h,2.6);line(g,m);g.fill(m,c)
    if glint: g.fill({(x+1,y+1)},'W');g.keep.add((x+1,y+1))
    return m
def rope(g,P,c='K',r=.6): g.fill(brush(g,P,(r,r)),c)
def stripes(g,m,cols,wd,x0,lean=0):
    """upright stripes over a mask, wd wide from x0, leaning by lean cells a row"""
    for x,y in m: g.fill({(x,y)},cols[int((x-x0-lean*y)//wd)%len(cols)])
def dome(cx,cy,rx,ry,ang=0,scal=0,n=5):
    """an umbrella's top leaning by ang degrees: its cells with the panel number (0..n-1) each lies in; scal cells of round teeth under the rim"""
    a=math.radians(ang);o={}
    for j in range(int(cy-rx-ry)-2,int(cy+rx+ry)+3):
        for i in range(int(cx-rx-ry)-2,int(cx+rx+ry)+3):
            x=i+.5-cx;y=j+.5-cy;u=x*math.cos(a)+y*math.sin(a);v=-x*math.sin(a)+y*math.cos(a)
            if v<=0:
                if (u/rx)**2+(v/ry)**2>1: continue
                w=rx*math.sqrt(1-(v/ry)**2);t=u/max(w,.01)
            else:
                t=u/rx
                if abs(t)>=1: continue
                f=((t+1)/2*n)%1
                if v>scal*math.sqrt(max(0,1-(2*f-1)**2)): continue
            o[(i,j)]=min(n-1,max(0,int((math.asin(max(-1,min(1,t)))/math.pi+.5)*n) if False else int((t+1)/2*n)))
    return o
def panels(g,d,cols):
    line(g,set(d))
    for p,k in d.items(): g.fill({p},cols[k%len(cols)])

def bloom(g,cx,cy,r,c,mid='Y',shade=None,n=5,q=.4,d=.6,core=.26,turn=0):
    """a flower of n clear round petals; cx, cy its middle (may be a half), r its reach"""
    m=disc(cx,cy,r*.45)
    for k in range(n):
        a=-math.pi/2+turn+k*2*math.pi/n;m|=disc(cx+math.cos(a)*r*d,cy+math.sin(a)*r*d,r*q)
    line(g,m);g.fill(m,c)
    if shade: g.fill({p for p in m if (p[0]+1,p[1]+2) not in m and (p[0]-1,p[1]-2) in m},shade)
    g.fill(disc(cx,cy,max(1.2,r*core)),mid);return m
def beam(g,a,b,r,c,out=True):
    """a straight bar from a to b, r its half width"""
    m=brush(g,[a,b],(r,r))
    if out: line(g,m)
    g.fill(m,c);return m
F11=['....CCC....','...CCCCC...','CCC.CCC.CCC','CCCCCCCCCCC','CCCCMMMCCCC','.CCCMMMCCC.','..CCMMMCC..','.CCCCCCCCC.','.CCCC.CCCC.','.CCC...CCC.']
F9=['...CCC...','..CCCCC..','CCCCCCCCC','CCCMMMCCC','CCCMMMCCC','.CCMMMCC.','.CCCCCCC.','.CCC.CCC.','..C...C..']
F7=['..CCC..','CCCCCCC','CCMMMCC','CCMMMCC','CCMMMCC','CCCCCCC','..CCC..']
def pic(g,x,y,rows,col={},out=True,only=None):
    """a picture of pixel rows with its outline; col renames its letters"""
    m={(x+i,y+j) for j,r in enumerate(rows) for i,c in enumerate(r) if c!='.'}
    if out: line(g,m,only=only)
    for j,r in enumerate(rows):
        for i,c in enumerate(r):
            if c!='.': g.fill({(x+i,y+j)},col.get(c,c))
    return m
def starfish(g,cx,cy,r,c,shade=None,turn=0,a0=2.7,a1=1.3,face=True):
    m=disc(cx,cy,r*.42)
    for k in range(5):
        a=-math.pi/2+turn+k*2*math.pi/5;m|=brush(g,[(cx,cy),(cx+math.cos(a)*(r-a1),cy+math.sin(a)*(r-a1))],(a0,a0,a1))
    line(g,m);g.fill(m,c)
    if shade: g.fill({p for p in m if (p[0]+1,p[1]+2) not in m and (p[0]-1,p[1]-2) in m},shade)
    return m
BOW=['CC...CC','CCC.CCC','CCCCCCC','CCC.CCC','CC...CC']
BOW5=['CC.CC','CCCCC','CC.CC']
def scallop(g,cx,cy,r,cols,half=72,bump=1.1,foot='R',squash=1.0):
    """a fan shell, cx, cy its hinge at the bottom, r its height; cols its ribs"""
    n=len(cols);M={}
    for j in range(int(cy-r)-3,int(cy)+3):
        for i in range(int(cx-r*1.4)-3,int(cx+r*1.4)+4):
            x=(i+.5-cx)/squash;y=cy-(j+.5)
            a=math.degrees(math.atan2(x,y));d=math.hypot(x,y)
            if y<-.6 or abs(a)>half: continue
            t=(a+half)/(2*half)*n;f=t%1
            if d<=r+bump*(1-(2*f-1)**2)*1.2-.6: M[(i,j)]=min(n-1,int(t))
    b=g.rect(round(cx)-3,round(cy)-1,6,3,1)|g.rect(round(cx)-3,round(cy)-1,6,2)
    line(g,set(M)|b);panels_=[g.fill({p},cols[k]) for p,k in M.items()];g.fill(b,foot);return set(M)|b

SNAIL=['...CCCC....','.CCCCCCC...','CCKKKKCCC..','CKCCCCKCC..','CKCKKCKCCC.','CKCKCCKCCCC','CKCCCKKCCCC','CCKKKCCCCCC','.CCCCCCCCC.']
def smile(g,x,y,w=4): g.fill(g.rect(x+1,y+1,w-2,1)|{(x,y),(x+w-1,y)},'K')
def shell(g,cx,cy,r,c,band,half=78,n=5,b0=.52,b1=.72):
    """a scallop: a fan of n ribs parted by lines, a band across them; cx, cy its hinge (cx a half for an odd width)"""
    M={}
    for j in range(int(cy-r)-3,int(cy)+3):
        for i in range(int(cx-r)-4,int(cx+r)+4):
            x=i+.5-cx;y=cy-(j+.5);a=math.degrees(math.atan2(x,y));d=math.hypot(x,y)
            if y<0 or abs(a)>half: continue
            t=(a+half)/(2*half)*n;f=t%1;e=r-1.3+1.6*math.sqrt(max(0,1-(2*f-1)**2))
            if d<=e: M[(i,j)]=(d,t)
    foot=g.rect(round(cx-3.5),round(cy)-2,7,3,1)
    line(g,set(M)|foot);g.fill(set(M),c);g.fill({p for p,(d,t) in M.items() if b0*r<=d<=b1*r},band)
    for k in range(1,n):
        a=math.radians(-half+k*2*half/n)
        g.fill({(int(math.floor(cx+math.sin(a)*q/3)),int(math.floor(cy-math.cos(a)*q/3))) for q in range(int(r*.36*3),int((r-.6)*3))}&set(M),'K')
    g.fill(foot,band);return set(M)
def pickets(g,x,y,n,h,w=3,gap=3,c='W',rails=(3,)):
    """a garden fence of n pointed boards"""
    for r in rails: m=g.rect(x-gap,y+r,n*(w+gap)+gap,2);line(g,m);g.fill(m,c)
    for k in range(n):
        a=x+k*(w+gap);m=g.rect(a,y+1,w,h-1)|g.rect(a+1,y,w-2,1);line(g,m);g.fill(m,c)
SCALLOP=['........CCC........','....CCCCCCCCCCC....','..CCCCKCCCCCKCCCC..','.CCCCCKCCCCCKCCCEE.','CCCCCCKCCCCCKCCCEEE','CKCCCCCKCCCKCCEEEKE','CCKCCCCKCCCKCCEEKEE','CCCKCCCKCCCKCCEKEEE','.CCCKCCCKCKCCEKEEE.','..CCCKCCKCKCCKEEE..','...CCCKCCKCCKEEE...','....CCCCCCCCEEE....','......DDDDDDD......','.....DDDDDDDDD.....']
DAISY=['....CCC....','.CC.CCC.CC.','.CCCCCCCCC.','..CCCCCCC..','CCCCMMMCCCC','CCCCMMMCCCC','CCCCMMMCCCC','..CCCCCCC..','.CCCCCCCCC.','.CC.CCC.CC.','....CCC....']
def boards(g,x,y,n,h,w=4,c='W'):
    """a fence of n pointed boards side by side, one line between two"""
    for k in range(n):
        a=x+k*(w+1);m=g.rect(a,y+1,w,h-1)|g.rect(a+1,y,w-2,1);line(g,m);g.fill(m,c)
SUN=['......CCC......','..CC.CCCCC.CC..','.CCCCCCCCCCCCC.','.CCCCCCCCCCCCE.','..CCCMMMMMCCC..','.CCCMMMMMMMCCC.','CCCCMMMMMMMCCCC','CCCCMMMMMMMCCCE','CCCCMMMMMMMCCEE','.CCCMMMMMMMCCE.','..CCCMMMMMCCE..','.CCCCCCCCCCCEE.','.CCCCCCCCCCEEE.','..CC.CCCEE.EE..','......CEE......']
SUN_S=['....CCC....','.CC.CCC.CC.','.CCCCCCCCC.','..CMMMMMC..','CCCMMMMMCCC','CCCMMMMMCCE','CCCMMMMMCEE','..CMMMMMC..','.CCCCCCCEE.','.CC.CCE.EE.','....CEE....']
DUCK=['...YYYY..','..YYYYYY.','..YYKYYOO','..YYYYYOO','...YYYY..','Y.YYYYYY.','YYYYYYYYY','YYYOOOYYY','.YYYOOYYY','..YYYYYY.']
def ring_(g,x,y,w,h,c,t=2):
    o=E(x,y,w,h,2.2);i=E(x+t,y+t,w-2*t,h-2*t,2.2);line(g,o);g.fill(o-i,c);line_in={p for p in i if any(q in o-i for q in ((p[0]+1,p[1]),(p[0]-1,p[1]),(p[0],p[1]+1),(p[0],p[1]-1)))};return o,i,line_in
def speaker(g,x,y,w,h,c,cone='N',shade=None,cap=None):
    """a loudspeaker with a small and a big round cone"""
    m=g.rect(x,y,w,h);line(g,m);g.fill(m,c)
    if shade: g.fill(g.rect(x+w-2,y,2,h),shade)
    a=round(w*.5);b=w-3;d=(w-b)//2
    for q in (E(x+(w-a)//2,y+2,a,a,2.1),E(x+d,y+h-b-2,b,b,2.1)): line(g,q);g.fill(q,cone)
    if cap: g.fill(E(x+(w-a)//2+a//2-1,y+2+a//2-1,2,2),cap) if False else None;q=E(x+d+b//2-1,y+h-b-2+b//2-1,3 if b%2 else 2,3 if b%2 else 2,2.4);g.fill(q,cap)
NOTE=['....WWWWWWWW','....WWWWWWWW','....WWWWWWWW','....WW....WW','....WW....WW','....WW....WW','....WW....WW','.WWWWW.WWWWW','WWWWWWWWWWWW','WWWWW.WWWWW.','.WWW...WWW..']
