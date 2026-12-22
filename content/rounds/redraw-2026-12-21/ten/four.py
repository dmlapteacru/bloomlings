"""The four bridge pictures (17 §8 «Только контур»): the subject inside a neutral line one cell wide ('#'), two bridge sites ('b') on it, each
with an approach of its own colour. finish() is the contour helper of the first contour pictures."""
import json,math,sys,os
H=os.path.dirname(os.path.abspath(__file__));sys.path[:0]=[H,H+'/../../experiments/contour-bridges-51']
from art import *;from contour import finish
def close(p,far,sites):
    e=[k for k in far if k[0] in (0,p.W-1) or k[1] in (0,p.H-1)]
    if e: print('on the edge',sorted(e))
    # the walkway runs round the picture: a row of outside cells, so that a line on the picture's edge stays a line
    g=[['S']*(p.W+2)]+[['S']+q+['S'] for q in p.g]+[['S']*(p.W+2)];m=[[(x-1,y-1) in far for x in range(p.W+2)] for y in range(p.H+2)]
    r,a=finish(g,m,[(s,k+1) for s,k in sites],fill=None);return [q[1:-1] for q in r[1:-1]],[(x-1,y-1) for x,y in a]
def put(p,far,l,line=None):
    before={(x,y):p.g[y][x] for y in range(p.H) for x in range(p.W)};p.put(l,line)
    far|={k for k in l.c if 0<=k[0]<p.W and 0<=k[1]<p.H}
    if line:
        for x,y in l.c:
            for a,b in((1,0),(-1,0),(0,1),(0,-1)):
                if 0<=x+a<p.W and 0<=y+b<p.H: far.add((x+a,y+b))
def fountain():        # L23: the fountain in the square
    p=Pic(34,32,'S');far=set()
    p.put(p.layer().ell(27,5,4.6,2.2,'C').ell(29.6,4,3,2.6,'C'))
    p.put(p.layer().rect(0,22,34,33,'L').poly([(0,24.6),(9,24.6),(9,27.4),(0,28.6)],'A').rect(0,30,34,33,'A'))
    p.put(p.layer().rect(2.2,18,4.6,24,'E'));p.put(p.layer().ell(4,13.6,6.4,6,'G').ell(3,11,4.4,4,'G'))
    p.put(p.layer().rect(30,20,31.6,24,'E'));p.put(p.layer().ell(31,16.4,3.4,4.6,'G'))
    put(p,far,p.layer().rect(17,12,21,24,'C').rect(19.6,12,21,24,'X'),'D')
    for s in (1,-1):
        X=lambda x:19+s*(x-19)
        for x0,y0,x1,y1 in ((19.6,4,22.4,5.4),(22.4,5.4,23.6,8.6),(23,14,26.4,15.6),(26.4,15.6,27.8,21.4)): put(p,far,p.layer().line(X(x0),y0,X(x1),y1,1.7,'B'))
    put(p,far,p.layer().rect(18.1,1.4,19.9,8,'B').rect(18.1,1.4,19,8,'C'))
    put(p,far,p.layer().poly([(12.6,8.4),(25.4,8.4),(23,11.6),(15,11.6)],'C').rect(12,8,26,9,'B').rect(20,10,26,12,'X',on='C'),'D')
    put(p,far,p.layer().poly([(9.6,15),(28.4,15),(25,19.4),(13,19.4)],'C').rect(9,14.6,29,16,'B').rect(20,17,29,20,'X',on='C'),'D')
    put(p,far,p.layer().rect(10.6,22.4,27.4,28.6,'C').rect(10,22,28,24,'B').rect(12,22,15,23,'C').rect(22,22,25,23,'C').rect(24,24,28,29,'X',on='C').fill(lambda x,y:int(x)%5==3 and y>24.9,'X',on='C'),'D')
    return close(p,far,[('left',16),('left',26)])
def dino():            # L43: a long-necked dinosaur in the lake
    p=Pic(37,31,'S');far=set()
    p.put(p.layer().ell(13,5,3.9,3.9,'Y'),'O')
    p.put(p.layer().ell(21,8,3.6,1.8,'W').ell(19,7,2.6,2.2,'W'))
    p.put(p.layer().rect(0,19,38,31,'B'))
    p.put(p.layer().poly([(0,9.6),(7,10),(9.6,13),(9.8,16.6),(0,17)],'E').rect(0,9,9,11,'O',on='E'))
    p.put(p.layer().poly([(0,20),(5,21),(7.4,24),(6,31),(0,31)],'O').ell(2,20,2,1.6,'O'))
    l=p.layer().ell(17.6,18.4,9.6,6.6,'G').line(22.6,18,28.4,6.6,5,'G').ell(29.6,5.2,3.9,3.1,'G').ell(32.4,6.2,2.3,1.9,'G').poly([(10,15),(13,22.6),(6.4,22.4),(3.6,18.2)],'G')
    l.fill(lambda x,y:y>20.4+.02*(x-17)**2,'L',on='G').fill(lambda x,y:(x-22.6)*(6.6-18)-(y-18)*(28.4-22.6)<-6 and x>21 and y>9 and y<=20.4+.02*(x-17)**2,'L',on='G')
    for x in (13,17,21): l.rect(x,13.4,x+2,15.4,'M',on='G')
    l.fill(lambda x,y:y>24.2,'B');[l.c.pop(k) for k in list(l.c) if k[1]>23]
    put(p,far,l,'M');put(p,far,p.layer().rect(29,3,31,5.9,'W').rect(30,4,31,6,'M'));put(p,far,p.layer().dots('M',(31,7),(32,7),(33,6),(17,17)))
    p.put(p.layer().rect(10,26,16,27,'W').rect(23,27.6,30,28.6,'W').rect(30,21,36,22,'W').rect(14,29,19,30,'W'))
    return close(p,far,[('left',13),('left',20)])
