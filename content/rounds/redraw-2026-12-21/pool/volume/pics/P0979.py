"""P0979: a volcano of three fat plasticine rolls on a golden board; short orange lava drips, and a thick pink rope curls up out of the crater like smoke."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from setfx import *
from vox import trim,save
def paint():
    c=P(46,48);X,Y=c.X,c.Y
    # the modelling board seen from the front and above: a yellow top, one even brown edge
    top=c.poly([(6.2,29.6),(36.4,29.6),(41.8,39.6),(1.6,39.6)]);body=top|c.shift(top,0,1);c.rim(body,'A');c.put(body,'A');c.put(top,'Y')
    c.put(c.poly([(24,30),(35,31.0),(36.0,34),(30.4,38.6),(12,38.8)],6)&top,'O')
    def roll(cx,cy,R,r,ramp,at):
        """A fat ring of plasticine lying flat: its axis an ellipse, its light a tube's."""
        q=np.linspace(0,2*np.pi,80);f=np.stack([cx+R*np.cos(q),cy+R*.30*np.sin(q)],-1)
        m=(near(c,f)[0]<=r)|c.ell(cx,cy,R,R*.30);u=np.clip((X-cx)/(R+.01),-1,1);yc=cy+R*.30*np.sqrt(1-u*u)
        ny=np.clip((Y-yc)/r,-1,1);nx=np.clip((X-cx)/(R+r),-1,1);nz=np.sqrt(np.clip(1-ny*ny-nx*nx*.8,0,1));w=nx*L3[0]*1.0+ny*L3[1]+nz*L3[2]
        c.rim(m,ramp[0]);tones(c,m,w,ramp,at);return m
    roll(20.0,29.8,10.6,4.4,'VB',(-.36,));roll(20.0,23.8,7.8,4.0,'VH',(-.32,));roll(20.0,18.4,5.6,3.6,'VB',(-.36,))
    c.put(c.line([(6.6,28.8),(8.4,30.8),(11.0,32.0)],1.6),'W');c.put(c.line([(9.4,22.6),(10.6,24.2)],1.5),'W')
    # the lava over the rim, three drips of different lengths
    lava=c.ell(20.0,15.6,6.6,2.9)
    for pts,w in(([(15.0,16.6),(14.2,18.0),(14.0,19.2)],3.0),([(19.6,17.6),(20.0,23.6)],3.4),([(25.0,16.8),(26.2,19.0),(26.5,20.8)],3.0)): lava|=c.line(pts,w)
    al=c.grow(lava);sh=c.shift(al,1,1)&~al&(Y>20);c.g[sh&((c.g=='B')|(c.g=='H'))]='V'
    c.rim(lava,'R');c.put(lava,'O');c.put(lava&~c.shift(lava,1,1),'Y')
    mo=c.ell(20.0,15.1,4.9,1.6);c.put(mo,'A')
    # the rope: out of the mouth, up and over in an open curl, tapering to a loose end
    m,v,T=ntube(c,[(19.4,15.8),(18.0,12.8),(20.2,10.8),(25.0,10.0),(28.4,7.4),(27.8,4.0),(23.8,2.6),(19.8,4.2)],4.7,2.8,20)
    m&=~(c.ell(20.0,21.4,9,4.8));c.rim(m,'R');tones(c,m,v,'RPW',(-.28,.95))
    # a spare ball of plasticine on the board
    m=c.ell(36.0,35.5,2.6,2.6);c.rim(m,'R');tones(c,m,nell(c,36.0,35.5,2.6,2.6),'RPW',(-.05,.93))
    return c
HAND=[
 # one long glint along the rope, and its loose end
 (2,22,'WW'),(3,20,'WW'),(4,19,'WP'),(7,19,'.'),(8,26,'P'),(9,21,'WWWP'),(10,18,'WWWP'),(11,17,'WWP'),(12,16,'W'),
 # the rolls between the drips
 (21,16,'B'),(21,22,'B'),(22,12,'V'),(23,16,'V'),(29,11,'V'),(40,16,'YYYYY'),(14,13,'.R'),
]
if __name__=='__main__':
    r=trim(paint().rows());r=['.'*(len(r[0])+2)]+['.'+q+'.' for q in r]+['.'*(len(r[0])+2)]
    r=save('P0979',patch(r,HAND));zoom(r,os.environ.get('O','fxold/P0979-z.png'))
