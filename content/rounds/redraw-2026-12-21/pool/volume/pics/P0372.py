"""P0372: three wind-up party poppers on parade, the leader in front: striped cones, golden rims and keys, one fat spring and a shoe each, paper ribbons and confetti flying out.
The model (hi) set the forms and the light; the cells are laid out in paint() from small hand-drawn sprites and finished by hand in ART."""
import sys,os;sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))
from vox import *
gold=Mat('AOY',share=(.2,.3,.5),line='E');steel=Mat('NW',share=(.35,.65),line='N');boot=Mat('ERP',share=(.2,.6,.2),line='E');dark=Mat('E',line='E');eye=Mat('J',line='J')
red=Mat('ERP',share=(.15,.60,.25),line='E');blue=Mat('NB',share=(.35,.65),line='N');green=Mat('MG',share=(.35,.65),line='M');white=Mat('W',line='E');Gd=Mat('OY',share=(.3,.7),line='E')
s=Scene(yaw=0,pitch=14)
def popper(x,y,z,k,mat,tilt,rib):
    T=lambda f,X=0,Yy=0,Z=0,**q:at(at(f,X,Yy,Z,**q),x,y+1.6*k,z,rz=tilt,s=k)      # the cone leans about its tip
    B=lambda f,X=0,Yy=0,Z=0,**q:at(at(f,X,Yy,Z,**q),x,y,z,s=k)
    def pat(P):
        q=local(x,y+1.6*k,z,rz=tilt,s=k)(P);return np.where((q[:,1]*2.1+np.arctan2(q[:,0],q[:,2])*1.2)%2.2<1.0,0,-1)
    m=Mat(mat.ramp,share=mat.share,line=mat.line,pattern=pat,subs=(white,))
    s.add(T(cone(.40,1.32,1.2,.08),0,1.3),m)
    s.add(T(torus(1.30,.21,'y'),0,2.5),gold);s.add(T(cyl(1.2,.05),0,2.45),dark)
    s.add(T(ell(.52,.24,.52),0,.05),gold)
    for i in range(3): s.add(B(torus(.36,.17,'y'),0,.66+.36*i,0),steel)
    s.add(B(melt(.2,ell(.46,.42,.5),at(ell(.80,.32,.5),-.35,-.08,0)),0,.30,0),boot)
    s.add(T(cap((.6,.95,0),(1.35,.55,0),.14),0,0),gold)
    for d in(-1,1): s.add(T(at(torus(.30,.17,'z'),0,d*.42,0),1.60,.45,0,rz=-28),gold)
    for c,pts in rib: s.add(T(tube(pts,.24,.2)),c)
