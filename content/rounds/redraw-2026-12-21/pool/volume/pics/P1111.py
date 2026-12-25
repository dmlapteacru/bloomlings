"""P1111: a big orange oak leaf, its lobes puffed like cushions, a fat golden acorn tucked against its lower corner."""
import sys,os;sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))
from vox import *
leaf=Mat('AOY',share=(.18,.60,.22),line='E');vein=Mat('E',line='E',small=True);nut=Mat('OYC',share=(.30,.55,.15),line='E',gloss=.12)
capm=Mat('EAZ',share=(.2,.55,.25),line='E');stem=Mat('EA',share=(.5,.5),line='E')
s=Scene(yaw=0,pitch=0)
LO=[(1.00,.05,.46,30),(1.55,1.20,.56,30),(1.75,2.60,.62,30),(1.25,3.95,.56,34)]
def cushion(x,y,r,a,k): return at(ell(1.05,r,.42),k*x*.80,y,.0,rz=k*a)
lob=[cushion(x,y,r,a,k) for x,y,r,a in LO for k in(-1,1)]+[at(ell(.72,.95,.42),0,5.05,0)]
core=at(ell(.72,3.1,.40),0,2.3,0)
G=dict(x=-2.3,y=-2.5,z=0,rz=-42)
def bend(f): return lambda P:f(np.stack([P[:,0]-.12*np.sin(P[:,1]*.6),P[:,1],P[:,2]+.38*np.abs(P[:,0])],-1))
body=melt(.30,core,*lob)
groove=join(cap((0,-1.,.52),(0,5.2,.52),.20,.12),*[cap((0,y-.55,.50),(k*(x+.25),y+.45,.50),.14,.09) for x,y,r,a in LO for k in(-1,1)])
s.add(at(bend(cut(body,groove)),**G),leaf)
s.add(at(bend(join(cap((0,-2.0,.1),(0,-.6,.18),.24,.2),cap((0,-.6,.26),(0,5.0,.24),.15,.09))),**G),stem)
A=dict(x=2.00,y=-2.35,z=1.3,rz=26,ry=-10)
s.add(at(turned([(.12,-1.65),(.55,-1.3),(1.06,-.55),(1.20,.2),(1.0,.6)],.1),**A),nut)
s.add(at(ell(1.42,.74,1.42),**{**A,'x':A['x']-.36,'y':A['y']+.74}),capm)
s.add(at(cap((0,1.3,0),(.15,1.9,0),.22,.24),**A),stem)
LOBES=[(.20,(8.6,8.4),3.3,(62,62)),(.40,(13.2,12.6),4.0,(58,58)),(.61,(14.0,13.6),4.3,(56,56)),(.80,(10.2,10.0),3.6,(52,52))]
def paint():
    """The leaf in cells: along its bent midrib, lobe by lobe, each lobe a cushion with its own light; the acorn over its lower edge."""
    from hand06 import C,near,smooth,L
    c=C(42,42)
    mid=smooth([(6.0,36.5),(12.5,28.5),(19.5,20.5),(26.8,12.0),(34.0,3.6)],12)
    def p(t):
        i=t*(len(mid)-1);k=min(int(i),len(mid)-2);q=mid[k]+(mid[k+1]-mid[k])*(i-k);d=mid[min(k+1,len(mid)-1)]-mid[k];return q,d/np.hypot(*d)
    best=np.full(c.X.shape,9.);val=np.zeros(c.X.shape);veins=[]
    def lobe(a,b,r0,r1,bias):
        d,T,V=near(c,np.linspace(a,b,8));r=r0+(r1-r0)*T**.6;k=d/r;g=(V@L)/r+bias;m=k<best;best[m]=k[m];val[m]=g[m]
    for tt,l,r,ang in LOBES:
        for k in(-1,1):
            q,d=p(tt);n=np.array([d[1],-d[0]])*-k;w=math.radians(ang[k>0]);v=d*math.cos(w)+n*math.sin(w);ll=l[k>0];lobe(q,q+v*(ll-r),2.6,r,0 if k<0 else -.18);veins.append((q-d*.6,q+v*(ll-r+.6),k))
    q,d=p(.90);lobe(q-d*4,q+d*1.2,2.8,3.6,0)
    d,T,V=near(c,mid[7:-8]);m=(d/2.6<best);best[m]=(d/2.6)[m];val[m]=.0
    allm=best<=1;c.put(allm,'O');c.put(allm&(val>.36),'Y');c.put(allm&(val<-.62),'A')
    for a,b,k in veins: c.put(near(c,[a,b])[0]<.55,'A' if k<0 else 'E',allm)
    c.rim(allm,'E');md=near(c,mid[2:-5])[0]<.8;c.put(C.shift(md,1,1),'Y',allm);c.put(md,'E',allm)
    st=[(1.9,40.2),(4.0,38.6),(8.0,34.2)];c.put(near(c,smooth(st))[0]<2.0,'E');c.put(near(c,smooth([(x+.1,y-.3) for x,y in st]))[0]<.85,'A')
    # the acorn: its axis leans, the cap up at the left
    ax=np.array([math.sin(math.radians(-28)),-math.cos(math.radians(28))]);o=np.array([31.6,30.6]);u=(c.X-o[0])*-ax[1]+(c.Y-o[1])*ax[0];v=(c.X-o[0])*ax[0]+(c.Y-o[1])*ax[1]   # u across, v up towards the cap
    half=np.where(v>-1,7.0,7.0*np.sqrt(np.clip(1-((-1-v)/8.6)**2,0,1))**1.15);nut=(np.abs(u)<=half)&(v>-9.6)&(v<4)|((np.abs(u)<1.0)&(v>-10.8)&(v<-8))
    capm=((u/8.6)**2+((v-3.2)/(np.where(v>3.2,5.0,2.6)))**2<=1);st=near(c,[o+ax*7.5,o+ax*10.6+np.array([1.2,0])])[0]<1.5
    whole=nut|capm|st;c.put(C.shift(whole,-1,1)&allm&(v<5),'A');c.rim(whole,'E')
    un=u/np.maximum(half,1);c.put(nut,'Y');c.put(nut&(un>.45),'O');c.put(nut&(un>.82),'A');c.put(nut&(un<-.35)&(un>-.72)&(v<-1.5)&(v>-6),'C')
    rim=c.rim(capm,'E');c.put((C.shift(rim|capm,0,1)|C.shift(rim|capm,1,1))&nut&~rim&~capm,'O')
    c.put(st,'A');c.put(st&(u<.3),'Z');lit=((u+2.6)/5.6)**2+((v-4.8)/3.0)**2<=1;c.put(capm,'A');c.put(capm&lit,'Z');c.put(capm&(u>6.4),'E')
    pe=np.array([-ax[1],ax[0]])
    for a in range(-4,5):
        for b in range(-1,4):
            x,y=o+pe*(4.3*a+2.15*(b%2)-.6)*(1-.05*b)+ax*(1.5+2.5*b);x,y=int(x),int(y)
            for q in((x,y),(x+1,y)):
                if 0<=q[0]<42 and 0<=q[1]<42 and capm[q[1],q[0]]: c.g[q[1],q[0]]='A' if c.g[q[1],q[0]]=='Z' else 'E'
    return c.rows()
