"""P0965: a yellow hard hat standing on its brim, its peak to the lower left, three ribs over the shell; three big flowers grow out of its open top."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from setfx import *
from vox import trim,save
import math
def paint():
    c=P(50,56);Y_,Pi_,K_=[float(x) for x in os.environ.get('V','32 13 5.6').split()];v=View(Y_,Pi_,K_,25.0,40.5)
    A,B,D=2.8,2.95,2.4;TOP=2.66;T=np.linspace(0,2*np.pi,73)
    Q=lambda y,b=B:np.clip(1-np.clip(y/b,0,1)**2.7,0,1)**(1/2.2)                  # the shell: rounder shoulders than an ellipsoid's
    def sec(y,g=0): q=Q(y);return v(np.stack([(A+g)*q*np.cos(T),np.full(73,y),(D+g)*q*np.sin(T)],-1))
    dome=np.zeros(c.X.shape,bool)
    for y in np.linspace(0,TOP,40): dome|=c.poly(sec(y))
    f=lambda x:np.clip((-x-1.2)/2.8,0,1)**1.5
    bx=np.where(np.cos(T)<0,3.85,3.15)*np.cos(T);bz=2.7*np.sin(T)
    up=v(np.stack([bx,.12-.55*f(bx),bz],-1));dn=v(np.stack([bx,-.30-.55*f(bx),bz],-1))
    top=c.poly(up);brim=top|strip(c,up,dn)|c.poly(dn)
    c.put(brim,'O');c.put(top,'Y');c.rim(brim,'A');c.put(brim&~c.shift(brim,1,1),'C')
    c.rim(dome,'A');q=v([[0,.9,0]])[0];w=nell(c,q[0],q[1]+1.5,15.6,18.0)
    tones(c,dome,w,'OY',(.22,))
    def rib(z,w_,h):
        t=np.concatenate([np.linspace(0,TOP*.8,22),np.linspace(TOP*.8,TOP+.14,22)[1:]])
        def cur(z,h): u=Q(t,B+h*.6)**2-(z/(D+h))**2;return v(np.stack([-(A+h)*np.sqrt(np.clip(u,0,1)),t,np.full(43,z)],-1)[u>0])
        a,b=cur(z-w_,h),cur(z+w_,h);d=cur(z+w_,-.05);n=min(len(a),len(b),len(d));a,b,d=a[:n],b[:n],d[:n];return strip(c,a,b),strip(c,b,d),a,b
    for z,w_,h in((0,.46,.36),(1.35,.22,.26)):
        face,wall,a,b=rib(z,w_,h);m=face|wall
        c.put(wall,'O');c.put(face,'Y');c.rim(m&~dome,'A')
        e=c.shift(m,1,0)&dome&~m;c.g[e]='A'
        c.put(c.line(a[2:-2]+np.array([.9,.3]),1.0,smooth=0)&face,'C')
    s=c.poly(sec(TOP));c.put(s,'A')
    def leaf(x,y,a,b,r,flip=1):
        t=np.radians(r);d=np.array([np.cos(t),np.sin(t)]);n=np.array([-d[1],d[0]]);p=np.array([x,y])
        m=c.poly([p-d*a,p-d*a*.35+n*b,p+d*a*.4+n*b*.75,p+d*a,p+d*a*.4-n*b*.75,p-d*a*.35-n*b],6);c.rim(m,'N');c.put(m,'G')
        c.put(c.line([p-d*a*.9,p+d*a*.55],1.0,smooth=0)&m,'N');return m
    ox,oy=v([[0,TOP,0]])[0]
    for a,b in(((ox-2,oy+.5),(ox-7,oy-7)),((ox+2,oy+.5),(ox+8,oy-7)),((ox,oy+.5),(ox,oy-9))): c.put(c.line([a,b],3.0),'N');c.put(c.line([a,b],1.1),'G')
    leaf(ox-3.0,oy-1.6,3.4,2.0,215);leaf(ox+3.6,oy-1.6,3.6,2.1,-35)
    def flower(x,y,a0,dk,bd,r=2.5,q=3.15):
        P_=[(x+q*math.sin(math.radians(a0+72*i)),y-q*math.cos(math.radians(a0+72*i))) for i in range(5)];E=[c.ell(u,w,r,r) for u,w in P_]
        al=np.any(E,0);c.rim(al,dk);c.put(al,bd)
        for i in range(5):
            a=math.radians(a0+72*i+36);c.put(c.line([(x+2.0*math.sin(a),y-2.0*math.cos(a)),(x+5.4*math.sin(a),y-5.4*math.cos(a))],1.0),dk,al)
        for i,(u,w) in enumerate(P_):
            u+=.10*(u-x);w+=.10*(w-y);U,W_=int(u-1.2),int(w-1.2);c.put((((c.X.astype(int)-U)+(c.Y.astype(int)-W_))<2)&(c.X>U)&(c.Y>W_)&(c.g==bd),'C')
        m=c.ell(x,y,1.6,1.6);c.rim(m,dk);c.put(m,'Y');c.put(m&~c.shift(m,-1,-1),'O')
    flower(int(ox)-9.5,int(oy)-5.5,-14,'R','P');flower(int(ox)+10.5,int(oy)-6.5,16,'R','P');flower(int(ox)+.5,int(oy)-11.5,0,'N','B')
    return c
HAND=[
 # two leaves behind the flowers
 (3,12,'NN'),(4,11,'NGGN'),(5,11,'NGGGN'),(6,12,'NGNGN'),(7,13,'NGN'),
 (1,31,'NN'),(2,29,'NNGGN'),(3,28,'NGGGN'),(4,28,'NGNGN'),(5,29,'NGGN'),(6,29,'NGN'),
 # stem and blades between the flowers, the earth, the lip of the opening
 (8,16,'N'),(12,26,'N'),(13,18,'NGNNGNNGN'),(14,17,'RNGGNGNGGN'),(15,18,'NGGNGNGGNRR'),(16,17,'RNGGNGNGGNR'),(17,17,'NGGGNGNGGGNN'),(18,16,'ANGGNNGNNGGNAA'),
 (19,13,'AAAAANNAANAANNAAAAA'),(20,11,'ACYAAAAAAAAAAAAAAYYYYA'),(21,10,'ACCYOOOAACCCCCCCCYYYYYYA'),
 # the ribs run up to the lip and down to the brim
 (22,21,'CCYOOOA'),(23,19,'CCYOOOA'),(25,8,'YCY'),(27,7,'YCY'),(31,6,'YCY'),(32,6,'YCY'),(33,6,'YCY'),(34,6,'YCY'),(35,6,'YCYOO'),(36,6,'AAAAAAYCY'),(37,7,'YYYYYAAAAAA'),(38,12,'YYYYYY'),(39,3,'YYYYYYYYY'),(40,2,'Y'),
 # the shine on the shell
 (25,26,'CCC'),(26,25,'CCC'),(27,24,'CC'),(28,23,'CC'),
]
if __name__=='__main__':
    r=trim(paint().rows());r=['.'*(len(r[0])+2)]+['.'+q+'.' for q in r]+['.'*(len(r[0])+2)]
    r=save('P0965',patch(r,HAND));zoom(r,os.environ.get('O','fxold/P0965-z.png'))
