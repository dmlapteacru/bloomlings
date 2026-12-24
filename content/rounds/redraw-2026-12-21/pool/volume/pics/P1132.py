"""P1132: a carnival headdress: a wide purple diadem with a cream rim and gems, three huge plumes standing up from it, red, blue and green, edged with gold."""
import sys,os;sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))
from vox import *
s=Scene(yaw=-22,pitch=16)
R=2.9
def band(P):
    """A ring open below, higher in front, leaning out a little."""
    a=np.arctan2(P[:,0],P[:,2]);r=np.hypot(P[:,0],P[:,2]);y=P[:,1];front=np.exp(-(a/.62)**2);top=1.6+1.3*front
    d=np.maximum(np.abs(r-(R+.12*y))-.26,np.maximum(-y,y-top));return d*.75
gem=Mat('RPK',share=(.3,.5,.2),line='E');gold=Mat('AY',share=(.3,.7),line='A')
pur=Mat('NVH',share=(.2,.6,.2),line='N')
def bp(P): return np.where(P[:,1]<.7,0,-1)
pur.pattern=bp;pur.subs=[Mat('ZC',share=(.3,.7),line='A')]
s.add(band,pur)
for a in(-52,52,): s.add(at(ell(.36,.36,.24),(R+.36)*math.sin(math.radians(a)),1.2,(R+.36)*math.cos(math.radians(a)),ry=a),Mat('OY',line='A',small=True))
s.add(at(ell(.75,.9,.35),0,1.5,R+.45,rx=-6),gold);s.add(at(ell(.5,.64,.4),0,1.5,R+.62,rx=-6),gem)
def plume(L,w,bend,tip):
    """An ostrich plume along y from 0 to L, w half wide, broadest near its top, its edge in slanting tufts; the middle line bends to the side by bend,
    most of it in the last third (the curl), and the tip falls forward by tip."""
    mid=lambda t:bend*(.35*t**2+.65*np.clip((t-.45)/.55,0,1)**2.2);fz=lambda t:tip*np.clip((t-.6)/.4,0,1)**2
    def half(t,x):
        a=np.clip(t,0,1);W=w*(.34+.66*np.clip(a/.55,0,1)**.8)*np.sqrt(np.clip(1-np.clip((a-.62)/.38,0,1)**2.4,0,1))
        return W*(1-.15*((a*6.2-.55*np.abs(x)/w)%1))
    def f(P):
        t=np.clip(P[:,1]/L,0,1);x=P[:,0]-mid(t);W=np.maximum(half(t,x),.05);z=P[:,2]-fz(t)
        return np.maximum((np.sqrt((x/W)**2+(z/(.40*np.maximum(W,.4)))**2)-1)*W*.35,np.maximum(-P[:,1],P[:,1]-L)*.7)
    return f,mid,half
def add(L,w,bend,tip,ramp,line,**k):
    f,mid,half=plume(L,w,bend,tip);q=local(**k)
    def pat(P):
        Q=q(P);t=np.clip(Q[:,1]/L,0,1);x=Q[:,0]-mid(t);u=x/np.maximum(half(t,x),.05)
        r=np.full(len(P),-1);r[(np.abs(u)>.78)|(t>.95)]=0;r[(np.abs(x)<.14)&(t<.84)]=0;return r
    s.add(at(f,**k),Mat(ramp,line=line,pattern=pat,subs=(Mat('AY',share=(.3,.7),line='A'),)))
