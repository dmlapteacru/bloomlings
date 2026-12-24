"""P0987: one big monstera leaf as a hand fan: puffy lobes on golden ribs, a thick golden handle with a pink bow."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
import set08 as L8
s=Scene(yaw=-14,pitch=8)
T=dict(x=0,y=0,z=0,rz=-30)
s.add(at(L8.leaf,**T),Mat('MGL',share=(.27,.53,.20),line='M',pattern=lambda P:L8.ribs(local(**T)(P)),subs=[Mat('Y',line='A',small=True)]))
gold=Mat('AOY',share=(.25,.35,.40),line='E')
s.add(at(cap((0,.1,.45),(0,-1.75,.3),.40,.46),**T),gold)
s.add(at(at(ball(.68),0,-2.05,.3),**T),gold)
pink=Mat('RPK',share=(.3,.55,.15),line='R')
s.add(at(at(cyl(.66,.3,.2),0,-.75,.38),**T),pink)
kx,ky=-1.05,-1.8
s.add(cap((kx,ky-.4,.35),(kx,ky-1.0,.35),.14),pink)
s.add(at(ball(.42),kx,ky-1.05,.35),pink)
s.add(at(cone(.7,.36,.62,.1),kx,ky-1.85,.35),pink)
if __name__=='__main__': run('P0987',s,40,40)
