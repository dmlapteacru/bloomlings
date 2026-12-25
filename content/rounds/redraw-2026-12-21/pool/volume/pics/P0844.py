"""P0844: an aubergine flying as an airship: the blunt end is the nose, the calyx with its splayed sepals the tail, a cream cabin with two portholes hangs under it."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from setfx import *
from vox import trim,save
def paint():
    c=P(48,46);X,Y=c.X,c.Y
    hull=c.poly([(1.6,14.6),(3.0,8.8),(8.0,4.6),(15.0,3.4),(23,4.8),(29.4,6.8),(33,10.0),(32.0,13.6),(27.0,16.8),(20.0,20.6),(11.0,22.6),(4.6,20.8)],8)
    A=-9;c.rim(hull,'J');w=nell(c,16.0,12.8,18.0,10.6,A);tones(c,hull,w,'JVHC',(-.44,.70,.99))
    c.put(c.line([(5.4,11.6),(6.6,8.8),(9.2,6.8)],1.9),'C')
    # the two bands: cross-sections of the body, so bent
    t=np.radians(A);ax=np.array([np.cos(t),np.sin(t)]);nm=np.array([-ax[1],ax[0]])
    for s,h in((-5.2,10.4),(4.2,8.8)):
        o=np.array([16.0,12.8])+ax*s;q=np.linspace(-1,1,30);pts=[o+nm*h*k*1.1+ax*2.4*np.sqrt(max(0,1-k*k)) for k in q]
        m=c.line(pts,2.0,smooth=0)&hull;c.put(m,'C');c.put(m&(w<.30),'Z')
    # the cabin: its lit end towards us, the side with two portholes
    end=c.poly([(8.4,28.6),(13.4,30.0),(13.4,40.0),(11.0,39.2),(8.4,36.0)]);side=c.poly([(13.4,30.0),(30.4,26.8),(30.4,33.4),(27.8,37.0),(13.4,40.0)]);roof=c.poly([(8.4,28.6),(13.4,30.0),(30.4,26.8),(25.6,25.8)])
    for x0,y0,x1,y1 in((11.2,22.0,11.4,29.0),(21.6,19.6,22.6,28.0)): m=c.line([(x0,y0),(x1,y1)],2.0,smooth=0)&~hull;c.rim(m,'A');c.put(m,'Z')
    cab=end|side|roof;c.rim(cab,'A');c.put(roof,'A');c.put(side,'Z');c.put(end,'C')
    c.put(cab&~c.shift(cab,0,-1)&(Y>32),'A')
    for x,y in((18.5,33.6),(25.5,32.3)):
        c.put(c.ell(x,y,3.0,3.0),'A');m=c.ell(x,y,2.0,2.0);c.put(m,'B');c.put(m&(X<x)&(Y<y),'C')
    # the calyx: a cap over the thin end, its sepals splayed as fins, the stem behind
    m,v,T=ntube(c,[(32,10.4),(36.5,10.4),(40.4,8.6)],4.2,3.8);c.rim(m,'M');tones(c,m,v,'MG',(.05,))
    def sep(pts,rib):
        m=c.poly(pts,7);c.rim(m,'M');c.put(m,'G');c.put(m&~c.shift(m,-1,-1),'M');r=c.line(rib,1.0);c.put(r&m,'M');return m
    sep([(28.4,7.0),(29.8,3.4),(33.2,1.6),(38.2,.8),(36.2,4.6),(32.4,7.8)],[(30.4,6.2),(33.4,3.8),(36.4,2.2)])
    sep([(29.0,13.4),(33.6,13.4),(37.4,16.6),(39.4,21.8),(34.2,20.4),(29.4,17.0)],[(30.8,14.8),(34.4,17.2),(37.6,20.2)])
    cap=c.poly([(29.6,6.2),(32.4,7.2),(34.0,10.2),(32.8,13.4),(30.0,15.2),(25.0,17.2),(28.0,13.2),(22.0,11.8),(27.6,9.4),(24.6,5.4)],0);c.rim(cap,'M');c.put(cap,'G')
    c.put(cap&~c.shift(cap,-1,-1),'M')
    return c
HAND=[
 # the body: a clean top edge, the light on the nose, two bands bent round it, the dark underside
 (3,10,'JJJJJJJJ'),(4,7,'JJJHHHHHHHHJJJJJ'),(5,5,'JJHHCCHHHHHHHCCVVVJJJJ'),(6,4,'JHHCCHCCHHHHHHCCVVVV'),(7,4,'JHCCHHCCHHHHHHHCCVV'),(8,3,'JHCCCHHHCCHHHHHVCCVV'),(9,2,'JHHCCHHHHCCHHHHVVVCCV'),
 (10,2,'JHCCHHHHHHCCHHVVVVCCVV'),(11,1,'JHHHHHHHHHHCCHVVVVVCC'),(12,1,'JHHHHHHHHHVVCCVVVVVCC'),(13,1,'JHHHHHHHVVVVCCVVVVVCCV'),(14,1,'JHHHHHVVVVVVCCVVVVVZZVVV'),(15,1,'JHHHVVVVVVVVZZVVVVVZZVVVV'),(16,1,'JVVVVVVVVVVVZZVVVVVZZVVV'),
 (17,1,'JVVVVVVVVVVVZZVVVVVZZVVV'),(18,1,'JVVVVVVVVVVVZZVVVVVZZVVVJJJ'),(19,2,'JVVVVVVVVVVZZVVVVJZZJJJJ'),(20,2,'JVVVVVVVVVVZZVVJJAZZA.'),(21,3,'JVVVVVVVVZZVJJJJAZZA'),(22,4,'JJVVVJJZZJJJJJJAZZA.'),(23,6,'JJJAZZAJJJJ..AZZA'),
 (24,9,'AZZA......AZZA..'),(25,9,'AZZA......AZZA..'),(26,9,'AZZA......AAAAAAAAAA'),(27,9,'AZZAAAAAAAAA'),
 # the cabin with two round portholes
 (31,13,'ZZZZAAAZZZACBBAZZA'),(32,13,'ZZZACBBAZZABBBAZZA'),(33,13,'ZZZABBBAZZABBBAZZA'),(34,13,'ZZZABBBAZZZAAAZZZA'),(35,13,'ZZZZAAAZZZZZZZZZAA'),(36,13,'ZZZZZZZZZZZZZZZAA'),(37,13,'ZZZZZZZZZZZZAAAA'),
 # the sepals, each with its rib
 (1,33,'.MMMMM'),(2,31,'MMGGGGGM'),(3,30,'MGGGGMMGM'),(4,29,'MGGGMMGGM'),(5,28,'MGGMMGGGM'),(6,28,'MGMMGGGM.'),(7,30,'MMMMM'),
 (14,30,'MMMMMM.'),(15,28,'MMMMMGGM.'),(16,28,'MMMMMMGGM.'),(17,29,'MGGGMMGGM'),(18,28,'.MGGGGMMGGM'),(19,29,'.MGGGGMMGM.'),(20,30,'.MMGGGMMGM..'),(21,32,'.MMGGMGGM'),(22,33,'..MMGGGM.'),(23,36,'.MMM.'),
 (6,7,'HH'),(7,6,'CCHH'),(8,5,'CCHH'),(9,4,'CCH'),(10,4,'CH'),(11,22,'M'),(21,23,'.'),(23,23,'.'),
 # the pane in the lit end, so that the cabin is a cabin and no face; the shaded foot of the side
 (31,8,'AAACC'),(32,8,'CBBAC'),(33,8,'BBBAC'),(34,8,'BBBAC'),(35,8,'AAACC'),(36,9,'CCCC'),(37,24,'Z'),(38,18,'ZZZ'),(39,9,'AAAC'),
]
if __name__=='__main__':
    r=trim(paint().rows());r=['.'*(len(r[0])+2)]+['.'+q+'.' for q in r]+['.'*(len(r[0])+2)]
    r=save('P0844',patch(r,HAND));zoom(r,os.environ.get('O','fxold/P0844-z.png'))
