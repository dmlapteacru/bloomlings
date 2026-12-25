"""P0864: a wide wooden ladle holds a small Japanese garden: a cherry tree in bloom, one boulder, a golden path; the long handle ends in a hanging hole."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from setfx import *
from vox import trim,save
def paint():
    c=P(46,48);X,Y=c.X,c.Y;cx,cy=17.5,29.0
    lip=c.ell(cx,cy,16.4,7.6);inn=c.ell(cx,cy+.2,14.0,5.7)
    # the handle: a neck out of the rim, a smooth bend, a round end with a hole
    H=[(29.0,33.0),(33.6,29.6),(35.6,23.5),(36.8,16.5),(38.0,8.5)]
    m,v,T=ntube(c,H,5.0,4.4);e=c.ell(38.0,7.0,3.1,3.4);hd=m|e
    v=np.where(e&(Y<9.6),nell(c,38.0,7.0,3.4,3.7),v)
    c.rim(hd,'E');tones(c,hd,v,'EAO',(-.30,.50))
    c.put((abs(X-38)<1)&(abs(Y-7)<1),'E')
    # the bowl
    bowl=(c.ell(cx,cy,16.4,12.0)&(Y>cy))|lip;c.rim(bowl,'E')
    w=nell(c,cx-1.5,cy-1,18.6,15.0);tones(c,bowl,w,'EAO',(-.50,.42))
    c.put(c.shift(lip,0,1)&~lip&bowl,'E')
    c.put(lip,'O');c.put(lip&~c.shift(lip,1,0)&(Y>26)|(lip&~c.shift(lip,1,1)&(X<9)),'Y');c.put(lip&(X-cx+1.6*(Y-cy)>16.5),'A')
    c.put(inn,'G');c.put(inn&~c.shift(inn,0,2),'E');c.put(inn&~c.shift(inn,1,0)&(Y<cy+2),'E')
    # the path: one calm S
    p=c.line([(20.0,24.6),(18.8,27.0),(19.0,29.6),(21.4,32.0),(26,33.4)],3.9)&inn&c.shift(inn,0,2);c.put(p,'Y');c.put(p&~c.shift(p,-1,-1),'O')
    # the boulder
    s=c.poly([(22.8,30.4),(22.8,27.6),(24.4,24.6),(26.8,23.0),(29.0,24.6),(30.0,28.2),(29.6,30.4)],5);c.rim(s,'E');c.put(s,'X');c.put(s&~c.shift(s,1,1)&(X<27.5),'K')
    # the trunk
    for pts,a,b in(([(12.6,31.0),(12.4,27.5),(12.6,23.5),(14.0,17)],3.9,2.9),([(12.4,24.5),(9.4,21.0),(8.0,17)],2.6,2.2)):
        m,v,T=ntube(c,pts,a,b);c.rim(m,'E');tones(c,m,v,'EAO',(-.60,.80))
    f=c.poly([(9.0,32.2),(11.4,29.4),(14.4,29.4),(17,32.2)],0);c.rim(f,'E');c.put(f,'A');c.put(f&(X<11.6),'O')
    # the crown: big lobes, the far ones first, each lit from the upper left
    LOB=[(21.0,8.8,5.0,4.4),(13.0,7.0,6.2,5.2),(23.0,14.0,4.6,4.2),(6.2,12.4,5.2,4.8),(14.6,14.4,6.2,4.8)]
    al=np.any([c.ell(*l) for l in LOB],0);c.rim(al,'R')
    for l in LOB:
        m=c.ell(*l);tones(c,m,nell(c,*l),'RPK',(.10,.80))
    return c
HAND=[
 (10,11,'P'),(11,20,'P'),(36,9,'O'),
 # the trunk, forked under the crown, its left edge lit, its foot spread in the grass
 (18,7,'EAAE'),(18,20,'R'),(19,8,'EOAE'),(20,8,'EOAEEOAAE'),(21,8,'EEOAEOAAE'),(22,8,'EEEOAAAE'),(23,11,'OAAAE'),(24,11,'EOAAE'),(25,11,'EOAAE'),(26,11,'EOAAE'),(27,11,'EOAAE'),(28,11,'EOAAE'),
 (29,10,'EOAAAE'),(31,10,'EOOAAAE'),(26,8,'GGG'),(25,16,'EEE'),(23,18,'O'),
 # the lip whole all round
 (30,31,'E'),(31,30,'E'),(32,29,'O'),(33,3,'A'),(34,7,'O'),(35,10,'O'),(36,16,'O'),
 # the bowl's light
 (35,5,'OO'),(36,7,'OO'),(37,8,'OOO'),(38,10,'OOOO'),
]
if __name__=='__main__':
    r=trim(paint().rows());r=['.'*(len(r[0])+2)]+['.'+q+'.' for q in r]+['.'*(len(r[0])+2)]
    r=save('P0864',patch(r,HAND));zoom(r,os.environ.get('O','fxold/P0864-z.png'))