add(6.4,1.75,-1.9,1.0,'NBS','N',x=-1.6,y=1.0,z=1.1,rz=30)
add(6.4,1.75,1.9,1.0,'MGL','M',x=1.6,y=1.0,z=1.1,rz=-30)
add(7.6,2.0,1.5,1.3,'ERP','E',x=0,y=1.2,z=2.0,rz=4)
from set17 import lower
lower(s,4.2)
def paint():
    """The model in clean cells: three ostrich plumes laid out row by row (left edge, right edge, quill), so that every tuft of their edges is a clean
    step; the light on their left halves; the diadem a tilted ring."""
    from paint import C
    c=C(42,43);X,Y=c.X,c.Y;CX=21.
    RX,RY,T=14.4,4.6,30.0
    u=(X-CX)/RX;bow=np.sqrt(np.clip(1-u*u,0,1));back=(np.abs(u)<1)&(Y>T-RY*bow)&(Y<T+RY*bow);c.rim(back,'E');c.put(back,'E')
    def plume(y0,L,Rr,Q,more,body,dark,light,flip=False):
        m=np.zeros(X.shape,bool);q={}
        for i,(l,r) in enumerate(zip(L,Rr)):
            y=y0+i
            if flip: l,r=41-r,41-l
            m[y,l:r+1]=1
        for y,x in Q.items(): q[y]=41-x if flip else x
        k=m&c.shift(m,1,0)&c.shift(m,-1,0)&c.shift(m,0,1)&c.shift(m,0,-1);c.rim(m,'E');c.put(m,'Y');c.put(k,body)
        top=min(q)
        for y in range(*[f(np.nonzero(m.any(1))[0]) for f in(min,max)]):
            xq=q.get(y,None)
            row=np.nonzero(k[y])[0]
            if not len(row): continue
            if xq is None: xq=q[top] if y<top else row[-1]+9
            for x in row:
                if x<xq: c.g[y,x]=light if light and xq-x>1 else body
                elif x>xq: c.g[y,x]=dark if dark!='E' and x>=xq+3 else body
        s=-1 if flip else 1
        for y in range(top+2,y0+len(L)-1):                                            # the barbs: short slanting strokes from the quill, a tuft apart
            if (y-top)%5!=2 or y not in q: continue
            for d in range(1,7):
                for h,col in((-1,body),(1,dark)):
                    yy=y-(d-1)//2;x=q[y]+h*d
                    if 0<=yy<len(k) and 0<=x<42 and k[yy,x]: c.g[yy,x]=col
        for y,x in q.items(): c.g[y,x]='Y'
        for y,x in more: c.g[y,41-x if flip else x]='Y'
        return m
    L=[3,1,1,1,2,4,3,3,4,5,3,3,4,5,6,4,5,6,7,8,9,10,10,11];R=[8,10,11,11,10,12,12,12,11,13,13,13,12,14,14,13,13,14,14,13,13,13,13,13]
    Q={11:5,12:6,13:7,14:7,15:7,16:7,17:8,18:8,19:8,20:9,21:9,22:9,23:10,24:10,25:10,26:11,27:11,28:11,29:12,30:12,31:12}
    plume(9,L,R,Q,[(11,4)],'B','V','H');plume(9,L,R,Q,[(11,4)],'G','M',None,True)
    L=[21,19,18,17,17,18,15,15,15,16,17,14,14,14,15,16,14,14,14,15,16,14,14,15,15,16,16,17,17,17];R=[25,28,30,31,31,31,31,30,25,26,27,27,26,25,27,27,26,25,27,27,26,25,26,26,25,24,24,24,24,24]
    Q={y:20 for y in range(14,31)};Q.update({13:21,12:21,11:21,10:22,9:22,8:23,7:24,6:25,5:26});plume(1,L,R,Q,[(5,27),(6,28)],'R','E','P')
    # the front of the diadem, higher in its middle, a cream hem
    a=np.degrees(np.arcsin(np.clip(u,-1,1)));f0=-12;up=T+RY*bow-4.6*np.exp(-((a-f0)/24)**2)-1.0;dn=T+RY*bow+6.0
    fr=(np.abs(u)<1)&(Y>up)&(Y<dn);c.rim(fr,'E');c.put(fr,'V');c.put(fr&(a>-62)&(a<-34)&(Y<dn-3)&(Y>up+1),'H')
    c.put(fr&(Y>dn-2.6),'C');c.put(fr&(Y>dn-2.6)&(a>34),'H')
    gx=CX+RX*np.sin(np.radians(f0));gy=T+RY*np.cos(np.radians(f0))-.6
    g=c.ell(gx,gy,3.6,4.4);c.rim(g,'E');c.put(g,'Y');g=c.ell(gx,gy,2.5,3.2);c.put(g,'R');c.put(g&((X-gx)*.6+(Y-gy)*.8<.4),'P');c.put(g&((X-gx)*.6+(Y-gy)*.8<-1.5),'C')
    for q in(26,56): x=CX+RX*np.sin(np.radians(q));y=T+RY*np.cos(np.radians(q))+.9;c.put(c.ell(x,y,1.6*math.cos(math.radians(q))+.3,1.6),'Y')
    return trim(c.rows())
