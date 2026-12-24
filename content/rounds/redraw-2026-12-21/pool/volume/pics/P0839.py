"""P0839: two plump cherries are a tram: windows round their bellies, four gold wheels, the stems joined over the roof."""
import sys;sys.path.insert(0,__import__('os').path.dirname(__import__('os').path.dirname(__import__('os').path.abspath(__file__))))
from vox import *
CXS=(-1.42,1.42);CYY=2.05;RR=1.72
def pat(P):
    r=np.full(len(P),-1)
    for i,cx in enumerate(CXS):
        o=(P[:,0]<0) if i==0 else (P[:,0]>=0)
        x=P[:,0]-cx;y=P[:,1]-CYY;f=np.degrees(np.arctan2(x,P[:,2]));f=np.where(f>120,f-360,f)
        for a,w in(((-64,31),(5,21)) if i==0 else ((-24,20),(24,20))):
            dx=np.abs(f-a)/w;dy=np.abs(y-.30)/.46;d=np.maximum(dx,dy);k=(dx**4+dy**4)
            r[o&(k<1.0)]=0;r[o&(k>=1.0)&(k<1.0)]=1
        r[o&(np.abs(y+.62)<.13)]=1
    return r
glass=Mat('BS',share=(.45,.55),line='E');cream=Mat('YC',share=(.45,.55),line='E')
red=Mat('ERP',share=(.07,.75,.18),line='E',pattern=pat,subs=(glass,cream),gloss=.12)
lamp=Mat('YC',share=(.4,.6),line='E',small=True);gold=Mat('AY',share=(.3,.7),line='E');hub=Mat('C',line='E',small=True);stem=Mat('MG',share=(.4,.6),line='M');leaf=Mat('MG',share=(.4,.6),line='M');wood=Mat('EA',share=(.5,.5),line='E')
s=Scene(yaw=26,pitch=15)
def cherry(P):
    d=ell(RR,RR*.95,RR)(P);return np.maximum(d,-(ln(P*np.array([1,1.3,1])-np.array([0,RR*1.30,0]))-.52))
b=melt(.30,*[at(cherry,cx,CYY,0) for cx in CXS]);s.add(cut(b,at(box(6,1,6),0,-.42,0)),red)
s.add(at(box(2.55,.16,.95,.12),0,.52,0),wood)
for x in(-2.15,-.85,.75,2.05):
    s.add(at(cyl(.50,.17,.06,axis='z'),x,.42,1.02),gold);s.add(at(ball(.19),x,.42,1.17),hub)
