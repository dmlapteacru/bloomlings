"""P0899: a striped circus tent on a golden ring inside an open pink scallop shell."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=0,pitch=22)
sh=Mat('RPK',share=(.24,.50,.26),line='E');inn=Mat('RPK',share=(.24,.50,.26),line='E')
gold=Mat('AOY',share=(.2,.3,.5),line='E')
red=Mat('ER',share=(.12,.88),line='E');crm=Mat('ZC',share=(.3,.7),line='E')
def stripes(P): return np.where(np.floor((np.arctan2(P[:,0],P[:,2])/(2*np.pi)*12)+.5).astype(int)%2==0,-1,0)
tent=Mat('ER',share=(.12,.88),line='E',pattern=stripes,subs=[crm])
blue=Mat('NB',line='N')
# the upper valve: tapered ribs from the hinge, leaning back
for i in range(9):
    a=math.radians(-84+21*i);L=6.6-.5*abs(i-4)/4
    s.add(at(cap((0,0,0),(L*math.sin(a),L*math.cos(a)*1.0,-.3),.35,1.32),0,.4,-2.6,rx=-14),sh)
# the lower valve
for i in range(9):
    a=math.radians(-84+21*i);L=6.2-.4*abs(i-4)/4
    s.add(at(cap((0,0,0),(L*math.sin(a),.55,L*math.cos(a)),.5,1.25),0,-.9,-2.6),inn)
s.add(at(cyl(3.6,.45,.2),0,.6,.6),gold)
s.add(at(cyl(2.7,1.5,.1),0,2.2,.6),tent)
s.add(at(cone(3.3,.25,1.7,.1),0,5.2,.6),tent)
s.add(at(ball(.45),0,7.1,.6),gold)
s.add(at(plate([(0,0),(2.0,.55),(0,1.3)],.2,.05),.1,7.5,.6),blue)
s.parts=[(at(f,0,-2.2,0,s=.72),m,k) for f,m,k in s.parts]
if __name__=='__main__': run('P0899',s,40,40)