ART="""
.........................EEEE...........
........................EYYYYE..........
.......................EYYYYOOEEE.......
..................EEEE.EYYYOOOEYYE......
.................EYYYYEYYOAOOOYYYOE.....
................EYYYYOAOOOOAOYYYEOOE....
...............EYYYYOOOAOOOAOYYEOOOE....
...............EYYYOOOOOAOOAOYEEOOOE....
...............EYYOOAOOOOOOAOOEEYYOEEE..
...............EOOOOAOOOOOOAOEEYYOYYYOE.
...............EOOOOAOOOOOOAEEYYYYOOOOE.
............EEEEEOOOAOOOOOOEEEEEEEEEOAE.
...........EYYYYEOOOOAOOOOEEYYOOOOOOAAE.
..........EYYYYOOEOOOAOOOEEYYOOOOOOAAAE.
.........EYYYYOOOOAOOOAOOEEYYAAAAAAAAE..
.........EYYOOAOOOOAOOAOEEYYYYYYYOEEE...
.........EYOOOAOOOOOOOAEEYYYOOOOOOOOE...
.........EOOOOAOOOOOOOEEYYOOOOOOOOOAE...
..........EOOOAOOOOOOEEEEEEEEEEEEOAAE...
..........EOOOAOOOOOEEYYOOOOOOOOOAAAE...
...........EOOOAOOOEEYYOOEEOOOOOAAAAE...
...........EOOOAOOEEYYOOEZAEAAAAAAE.....
.......EEEEEOOOAOOEEYYOOOEZAEEEEEE......
......EYYYYEEOOAOEEYYOOAEEZZZZAAAAEEE...
.....EYYYOOOAOOOEEYYOOAEZZZZZZAEEAAAAEE.
.....EYYAOOOAOOEEEEEEEEEZZZAAZZAAAEEAEE.
.....EYOOAOOOOEEYYOOOAEZZZZZZZAAAAAAAEE.
.....EOOOAOOOEEYYOOOOAEZZAAZZZAEEAAAEEE.
......EOOAOOEEYYOOOOAAEZZZZAAZAAAAEEOOE.
......EOOOAEEYYOOOOOAEZZZZZZAAAEEEOOOAE.
.......EOAEEYYOOOOAEEZZAAZZAAEEOOOOOOOAE
.......EOEEYYOOOOOAEEZZZZAAEEOOOOYYYOOAE
......EOEEYYEEEEOAAE.EAAAAEEOOOYYYYYOOAE
......EEEYYOOOOOAAE...EEEEEOOYYYYYYYOOAE
......EAEYOOAAAAAE......EYYYCCYYYYYYOOAE
.....EAAEEEEEEEEE........EYYCCCYYYYYOOAE
....EAAEE................EYYYCCYYYYYOOAE
...EAAEE..................EYYYYYYYYYOAE.
..EAAEE....................EYYYYYYYOOAE.
.EAAEE......................EEYYYYOOAE..
EAAAEE........................EEYOOAE...
EEEEE...........................EEEE....
"""
if __name__=='__main__':
    if 'paint' in sys.argv:
        from hand06 import show
        r=trim(paint());show(r);save('P1111',r)
    else: run('P1111',s,39,39,art=ART)
