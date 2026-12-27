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
            o[(i,j)]=min(n-1,max(0,int((t+1)/2*n)))
    return o
def panels(g,d,cols):
    line(g,set(d))
    for p,k in d.items(): g.fill({p},cols[k%len(cols)])

def beam(g,a,b,r,c,out=True):
    """a straight bar from a to b, r its half width"""
    m=brush(g,[a,b],(r,r))
    if out: line(g,m)
    g.fill(m,c);return m
F11=['....CCC....','...CCCCC...','CC.CCCCC.CC','CCCCCCCCCCC','CCCCMMMCCCC','.CCCMMMCCC.','..CCMMMCC..','.CCCCCCCCC.','.CCCC.CCCC.','.CCC...CCC.']
F9=['...CCC...','..CCCCC..','CCCCCCCCC','CCCMMMCCC','CCCMMMCCC','.CCMMMCC.','.CCCCCCC.','.CCC.CCC.','..C...C..']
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
SNAIL=['...CCCC....','.CCCCCCC...','CCKKKKCCC..','CKIIIIKCC..','CKIKKIKCCC.','CKIKIIKCCCC','CKIIIKKCCCC','CCKKKCCCCCC','.CCCCCCCCC.']
def smile(g,x,y,w=4): g.fill(g.rect(x+1,y+1,w-2,1)|{(x,y),(x+w-1,y)},'K')
SCALLOP=['........CCC........','....CCCCCCCCCCC....','..CCCCKCCCCCKCCCC..','.CCCCCKCCCCCKCCCEE.','CCCCCCKCCCCCKCCCEEE','CKCCCCCKCCCKCCEEEKE','CCKCCCCKCCCKCCEEKEE','CCCKCCCKCCCKCCEKEEE','.CCCKCCCKCKCCEKEEE.','..CCCKCCKCKCCKEEE..','...CCCKCCKCCKEEE...','....CCCCCCCCEEE....','......DDDDDDD......','.....DDDDDDDDD.....']
def boards(g,x,y,n,h,w=4,c='W'):
    """a fence of n pointed boards side by side, one line between two"""
    for k in range(n):
        a=x+k*(w+1);m=g.rect(a,y+1,w,h-1)|g.rect(a+1,y,w-2,1);line(g,m);g.fill(m,c)
SUN=['......CCC......','..CC.CCCCC.CC..','.CCCCCCCCCCCCC.','.CCCCCCCCCCCCE.','..CCCMMMMMCCC..','.CCCMMMMMMMCCC.','CCCCMMMMMMMCCCC','CCCCMMMMMMMCCCE','CCCCMMMMMMMCCEE','.CCCMMMMMMMCCE.','..CCCMMMMMCCE..','.CCCCCCCCCCCEE.','.CCCCCCCCCCEEE.','..CC.CCCEE.EE..','......CEE......']
SUN_S=['....CCC....','.CC.CCC.CC.','.CCCCCCCCC.','..CMMMMMC..','CCCMMMMMCCC','CCCMMMMMCCE','CCCMMMMMCEE','..CMMMMMC..','.CCCCCCCEE.','.CC.CCE.EE.','....CEE....']
DUCK=['...YYYY..','..YYYYYY.','..YYKYYOO','..YYYYYOO','...YYYY..','Y.YYYYYY.','YYYYYYYYY','YYYOOOYYY','.YYYOOYYY','..YYYYYY.']
STAR13=['......Y......','.....YYY.....','.....YYY.....','....YYYYY....','YYYYYYYYYYYYY','.YYYYYYYYYYE.','..YYYYYYYEE..','...YYYYYEE...','...YYYYYEE...','..YYYYYYYEE..','..YYYY.YEEE..','..YY.....EE..']
NOTE=['.....WWWWWWWWWWW','.....WWWWWWWWWWW','.....WWWWWWWWWWW','.....WW.......WW','.....WW.......WW','.....WW.......WW','.....WW.......WW','.....WW.......WW','.WWWWWW...WWWWWW','WWWWWWW..WWWWWWW','WWWWWWW..WWWWWWW','WWWWWW...WWWWWW.','.WWWW.....WWWW..']
def speaker(g,x,y,w,h,c,cone='N',cap='Y'):
    """a loudspeaker with a small and a big round cone"""
    m=g.rect(x,y,w,h);line(g,m);g.fill(m,c)
    b=w-2;a=b-2
    for d,yy in ((a,y+2),(b,y+h-b-2)):
        xx=x+(w-d)//2;g.fill(E(xx,yy,d,d,2.1),cone);k=2 if d%2==0 else 3;g.fill(g.rect(xx+(d-k)//2,yy+(d-k)//2,k,k),cap)
GUITAR=['....RRRRR....','....RRRRR....','....RRRRR....']+['.....WWW.....']*9+['..OOOWWWOOO..','.OYOOWWWOOOO.','.OYOOWWWOOOO.','.OOOOWWWOOOO.','..OOKKKKKOO..','..OOKKKKKOO..','.OOOKKKKKOOO.','OYOOOKKKOOOOO','OYOOOOOOOOOOO','OYOOOOOOOOOOO','OOOWWWWWWWOOO','OOOOOOOOOOOOO','.OOOOOOOOOOO.','..OOOOOOOOO..']
def melon(g,cx,cy,r,ang=0,seeds=(),rind='G',band='W',flesh='R',depth=1.0):
    """a half slice with its cut side up; cx, cy the middle of the cut, r its half width"""
    a=math.radians(ang);M={}
    for j in range(int(cy-r)-2,int(cy+r)+3):
        for i in range(int(cx-r)-2,int(cx+r)+3):
            x=i+.5-cx;y=j+.5-cy;u=x*math.cos(a)+y*math.sin(a);v=(-x*math.sin(a)+y*math.cos(a))/depth
            if v>=0 and u*u+v*v<=r*r: M[(i,j)]=math.hypot(u,v)
    line(g,set(M))
    for p,d in M.items(): g.fill({p},rind if d>r-2.1 else band if d>r-3.6 else flesh)
    for x,y in seeds: g.fill({(x,y),(x,y+1)},'K')
    return set(M)
def globe(g,cx,cy,r,cols,ang=20,cap=None):
    """a beach ball: curved panels leaning by ang"""
    a=math.radians(ang);m=disc(cx,cy,r);line(g,m);n=len(cols)
    for i,j in m:
        x=i+.5-cx;y=j+.5-cy;u=x*math.cos(a)+y*math.sin(a);v=-x*math.sin(a)+y*math.cos(a)
        t=u/max(.01,math.sqrt(max(.01,r*r-v*v)));g.fill({(i,j)},cols[min(n-1,max(0,int((t+1)/2*n)))])
    return m
GULL=['.WWWW....','.WWKWW...','OOWWWW...','.WWWWWWW.','.WWWNNNNN','.WWWWNNN.','..WWWWW..','...O.O...']