def rib(a,b,c): return [(a,[(-.4,2.4,.3),(-.8,3.3,.4),(-1.5,3.6,.4),(-1.9,3.1,.4)]),(b,[(.1,2.4,0),(.0,3.5,0),(-.4,4.2,0),(-1.0,4.2,0)]),(c,[(.6,2.4,.2),(.9,3.2,.2),(1.5,3.5,.2),(1.8,3.0,.2)])]
popper(.1,-1.6,2.0,1.35,blue,2,rib(red,green,Gd));popper(-2.5,.75,0,.95,red,4,rib(blue,green,Gd));popper(2.9,.75,0,.95,green,4,rib(red,blue,Gd))
RIM="""
......EEEEEEEEE......
..EEEEYYYYYYYYYEEEE..
.EYYYEEEEEEEEEEEYYYE.
EYYEEEEEEEEEEEEEEEYOE
EYYYEEEEEEEEEEEEEYOOE
.EYYYYYYYYYYYYOOOOOE.
..EEYYYYYYYYYOOOOEE..
....EEEEEEEEEEEEE...."""
RIM2="""
....EEEEEEE....
..EEYYYYYYYEE..
.EYYEEEEEEEYOE.
EYYYEEEEEEEYOOE
.EYYYYYYOOOOOE.
..EEEEEEEEEEE.."""
TIP="""
.EEEEEEE.
EYYYYYOOE
.EEEEEEE."""
TIP2="""
EYYYOOE
.EEEEE."""
SPRING="""
..NNNNN..
NWWWWWBBN
..NNNNN..
NWWWWWBBN
..NNNNN..
NWWWWWBBN
..NNNNN.."""
SPRING2="""
.NNNNN.
NWWWBBN
..NNN..
NWWWBBN
..NNN.."""
SHOE="""
....EEEEEEE..
..EEPPPPRRRE.
.EPPPPRRRRRRE
.ERRRRRRRRRRE
..EEEEEEEEEE."""
SHOE2="""
...EEEEE.
.EEPPRRRE
ERRRRRRRE
.EEEEEEE."""
KEY="""
.....EEEEE.
....EYYYYOE
....EYEEYOE
....EYYYYOE
EEEEEEYYOE.
YYYYYYYOE..
OOOOOYYOE..
EEEEEEYYOE.
....EYYYYOE
....EYEEYOE
....EYOOOOE
.....EEEEE."""
KEYL="""
.EEEE.
EYYYOE
EYEYOE
.EYYOE
..EYYY
.EYYOE
EYEYOE
EYOOOE
.EEEE."""
KEYR="""
.EEEE.
EYYYOE
EYEYOE
EYYOE.
YYYE..
EYYOE.
EYEYOE
EYOOOE
.EEEE."""
def paint():
    """The parade laid out by hand from small sprites: a follower on either side behind, the leader in front."""
    g=[['.']*42 for _ in range(42)]
    def stamp(sp,x,y):
        for b,r in enumerate(sp.strip().split()):
            for a,q in enumerate(r):
                if q!='.' and 0<=x+a<42 and 0<=y+b<42: g[y+b][x+a]=q
    def cone(cx,y,ws,ramp,strp,line,per,step,ph,sh,plain=0):
        for b,w in enumerate(ws):
            h=w//2;g[y+b][cx-h-1]=line;g[y+b][cx+h+1]=line
            for a in range(-h,h+1):
                bow=1.3*(1-(a/(h+.6))**2);st=(a-step*(b-bow)+ph)%per<per*.46 and b-bow>=plain-1.2;dark=a>h-sh
                g[y+b][cx+a]=(strp[0] if dark else strp[1]) if st else (ramp[0] if dark else ramp[1])
    def ribbon(x0,y0,n,amp,wl,ph,w,cols):
        """A paper ribbon going up from (x0, y0): its two sides show in turn, a light one and a dark one."""
        for b in range(n):
            q=2*math.pi*(b+ph)/wl;x=int(round(x0+amp*math.sin(q)));c=cols[1] if math.cos(q)>-.25 else cols[0];ww=w if b<n-1 else w-1
            for a in range(ww): g[y0-b][x+a]=c
    def follower(cx,y,ramp,strp,line,key,keyx,rib):
        stamp(SHOE2,cx-6,y+18);stamp(SPRING2,cx-3,y+15);stamp(key,keyx,y+8)
        cone(cx,y+5,(11,11,9,9,7,7,5,5),ramp,strp,line,7,1.5,0,2);stamp(TIP2,cx-3,y+13);stamp(RIM2,cx-7,y)
        for q in rib: ribbon(*q)
    follower(8,4,'ER','WW','E',KEYL,0,[(4,7,7,1.3,8,0,2,'NB'),(9,7,7,1.2,8,4,2,'MG')])
    follower(33,4,'MG','OY','M',KEYR,36,[(29,7,7,1.3,8,0,2,'RP'),(34,7,7,1.2,8,4,2,'NB')])
    stamp(SHOE,14,37);stamp(SPRING,17,33);stamp(KEY,25,26)
    cone(21,20,(15,15,13,13,11,11,9,9,7,7,5),'NB','BW','N',10,1.9,2,2);stamp(TIP,17,31);stamp(SHOE,14,37);stamp(RIM,11,13)
    for q in((16,17,12,1.5,9,1,3,'RP'),(20,17,14,1.4,9,5,3,'MG'),(24,17,12,1.5,9,1,3,'NB')): ribbon(*q)
    for x,y,q in((1,1,'Y'),(13,1,'R'),(17,0,'B'),(26,0,'P'),(38,1,'Y'),(31,0,'G')):
        for a in(0,1):
            for b in(0,1): g[y+b][x+a]=q
    return [''.join(r) for r in g]
