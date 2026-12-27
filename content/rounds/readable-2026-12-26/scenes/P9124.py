from summer_kit import *
CAB=['..CCC..','.CCCCC.','CCCCCCC','CYYYYYC','CYYYYYC','CCCCCCC','.CCCCC.']
def tent(g,x,w,y,h,cols,flag):
    """a round tent: a striped cone, a scalloped rim, a striped wall"""
    cx=x+w/2;f=g.poly([(cx+.5,y-7),(cx+7,y-4.6),(cx+.5,y-2)]);g.fill(g.rect(int(cx),y-7,1,8),'K');line(g,f);g.fill(f,flag)
    b=g.rect(x+1,y+h,w-2,30);line(g,b);stripes(g,b,cols[1]+cols[0],3,x+1)
    r=g.poly([(cx,y),(x+w,y+h),(x,y+h)]);m=set(r)
    n=5
    for k in range(n): a=x+round(k*w/n);e=x+round((k+1)*w/n);m|=g.rect(a,y+h,e-a,2)|g.rect(a+1,y+h+2,e-a-2,1)
    line(g,m)
    for p in m:
        t=(p[0]+.5-cx)/max(.6,min(1,(p[1]+.5-y)/h)*w/2);g.fill({p},cols[min(n-1,max(0,int((t+1)/2*n)))%2])
def draw():
    g=A(50,50,'V')
    for a in ((-5,5,15,8),(39,1,18,8)): cloud(g,*a,'P')
    body(g,E(-14,29,78,40),'D')
    # the legs of the wheel, the rim, the spokes
    cx,cy,r=25,19.5,15
    for a,b in (((25,20),(16,50)),((25,20),(34,50))): beam(g,a,b,1.1,'W')
    o=disc(cx,cy,r+1.1)-disc(cx,cy,r-1.1)
    for k in range(4): beam(g,(cx-math.cos(k*math.pi/4)*r,cy-math.sin(k*math.pi/4)*r),(cx+math.cos(k*math.pi/4)*r,cy+math.sin(k*math.pi/4)*r),.6,'K',False)
    line(g,o);g.fill(o,'Y')
    for k,c in enumerate('RSPORSPO'):
        a=-math.pi/2+k*math.pi/4;x=int(cx+math.cos(a)*r);y=int(cy+math.sin(a)*r);pic(g,x-3,y-3,CAB,dict(C=c))
    m=disc(cx,cy,4.6);line(g,m);g.fill(m,'R');star(g,21,15,8,8,'Y',out=False)
    # the fence and the tents
    boards(g,12,43,5,9,4,'O')
    tent(g,-3,17,33,8,'RW','Y');tent(g,36,17,33,8,'YW','R')
    return g
