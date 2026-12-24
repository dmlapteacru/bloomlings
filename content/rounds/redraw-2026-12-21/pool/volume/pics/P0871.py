"""P0871: two stone gate posts with balls, the pink leaves open towards us; between them the big orange sun half sunk in the sea."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from setfx import *
from vox import trim,save
def paint():
    c=P(42,40);X,Y=c.X.astype(int),c.Y.astype(int);cx,hz=21.0,19;mid=(X>=12)&(X<=29)
    # the sun half sunk in the sea
    sun=c.ell(cx,hz+.6,11.6,11.9)&(Y<hz)&mid;c.rim(sun,'E');c.put(sun,'O');c.put(sun&c.ell(cx-3.6,hz-6.4,5.6,4.4,-25),'Y');c.put(sun&~c.ell(cx-2.2,hz-1.6,10.6,12.2),'R')
    c.put(mid&(Y>=hz)&(Y<29),'B')
    for y,a,b,l in ((20,15,26,'O'),(22,18,25,'Y'),(24,17,22,'O'),(26,20,24,'Y')): c.g[y,a:b+1]=l
    # the ground and the path
    g=(Y>=31)&(Y<=36)&(X>=1)&(X<=40);c.put(g,'G');c.rim(g,'E');c.put((Y==29)&mid,'E');c.put((Y==30)&mid,'G')
    for y in range(30,37):
        h=3+(y-29)//2;c.g[y,21-h:21+h]='C';c.g[y,20+h-(y>33):21+h]='Z'
    def post(x):
        """x: the shaft's left outline."""
        for y in range(13,30): c.g[y,x:x+9]=list('ECCCCCZZE')
        for y in (13,17,21,25): c.g[y,x+1:x+6]='Z'
        for y,t in ((29,'ECCCCCCCZZE'),(30,'EZZZZZZZZZE'),(31,'ECCCCCCCZZE'),(32,'ECCCCCCCZZE'),(33,'ECCCCCCZZZE'),(34,'EEEEEEEEEEE'),(8,'.ECCCCCCZE.'),(9,'ECCCCCCCZZE'),(10,'ECCCCCCCZZE'),(11,'ECCCCCCCZZE'),(12,'EEEEEEEEEEE')):
            for i,l in enumerate(t):
                if l!='.': c.g[y,x-1+i]=l
        m=c.ell(x+4.5,5.0,3.7,3.7);c.rim(m,'E');tones(c,m,nell(c,x+4.5,5.0,3.7,3.7),'ZC',(.12,))
    post(3);post(30)
    # the leaves: their free edges nearer to us, so lower
    top=(20,20,21,22,23,24);bot=(31,31,32,32,33,33)
    for left in (1,0):
        q=lambda i:11+i if left else 30-i
        m=np.zeros(X.shape,bool)
        for i in range(6): m|=(X==q(i))&(Y>=top[i])&(Y<=bot[i])
        c.rim(m,'E')
        for i,l in enumerate('RRPRRP' if left else 'PPRPPR'): c.put(m&(X==q(i)),l)
        c.g[27:29,q(4)]='Y'
    return c
HAND=[(y,x+d,t) for d in (0,27) for y,x,t in ((1,6,'EEEEE'),(2,5,'ECCCCCE'),(3,4,'ECCCCCCCE'),(4,5,'CCCCCCZ'),(31,5,'CCCCCC'),(32,5,'CCCCCC'))]
HAND+=[(31,4,'C'),(31,24,'C'),(31,32,'E'),(32,32,'E'),(11,29,'O'),(12,29,'O'),(17,15,'OYYYYY'),(16,13,'OY')]
if __name__=='__main__':
    r=trim(paint().rows());r=['.'*(len(r[0])+2)]+['.'+q+'.' for q in r]+['.'*(len(r[0])+2)]
    r=save('P0871',patch(r,HAND));zoom(r,os.environ.get('O','fxold/P0871-z.png'))
