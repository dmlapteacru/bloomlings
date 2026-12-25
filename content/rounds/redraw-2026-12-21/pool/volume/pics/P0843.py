"""P0843: a sloth hanging by its four paws under the round rail of a pasta dryer, golden ribbons of pasta over the rail beside it.
The model (hi) set the pose; paint() lays it out in cells, ART is that retouched by hand (face, claws, ribbons, the gap between the paws)."""
import sys,os;sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))
from vox import *
fur=Mat('EAZ',share=(.24,.60,.16),line='E');mask=Mat('ZC',share=(.25,.75),line='A');patch=Mat('E',line='E');eye=Mat('J',line='J',small=True);claw=Mat('C',line='E');nose=Mat('J',line='J')
wood=Mat('AZC',share=(.35,.45,.2),line='E');pasta=Mat('AOYC',share=(.12,.22,.52,.14),line='A')
s=Scene(yaw=-18,pitch=8)
Y=3.6
s.add(cap((-3.75,Y,0),(3.75,Y,0),.34),wood)
for k in(-1,1): s.add(at(ball(.62),k*3.85,Y,0),wood)
H=(-1.25,.35,1.0)
s.add(at(ell(1.50,1.32,1.2),*H),fur)
s.add(at(ell(1.10,.92,.5),H[0]-.05,H[1]-.08,H[2]+.95),mask)
for k in(-1,1): s.add(at(ell(.42,.28,.2),H[0]-.05+k*.56,H[1]+.02,H[2]+1.36,rz=k*-28,ry=k*18),patch)
s.add(at(ell(.26,.19,.2),H[0]-.05,H[1]-.18,H[2]+1.52),nose)
s.add(at(ell(2.15,1.35,1.2),1.0,-.1,-.2,rz=8),fur)
def limb(a,b,c,r): return melt(.2,tube([a,b,c],r,r*.92),at(ell(r*1.2,r*1.1,r*1.35),c[0],c[1],c[2]))
for a,b,c in(((-.6,.5,.9),(-.75,1.9,1.0),(-.55,Y-.1,.45)),((2.4,.4,.5),(2.75,1.8,.7),(2.35,Y-.1,.45)),((-2.0,.6,-.2),(-2.5,1.9,-.2),(-2.2,Y-.1,.3)),((1.4,.4,-.6),(1.1,1.9,-.4),(1.0,Y-.1,.3))): s.add(limb(a,b,c,.46),fur)
def ribbon(x,l,z=.0,w=.46):
    f=lambda P:np.maximum(box(w,l/2,.10,.06)(np.stack([P[:,0]-x,P[:,1]-(Y+.1-l/2),np.abs(P[:,2])-.42-.0+.05*np.sin(P[:,1]*2.2)],-1)),-9)
    return join(f,at(cyl(.50,w,.06,'x'),x,Y,0))
for x,l in((-2.95,5.2),(3.05,5.6),(-1.95,6.2)): s.add(ribbon(x,l),pasta)
def paint():
    """The model in clean cells: the rail and its knobs, the ribbons over it, the far limbs, the body, the near limbs, the head."""
    from hand06 import C,near,smooth,L
    c=C(42,42);RY=4.5
    def tone(m,v,ramp,cuts):
        c.put(m,ramp[0])
        for l,q in zip(ramp[1:],cuts): c.put(m&(v>q),l)
    def tubep(pts,r,ramp,cuts,line='E',on=None):
        d,T,V=near(c,smooth(pts));m=d<=r
        c.rim(m,line);tone(m,(V@L)/r,ramp,cuts);return m
    # rail
    rail=(np.abs(c.Y-RY)<2.0)&(c.X>3)&(c.X<39);c.rim(rail,'E');tone(rail,(RY-c.Y)/2,'AZC',(-.45,.3))
    for x in(3.6,38.4):
        k=c.ell(x,RY,3.0,3.0);c.rim(k,'E');tone(k,(np.stack([c.X-x,c.Y-RY],-1)@L)/3,'AZC',(-.55,.35))
    def ribbon(x,l,ph):
        k=np.clip((c.Y-9)/5,0,1);xx=x+.55*np.sin(c.Y*.5+ph)*k;m=(np.abs(c.X-xx)<2.05)&(c.Y>RY-3)&(c.Y<l+.25*(c.X-x));c.rim(m,'A');c.put(m,'Y')
        c.put(m&(c.X-xx>.95+.45*np.sin(c.Y*.5+ph+1.6)*k),'O');c.put(m&(c.X-xx<-1.0)&(np.sin(c.Y*.5+ph-.8)>.1)&(c.Y>10),'C')
        c.put(m&(np.abs(c.Y-RY+1.5)<1.),'C');c.put(m&(np.abs(c.Y-RY-2.5)<.6),'O')
    ribbon(5.6,34.5,.3);ribbon(10.6,38.5,2.2);ribbon(36.6,37,3.8)
    fur=('EAZ',(-.80,.50));far=('EA',(-.75,))
    tubep([(17.0,21),(15.0,14),(15.0,5.6)],1.55,*far);tubep([(28.8,22),(27.6,14),(27.6,5.6)],1.55,*far)
    b=c.ell(25.0,25.6,9.6,6.9,-6);v=((c.X-25.0)/9.6*-.35+(25.6-c.Y)/6.9*.9);c.rim(b,'E');tone(b,v,'EAZ',(-.74,.50))
    tubep([(21.2,21),(19.3,14),(19.4,5.6)],2.05,*fur);tubep([(31.0,24.5),(32.0,15),(31.6,5.6)],2.05,*fur)
    hx,hy=14.4,24.4;h=c.ell(hx,hy,8.4,7.6);v=((c.X-hx)/8.4*-.6+(hy-c.Y)/7.6*.8);c.rim(h,'E');tone(h,v,'EAZ',(-.82,.62))
    f=c.ell(hx-.4,hy+.9,6.4,5.2);v=((c.X-hx)/6.4*-.6+(hy+.9-c.Y)/5.2*.8);tone(f,v,'ZC',(-.62,))
    for k in(-1,1): c.put(c.ell(hx-.4+k*3.5,hy+.2,2.5,1.75,k*24),'E')
    return c.rows()