def rose():            # L50: the cathedral's rose window
    p=Pic(34,36,'Z');c=17;far=set()
    for y in range(36):
        for x in range(34):
            if y%6==5 or (x+(0 if y//6%2 else 5))%10==0: p.g[y][x]='E'
    p.put(p.layer().ell(c,16.6,16.4,16.4,'C'),None);l=p.layer().ell(c,16.6,12.6,12.6,'D')
    for k in range(8):
        w=k*math.pi/4-math.pi/2;l.ell(c+8.6*math.cos(w),16.6+8.6*math.sin(w),2.9,2.9,'V' if k%2==0 else 'B').ell(c+8.6*math.cos(w),16.6+8.6*math.sin(w),1.1,1.1,'C')
        w+=math.pi/8;l.ell(c+11*math.cos(w),16.6+11*math.sin(w),.9,.9,'Y')
    for k in range(8): w=k*math.pi/4;l.ell(c+4*math.cos(w),16.6+4*math.sin(w),1.5,1.5,'R')
    l.ell(c,16.6,2.5,2.5,'D').ell(c,16.6,2,2,'Y');put(p,far,l)
    v=p.layer().poly([(3,36),(14.6,36),(13.2,30.4),(15,28),(12.4,28),(9,31)],'M').ell(5.6,32.4,3.2,2.2,'M').ell(11.6,31.6,3,2.4,'M').ell(3.6,28.6,2,1.6,'M').line(4,28,5,33,1.2,'M')
    q=p.layer().line(20,28,19,36,1.5,'E').line(25,26,26.4,36,1.5,'E')
    for y in (30.5,33.5): q.line(20,y,26,y,1.3,'E')
    for t in (v,q):
        for k in [k for k in t.c if k in far or any((k[0]+a,k[1]+b) in far for a,b in((1,0),(-1,0),(0,1),(0,-1)))]: del t.c[k]
        p.put(t)
    p.g[30][20]=p.g[30][19]='E';p.g[30][14]=p.g[30][13]=p.g[31][14]=p.g[31][13]=p.g[32][13]='M';return close(p,far,[('bottom',14),('bottom',19)])
def snail():           # L60: the snail with its house
    p=Pic(39,33,'S');far=set()
    p.put(p.layer().rect(0,21,39,33,'G'))
    put(p,far,p.layer().rect(28,3.6,31,8,'A').rect(26.6,2.4,32.4,4,'R'),'E')
    for x in (4.4,10.4): put(p,far,p.layer().line(x,5,x+.6,11,1.4,'Z'),'E');put(p,far,p.layer().ell(x+.1,4.4,2.5,2.5,'W').rect(x-.4,3.6,x+1.6,5.9,'E'),'E')
    put(p,far,p.layer().ell(7.6,14.6,5.6,6,'Z').rect(2.6,15,12.6,26,'Z').rect(2.6,22,32,26.6,'Z').ell(32,24.8,3.4,1.9,'Z').rect(6,25,33,26.6,'C',on='Z'),'E')
    l=p.layer().ell(22.6,14.6,10.4,10,'O');sx,sy=22.6,14.4
    for k in range(0,1000):
        t=k/1000*5.2*math.pi;r=.5+t*.56
        if r<9.4: l.ell(sx+r*math.cos(t+.6),sy+r*math.sin(t+.6),.75,.75,'E',on='O')
    l.fill(lambda x,y:((x-21)/10)**2+((y-13)/9.8)**2>1,'A',on='O').line(15.6,10.6,17.6,7.6,1.5,'C',on='O');put(p,far,l,'E')
    put(p,far,p.layer().dots('E',(5,14),(5,15),(10,14),(10,15),(6,18),(7,19),(8,19),(9,18)).dots('R',(3,17),(4,17),(11,17),(12,17)))
    r,a=close(p,far,[('bottom',17),('right',14)]);r=[list(x) for x in r];(ax,ay),(bx,by)=a
    for y in range(p.H):
        for x in range(p.W):
            if r[y][x]=='G' and y>=ay and abs(x-ax)<=1.6+(y-ay)*.7: r[y][x]='X'
            if r[y][x] in 'SG' and x>=bx and ((x-bx-1.4)/2.6)**2+((y-by-.4)/3.4)**2<=1: r[y][x]='R'
            elif r[y][x] in 'S' and x>=bx-1 and by-6<=y<=by-3 and abs(x-bx-2)<=2: r[y][x]='G'
    return [''.join(x) for x in r],a
if __name__=='__main__':
    o={}
    for k,f in {'23':fountain,'43':dino,'50':rose,'60':snail}.items():
        if len(sys.argv)>1 and k not in sys.argv[1:]: continue
        r,a=f();o[k]=r;print(k,'anchors',[r[y][x] for x,y in a])
    json.dump(o,open(H+'/four.json','w'))
