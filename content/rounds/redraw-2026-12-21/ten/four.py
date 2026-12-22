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
def approved(n,cmap,pad,edit=None):
    """The owner's approved picture of level n in the game's colours on a wider canvas; pad = left, right, top, bottom (the edge cells go on)."""
    r=[''.join(cmap.get(c,c) for c in q) for q in json.load(open(H+f'/../out/main-{n}.json'))['rows']];l,k,t,b=pad
    if edit: r=edit([list(q) for q in r])
    r=[q[0]*l+''.join(q)+q[-1]*k for q in (''.join(q) for q in r)];r=[r[0]]*t+r+[r[-1]]*b
    p=Pic(len(r[0]),len(r));p.g=[list(q) for q in r];return p
def subject(p,back,seeds=()):
    """The cells that no way from the picture's edge over the background's colours reaches."""
    q=[(x,y) for y in range(p.H) for x in range(p.W) if (x in (0,p.W-1) or y in (0,p.H-1)) and p.g[y][x] in back];seen=set(q)
    while q:
        x,y=q.pop()
        for a,b in((1,0),(-1,0),(0,1),(0,-1)):
            u,v=x+a,y+b
            if 0<=u<p.W and 0<=v<p.H and (u,v) not in seen and p.g[v][u] in back: seen.add((u,v));q.append((u,v))
    return {(x,y) for y in range(p.H) for x in range(p.W)}-seen
def dino():            # L43: the approved dinosaur in the lake; its bridges from the brown shore and from the foam
    def e(g):
        for y in (14,15,16):
            for x in range(37):
                if g[y][x]=='M' and (x>(27 if y==16 else 28) or x<(1 if y==14 else 3)): g[y][x]='E'
        for y in range(23,29):
            for x in range(37): g[y][x]={'N':'B'}.get(g[y][x],g[y][x])
        for x in (4,5): g[20][x]='W'
        return g
    p=approved(43,{},(2,1,0,0),e);low={(x,y) for y in range(22,p.H) for x in range(p.W)};far=subject(p,'SBWEOY')-low
    return close(p,far,[('left',16),('left',20)])
def rose():            # L50: the approved rose window; its bridges up the ivy and the ladder
    def e(g):
        g+=[['Z']*34 for _ in range(3)]
        for y in range(34,37): g[y][4]=g[y][29]='A'
        for x,y in ((x,y) for y in range(37) for x in range(34)):
            if (x-16.5)**2+(y-16.5)**2<=14.6**2: continue
            if ((x-8.5)/5.6)**2+((y-34)/3.4)**2<=1 or 11<=x<=13 and 29<=y<=34 or (x-6)**2+(y-29)**2<=5: g[y][x]='M'
            if x in (19,24) and y>=30 or y in (32,35) and 19<=x<=24: g[y][x]='A'
        return g
    p=approved(50,{'H':'C','S':'C'},(0,0,0,0),e)
    far={(x,y) for y in range(p.H) for x in range(p.W) if (x-16.5)**2+(y-16.5)**2<=13.6**2};return close(p,far,[('bottom',13),('bottom',19)])
def snail():           # L60: the approved snail with its house; its bridges from the pebbles and from the strawberries
    def e(g):
        for x,y in ((x,y) for y in range(31) for x in range(36)):
            if y>=27: g[y][x]='G'
        return g
    p=approved(60,{'J':'E','P':'R','C':'W','Y':'W'},(2,4,1,3),e);g=p.g
    for y in range(p.H):
        for x in range(38,p.W):
            if g[y][x]=='E': g[y][x]='G'
    far=subject(p,'SG')
    for y in range(p.H):
        for x in range(p.W):
            if (x,y) in far: continue
            if 29<=y<=32 and abs(x-19)<=2+(y-29)*1.3: g[y][x]='X'
            if x>=36 and ((x-39.6)/2.6)**2+((y-20.4)/4.4)**2<=1: g[y][x]='R'
            elif x>=38 and 14<=y<=16 and (x+y)%4: g[y][x]='G'
    for x in (18,19,20): g[27][x]='W'          # no dark line at the two landings: the belly's and the shell's own colours meet the bridge
    for y in (17,18,19): x=max(x for x in range(p.W) if (x,y) in far);g[y][x]='A'
    return close(p,far,[('bottom',19),('right',18)])
if __name__=='__main__':
    o={}
    for k,f in {'23':fountain,'43':dino,'50':rose,'60':snail}.items():
        if len(sys.argv)>1 and k not in sys.argv[1:]: continue
        r,a=f();o[k]=r;print(k,'anchors',[r[y][x] for x,y in a])
    json.dump(o,open(H+'/four.json','w'))
