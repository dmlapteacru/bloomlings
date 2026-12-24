"""P0879: a grape carousel: a vine leaf for its roof, three grape cabins on golden rods, a golden post, a pink platform with bulbs."""
import sys,os;sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))
from vox import *
from set18_ed import *
vein=Mat('L',line='M');win=Mat('YW',share=(.7,.3),line='E');bulb=Mat('Y',line='R')
N5=5
def rad(P):
    a=np.arctan2(P[:,0],P[:,2]);return 4.2+.95*np.abs(np.cos(N5*a/2))**.8-.0
def leaf(P):
    r=ln(P[:,[0,2]]);R=rad(P);q=r/R;h=2.2*(1-np.minimum(q,1.3)**2)-.25*np.maximum(q-.8,0)
    d=np.stack([(np.abs(P[:,1]-h)-.22)*.6,(r-R)*.7],-1);return np.minimum(d.max(-1),0)+ln(np.maximum(d,0))-.10
def lp(P):
    r=ln(P[:,[0,2]]);a=np.arctan2(P[:,0],P[:,2]);k=np.round(a/(2*np.pi/N5))*(2*np.pi/N5);t=np.abs(a-k)*r;m=(t<.17)&(r<4.2)
    return np.where(m,0,-1)
lf=Mat('MGL',share=(.22,.66,.12),line='M',pattern=lp,subs=(vein,))
gold=Mat('OY',share=(.35,.65),line='E')
pk=Mat('RP',share=(.4,.6),line='R')
s=Scene(yaw=0,pitch=17)
s.add(at(leaf,0,3.6,0),lf)
s.add(cyl(.42,3.4),gold)
s.add(at(cyl(4.1,.32,.12),0,-3.1),pk);s.add(at(cyl(3.7,.3,.12),0,-2.75),Mat('PK',share=(.8,.2),line='R'))
G=[(0,3.0),(-2.95,-1.2),(2.95,-1.2)]
for x,z in G:
    s.add(cap((x,-.5,z),(x,4.6-.21*(x*x+z*z)**.5*1.2,z),.2),gold)
    s.add(at(ell(1.5,1.55,1.5),x,-.55,z),Mat('VH',share=(.78,.22),line='E',gloss=.2))
    a=math.atan2(x*.35,3);s.add(at(cyl(.62,.14,.05,'z'),x+1.42*math.sin(a),-.6,z+1.42*math.cos(a),ry=math.degrees(a)),win)
for x,y,z in((-.55,6.1,.1),(.55,6.1,.1),(0,6.95,0)): s.add(at(ell(.62,.62,.62),x,y,z),Mat('VH',share=(.7,.3),line='E'))
lower(s,1.6)
if __name__=='__main__': run('P0879',s,40,40)