def show(r):
    print('   '+''.join(str(i//10) if i%10==0 else ' ' for i in range(len(r[0]))));print('   '+''.join(str(i%10) for i in range(len(r[0]))))
    for i,q in enumerate(r): print(f'{i:2d} '+q)
    save('P1132',r)
ART='''
 0 .....................EEEEE................
 1 ...................EEYYYYYEEE.............
 2 ..................EYYPPPPRYYYEE...........
 3 .................EYPPPPPPRRRRYYE..........
 4 ................EYPPPPPPPRRRRRRYE.........
 5 ................EYPPPPPPRYYYRRRYE.........
 6 ...............EEEYPPPPRYRRRYRRYE.........
 7 ..............EYYYPPPPRYRRRRRRRYE.........
 8 ...EEEEEE.....EYPPPPPRYRRYYYYYYE.EEEEEE...
 9 .EEYYYYYYEE...EYPPPPPRYRRYEEEEEEEYYYYYYEE.
10 EYYHHHBBVYYE...EYPPPPRYRRRYE..EYYGGGGGGYYE
11 EYHHYYBBVVVYE.EEEYRPRYRREERYEEYGGGGGYYGMYE
12 EYHBBBYBBVVYEEYYYPPRRYEERRRYEEYGGGGYGMMMYE
13 .EYYHBBYVVYEEEYPPPPPRYRRRRYE.EEYGGYMMMYYE.
14 ..EEYHBYBBVYYEYPPPPRYRRRRYEEEYYGGGYGGYEE..
15 ..EYHHBYBBVVYEEYPPPRYRRRREYYEYGGGGYGGMYE..
16 ..EYHHBYBBVVYEEEYRPRYRREERRYEYGGGGYGGMYE..
17 ...EYBHBYBBYEEYYPPRRYEERRRYEEEYGGYGGMYE...
18 ...EEYBBYVVVYEYPPPPRYRRRRYEEYYGGGYMMYEE...
19 ..EYYHHBYBBVVEYPPPPRYRRRRRYYEGGGGYGGMYYE..
20 ..EYHHHHBYBBVYEYPPPRYRRRREEYEGGGYGGMMMYE..
21 ...EYBHHBYBBYEEEYRPRYRREERYEEYGGYGGMMYE...
22 ....EYBBBYBBVEYYPPRRYEERRYEYYGGGYGMMYE....
23 ....EEYHBBYVVEYPPPPRYRRRRRYEGGGYMMMYEE....
24 ...EYYHHHBYBBYEYPPPRYRRRRRYEYGGYGGMMYYE...
25 ....EYHHHBYBBYEYPPPRYRRRRYEEYGGYGGMMYE....
26 .....EYHHHBYBBYEYRPRYRREYEEYGGYGGMMYE.....
27 ......EYBHBYBBYEYPRRYEERYEEYGGYGGMYE......
28 ......EEYBBYBYEEEEEEYRRRYEEEYGYMMYEE......
29 ......EEEYBBYYEEEEEEEERRYEEEYYGGYEEE......
30 ......EVVEYEVVEEYYYYEEVEYYEEEEEYEVVE......
31 ......EVVEEVVVEYYCPYYEVVEEEEEEEEEVVE......
32 ......EVHHHHHVEYCCPPYEVVVVEEEEVVYYVE......
33 ......EVHHHHHVEYCPPRYEVVVVYYVVVVYYVE......
34 ......ECCHHHVVEYYRRYYEVVVVYYVVVVVVHE......
35 ......ECCCCVVVEEYYYYEEVVVVVVVVVVHHHE......
36 ......ECCCCCCCVVEEEEVVVVVVVVCHHHHHHE......
37 .......EECCCCCCCCCCCCCCCCCCCCHHHHEE.......
38 .........EEECCCCCCCCCCCCCCCCCHEEE.........
39 ............EEEEEECCCCCCEEEEEE............
40 ..................EEEEEE..................
'''
if __name__=='__main__':
    if 'paint' in sys.argv: show(paint())
    else: run('P1132',s,38,38,art=ART)
