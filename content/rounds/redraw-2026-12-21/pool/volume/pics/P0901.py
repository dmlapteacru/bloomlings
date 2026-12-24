"""P0901: a big green ball with a golden maze on a wooden stand, a red marble in the maze, a hammer beside it."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=0,pitch=14)
gold=Mat('OYC',share=(.3,.6,.1),line='E')
def mz(P):
    q=local(0,2.2,0,ry=-10)(P);r=np.degrees(np.arctan2(q[:,0],q[:,2]));t=np.degrees(np.arcsin(np.clip(q[:,1]/ln(q),-1,1)));return np.where((np.floor(t/13)%2==0)|((np.floor(r/14)%5==0)),0,-1)
ballm=Mat('MG',share=(.35,.65),line='E',pattern=mz,subs=[gold])
wood=Mat('EAO',share=(.25,.55,.2),line='E')
s.add(at(ball(4.3),0,2.2,0),ballm)
s.add(at(turned([(3.4,-4.4),(3.4,-3.6),(1.5,-3.0),(1.5,-2.2),(3.0,-1.6),(3.2,-1.0)],.15)),wood)
s.add(cap((4.3,-3.9,1.4),(4.9,-.6,.6),.42),wood);s.add(at(box(1.35,.62,.62,.15),4.95,-.2,.6,rz=-10),Mat('XC',share=(.6,.4),line='E'))
if __name__=='__main__': run('P0901',s,38,38)