ART="""
.EEEAAAAAAAAEEEEEEEEEE...EEEEEEEEEEAAAAEE.
ECCACCCCACCCECACECCACCEEEECACECCACCECCCAZE
ECCACCCCACCCECACECCACCECCECACECCACCECCCAZE
ECZAYYYOAYYYEAAAEZAAAAEZZEAAAEZAAAAEYYOAZE
EZZAYYYOAYYOEAAAEZAAAAEAAEAAAEZAAAAEYYOAAE
EZZAOOOOAOOOEAAAEZAAEEEEEEAAAEZAAEAOOOOAAE
.EEAYYYOAYYYEAAAEZAAE....EAAAEZAAEACYYOAE.
...AYYYOAYYYEAAAEZAAE....EAAAEZAAEACYYOA..
..ACYYYOAYYYEAAAEZAAE....EAAAEZAAEAYYYOA..
..ACYYYOACYYEAAAEZAAAE...EAAAEZAAAEYYYOA..
..ACYYYOACYYEAAAEZAAAE...EAAAEZAAAEYYOOA..
...ACYYOACYYEAAAEZAAAE...EAAAEZAAAEYYOA...
...AYYYOACYOEAAAEZAAAE...EAAAEZAAAEYYOA...
...AYYYOACYYOEAAEZAAAAE..EAAAEZAAAEYYOA...
...AYYYACYYOOEAAEZAAAAE..EAAAEZAAAEYYOA...
...ACYYAYYYEEEEEEEAAAAE..EAAAEZAAAEYYYA...
...ACYOAYEEZZZZZAAEEAAE..EAAAEZAAAEYYYOA..
..ACCYOAEZZZZZAAAAAAEAAEEEEEEEZAAAEYYYOA..
..ACYYOEZZZZZAAAAAAAAEAEZZZZZEZAAAECYYOA..
..AYYYEZZZCCCCCCCAAAAAEEZZZZEZAAAAECYYOA..
..AYYYEZZCCCCCCCCCCAAAEEZZAAEZAAAEACYYOA..
..AYYEZZCCCCCCCCCCCCAAAEAAAAEZAAAEECYYOA..
..AYYEZACEEECCCCEEECAAAEAAAAEZAAAEECYOOA..
...AYEAAECEEECCECEEEAAAEAAAAEAAAAEAEYOA...
...AYEAAEEEEECCEEEEEAAAEAAAAEAAAEEAEYOA...
...ACEAAEEEECEECEEEEAAEAAAAAAEEEEAEYYOA...
...ACYEACCCCCEECCCCCAEEAAAAAAAAAAAEYYOA...
...ACYEAPPECCCCCCEPPEEAAAAAAAAAEEEYYYOA...
...ACYYEAPCEEEEEECPEEEAAAAAAAAEEEEYYYYA...
...ACYOAEACCCCZZZAEEEAAAAAAAEEEEE.AYYYOA..
..ACYYOAYEEAAAAAEEEAAAAAAEEEEEE...AYYYOA..
..AYYYOAYYYEEEEEE..EEEEEEEEEE.....AYYOOA..
...AAAAAYYYOA.....................AAAAA...
........ACYYOA............................
........ACYYOA............................
.........AAAA.............................
"""
if __name__=='__main__':
    if 'paint' in sys.argv:
        from hand06 import show
        r=trim(paint());show(r);save('P0843',r)
    else: run('P0843',s,40,36,art=ART)