ART="""
..............RR.......PP......GG......YY.
...B.......G..RR..BB...PP...PP.GG..B...YY.
...NN.....GG......BB........RR.....BB.....
YY..NN...GG....RR........GG..RR...BB......
YY...NNEGGEE...RRR..YY..GGG...RREBBEE.....
...EEBBYGGYYEE..RRR.YY.GGG..EEPPYBBYYEE...
..EYYBBEMMEEYOE.RRR....GGG.EYYPPENNEEYOE..
.EYYBBEEEMMEYOOE.PPP..MMM.EYYPPEEENNEYOOE.
..EYYYYYYOOOOOE..PPP..MMM..EYYYYYYOOOOOE..
..EEEEEEEEEEEEE..PPP..MMM..MEEEEEEEEEEEM..
..EWWRRRWWWWPPE.PPP....MMM.MYYGGGYYYYOOM..
...EWWRRRRWWPE.RRR......GGG.MYYGGGGYOOM...
.EEEPWWWRRRREE.RRR..BB..GGG.MGYYGGGGMMMEE.
EYYYEPRWWWRRE..RRREEBBEEGGG..MGYYYGMMMYYOE
EYEYERRRWWWWEEERRRYYYYYYGGGEEEGGYYYOOMEYOE
.EYYOEWRRRWEEYYYPPPEEEEMMMEYYYEGGGOOMYYOE.
..EYYEWWRRREYYEEEPPPEEMMMEEEEYOEGGMMMYYE..
.EYYOEYYYOOEYYYEEPPPEEMMMEEEYOOEYYOOEYYOE.
EYEYOEEEEEE.EYYYYYYYYYYYYOOOOOEEEEEEEYEYOE
EYOOOENNNNN..EEYYYYYYYYYOOOOEE.NNNNNEYOOOE
.EEEENWWWBBN.NBEEEEEEEEEEEEENNNWWWBBNEEEE.
.......NNN...NWBBBBWWWWWBBBNNN..NNN.......
.....NWWWBBN..NWWBBBBWWWWWBNN.NWWWBBN.....
...EEPPRRRE...NWWWBBBBBWWWBBNEPPRRRE......
..ERRRRRRRE....NBWWWBBBBBNNNERRRRRRE......
...EEEEEEE.....NBBWWWBBBBNNNEEEEEEE.......
................NBBWWWWBNNN...EEEEE.......
................NBBBWWWWBBN..EYYYYOE......
.................NWBBBWBBN...EYEEYOE......
.................NWBBBBNNN...EYYYYOE......
..................NWWBNNNEEEEEEYYOE.......
..................EEEEEEEYYYYYYYOE........
.................EYYYYYOOEOOOOYYOE........
..................EEEEEEEEEEEEEYYOE.......
.................NWWWWWBBN...EYYYYOE......
...................NNNNN.....EYEEYOE......
.................NWWWWWBBN...EYOOOOE......
..................EEEEEEE.....EEEEE.......
................EEPPPPRRRE................
...............EPPPPRRRRRRE...............
...............ERRRRRRRRRRE...............
................EEEEEEEEEE................
"""
if __name__=='__main__':
    if 'paint' in sys.argv:
        from hand06 import show
        r=trim(paint());show(r);save('P0372',r)
    else: run('P0372',s,40,38,art=ART)