J=(.05,5.1,0)
s.add(tube([(CXS[0],3.35,0),(CXS[0]+.12,4.2,0),(-.7,4.8,0),J],.21,.22),stem);s.add(tube([(CXS[1],3.35,0),(CXS[1]-.15,4.2,0),(.8,4.8,0),J],.21,.22),stem)
s.add(at(ell(1.05,.22,.62),1.2,5.12,.25,rz=6,rx=38),leaf);s.add(at(ball(.3),*J),stem)
for f in(-98,-48): s.add(at(ball(.25),CXS[0]+1.62*math.sin(math.radians(f)),1.30,1.62*math.cos(math.radians(f))),lamp)
# The hand: two true circles; windows, stripe and lamps are laid on them by the ball's own angles, so they bend with it.
from paint import C as Cells
from set04 import setc,stamp
def draw(W=46,H=46):
    c=Cells(W,H);X,Y=c.X,c.Y
    def ball(cx,cy,rx,ry,pit=15):
        nx=(X-cx)/rx;ny=-(Y-cy)/ry;m=nx*nx+ny*ny<=1;nz=np.sqrt(np.clip(1-nx*nx-ny*ny,0,1));p=math.radians(pit)
        y=ny*math.cos(p)+nz*math.sin(p);z=-ny*math.sin(p)+nz*math.cos(p)
        return m,np.degrees(np.arctan2(nx,z)),np.degrees(np.arcsin(np.clip(y,-1,1))),(-.55*nx+.72*ny+.62*nz)/1.098
    # ---- the rail and the frame under the wheels
    rl=c.poly([(3,40.2),(43,36.4),(43,38.4),(3,42.2)]);c.put(rl,'E');c.put(rl&~c.shift(rl,0,-1),'E');c.put(rl&c.shift(rl,0,-1),'A')
    c.put(c.poly([(4,33),(22,30),(40,29.5),(40,34),(22,35.5),(5,37)]),'E')
    # ---- stems
    a=c.line([(13,16.5),(13.6,12),(17,8.6),(22.5,7.2)],3.2);b=c.line([(32,14),(31,10.8),(27.8,8.2),(22.5,7.2)],3.2)
    def cherry(cx,cy,rx,ry,panes):
        m,f,l,v=ball(cx,cy,rx,ry);c.rim(m,'E');c.put(m,'R');c.put(m&(v>.76),'P');c.put(m&(v<-.27),'E')
        st=m&(l<-19)&(l>-29);c.put(st,'Y');c.put(st&(v>.28),'C')
        q=np.zeros(m.shape,bool)
        for f0,f1 in panes: k=m&((np.abs(f-(f0+f1)/2)/((f1-f0)/2))**8+(np.abs(l-17)/15.5)**8<1);q|=k
        fr=(c.grow(q)|(c.shift(q,1,1)|c.shift(q,-1,-1))|(m&(l>1)&(l<35)&(f>panes[0][0])&(f<panes[-1][1])))&m;c.put(fr,'C');c.put(q,'B')
        for f0,f1 in panes: k=q&(f>f0)&(f<f1);x0=X[k].min();y0=Y[k].min();c.put(k&((X-x0)+(Y-y0)<4.2),'S')
        c.put(c.ell(cx+.3,cy-ry*.93,3.2,1.5)&(Y>cy-ry-1),'E')
    cherry(32,21.5,10.,9.5,[(-54,-25),(-13,16),(28,60)])
    c.rim(b,'M');c.put(b,'G');c.put(b&~c.shift(b,-1,0),'M')
    cherry(13,24,10.6,10.,[(-74,-18),(-7,23),(34,64)])
    c.rim(a,'M');c.put(a,'G');c.put(a&~c.shift(a,-1,-1),'M')
    leaf=c.poly([(22,7.2),(24.2,3.6),(28.5,1.6),(34,1.8),(42.5,3.4),(37.5,6.2),(32,7.2),(27,7.4)],smooth=6)
    c.rim(leaf,'M');c.put(leaf,'G');c.put(leaf&~c.shift(leaf,0,-1),'M');c.put(c.line([(24,6),(29,4.6),(38,4.2)],1.)&leaf,'M')
    for x,y in((3.6,29.8),(9.8,31.2)): q=c.ell(x,y,1.6,1.6);c.rim(q,'E');c.put(q,'C');c.put(q&(X+Y>x+y+1),'Y')
    # ---- the wheels
    for x,y in((37,33),(28.6,33.8),(18.5,35.8),(9.5,37)):
        w=c.ell(x+.8,y-.2,3.3,3.5);c.rim(w,'E');c.put(w,'A');w=c.ell(x,y,3.3,3.5);c.put(w,'Y')
        c.put(w&~c.ell(x-.8,y-.8,3.3,3.5),'A');c.put((np.abs(X-x)<1.1)&(np.abs(Y-y)<1.1),'E');c.put(w&c.ell(x-1.5,y-1.9,1.2,.8,-40),'C')
    return trim(c.rows())
LEAF="""
____________________________________________
________________________MMMMMMMMMMMM________
_______________________MGGGGGGGGGGGGMMM_____
______________________MGGGGGGGGGGGGGGGGMM___
______________________MGGGMMMMMMMMMMMGGM____
__________________MMMMMGMMGGGGGGGGGGMMM_____
________________MMGGGMMMGGGGGGGGMMMM________
................................_____.......
"""
FIX="""C 7-8,15 6-7,16 26-27,14 25,15 11,26 18,26 E 23,26 21,28 21,29 27,29 31,29 6,32 12,32 Y 8,33 _ 42,36 E 5,37 15,37 25,35 26,36 34,35 7,39 11,39 A 8-10,39 E 9,40 Y 10,31 E 23,28 23-24,29 14-15,38 _ 3-5,40 3-9,41 42,37 41-42,38 M 32,7 R 7,32"""
def hand():
    g=[list('.'+r+'.') for r in draw()];stamp(g,0,0,LEAF);return setc([''.join(r) for r in g],FIX)
ART='\n'.join(hand())
if __name__=='__main__': run('P0839',s,40,40,art=ART)
