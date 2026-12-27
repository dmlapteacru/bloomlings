"""python3 main/four.py [out.png]: the four noisiest pictures of the main game drawn again (the owner, 2026-12-27: "Делай. Покажи разницу"): L256, L295, L317, L344.
In the main game's look (one toy lit from the upper left, no background, the 24 round colours, at most nine of them) with the readable scenes' rule: every mass has
one clean light and one clean shade, no hatching. Writes main/four.json (level: rows) and says each picture's numbers."""
import json,os,sys,subprocess
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H+'/..')
from lib import A,E,patches8,lab,de
from collections import Counter
import itertools,math
PAL=json.loads(subprocess.check_output(['node','-e',"const p=require('"+H+"/../../../../tools/rounds/engine/palette.cjs').palette('normal');console.log(JSON.stringify(Object.fromEntries(Object.entries(p).map(([k,v])=>[k,v.color]))))"]))
def solid(g,m,c,light=None,shade=None,out='E',lk=2,k=2,ld=(-1,-1),sd=(1,1)):
    if out: g.fill(g.ring(m),out)
    g.fill(m,c)
    if shade: g.fill({p for p in m if (p[0]+k*sd[0],p[1]+k*sd[1]) not in m},shade)
    if light: g.fill({p for p in m if (p[0]+lk*ld[0],p[1]+lk*ld[1]) not in m and (p[0]+1,p[1]+1) in m and (p[0]+k*sd[0],p[1]+k*sd[1]) in m},light)
    return m
def turn(m,cx,cy,deg):
    """the mask turned about cx, cy (clockwise on the screen), without holes"""
    a=math.radians(-deg);c,s=math.cos(a),math.sin(a);X=[p[0] for p in m];Y=[p[1] for p in m];r=int(max(max(X)-min(X),max(Y)-min(Y))*1.5)+3;mx=(min(X)+max(X))//2;my=(min(Y)+max(Y))//2;o=set()
    for j in range(-60,100):
        for i in range(-60,100):
            x=i+.5-cx;y=j+.5-cy;q=(math.floor(cx+x*c-y*s),math.floor(cy+x*s+y*c))
            if q in m: o.add((i,j))
    return o

def count(R):
    """areas of one colour (the outline E or D joined over corners too) and how many of them have one to three cells; the empty cells do not count"""
    w=len(R[0]);h=len(R);seen=set();P=[]
    for y in range(h):
        for x in range(w):
            c=R[y][x]
            if c=='.' or (x,y) in seen: continue
            q=[(x,y)];seen.add((x,y));n=0
            while q:
                a,b=q.pop();n+=1
                for i in (-1,0,1):
                    for j in (-1,0,1):
                        p=(a+i,b+j)
                        if (c in 'ED' or i*j==0) and 0<=p[0]<w and 0<=p[1]<h and p not in seen and R[p[1]][p[0]]==c: seen.add(p);q.append(p)
            P.append(n)
    return len(P),sum(n<=3 for n in P)
def closed(R):
    """empty cells shut in by the picture take the outline's colour (a hole of a few cells is only a speck)"""
    h=len(R);w=len(R[0]);seen=set();G=[list(r) for r in R]
    for y in range(h):
        for x in range(w):
            if R[y][x]!='.' or (x,y) in seen: continue
            q=[(x,y)];seen.add((x,y));C=[];edge=False
            while q:
                a,b=q.pop();C.append((a,b));edge|=a in(0,w-1) or b in(0,h-1)
                for i,j in ((a+1,b),(a-1,b),(a,b+1),(a,b-1)):
                    if 0<=i<w and 0<=j<h and R[j][i]=='.' and (i,j) not in seen: seen.add((i,j));q.append((i,j))
            if not edge and len(C)<=6:
                for a,b in C: G[b][a]='D' if any('D' in r for r in R) else 'E'
    return [''.join(r) for r in G]
def specks(R,n=3):
    """an area of one to n cells takes the colour most of its neighbours have (the outline first): no lone cells are left"""
    h=len(R);w=len(R[0]);G=[list(r) for r in R]
    for _ in range(4):
        seen=set();ch=False
        for y in range(h):
            for x in range(w):
                c=G[y][x]
                if c in '.ED' or (x,y) in seen: continue
                q=[(x,y)];seen.add((x,y));C=[];N=Counter()
                while q:
                    a,b=q.pop();C.append((a,b))
                    for i,j in ((a+1,b),(a-1,b),(a,b+1),(a,b-1)):
                        if 0<=i<w and 0<=j<h:
                            if G[j][i]==c:
                                if (i,j) not in seen: seen.add((i,j));q.append((i,j))
                            elif G[j][i]!='.': N[G[j][i]]+=1
                if len(C)<=n and N:
                    t=N.most_common(1)[0][0];ch=True
                    for a,b in C: G[b][a]=t
        if not ch: break
    return [''.join(r) for r in G]
def mirror(m,w): return {(w-1-i,j) for i,j in m}
def bow(g,w,y,c,light,shade,L=13,tail=8):
    """a ribbon bow about the middle of a picture w wide, its knot's top at y, each loop L long: pinched at the knot, wide and round at its end, a crease; two tails"""
    x=w/2
    for s in (0,1):
        f=(lambda m:mirror(m,w)) if s else (lambda m:m)
        t=f(g.poly([(x-1,y+5),(x-1,y+8),(x-6,y+7+tail),(x-8,y+4.6+tail),(x-11.5,y+5+tail)]));solid(g,t,c)
        l=f(g.poly([(x-2,y+1.5),(x-L*.5,y-1),(x-L*.8,y-2),(x-L,y-1),(x-L-1,y+1.5),(x-L-1,y+5),(x-L,y+7.6),(x-L*.8,y+8.4),(x-L*.5,y+7.4),(x-2,y+5)]));solid(g,l,c,light,shade,k=2,sd=(0,1),lk=2,ld=(0,-1))
        g.fill(f(g.rect(int(x-6),y+3,4,1)),'E')
    k=g.rect(int(x-3),y,6,7,1);solid(g,k,c,light,shade,k=2,sd=(0,1),lk=1,ld=(0,-1))

def lavender():
    W=41;g=A(W,42,'.')
    # each head: the middle column of its top whorl, its top row, the lean a whorl, body, the line under a whorl
    heads=[(4,11,2,'V','E'),(36,11,-2,'V','E'),(11,4,1,'H','V'),(29,4,-1,'H','V'),(20,1,0,'H','V')]
    for cx,top,dx,c,l in heads:
        x=cx+dx*3+.5;y=top+16;e=20.5+(cx-20)*.07;m=g.poly([(x-1.4,y-2),(x+1.4,y-2),(e+1.4,33),(e-1.4,33)]);solid(g,m,'G',out='M')
    solid(g,g.poly([(17.5,32),(23.5,32),(26.5,41),(14.5,41)]),'G');g.fill(g.rect(19,34,1,7)|g.rect(22,34,1,7),'M')
    for cx,top,dx,c,l in heads:
        al=set();ln=set()
        for i in range(4):
            r=[1,2,3,3][i]
            for j,q in enumerate((r-1,r,r,r)): row={(cx+dx*i+k,top+i*4+j) for k in range(-max(q,0),max(q,0)+1)};al|=row;ln|=row if j==3 else set()
        solid(g,al,c);g.fill(ln,l)
    bow(g,W,26,'Y','C','O',L=11,tail=7);return g
def wheat():
    W=42;g=A(W,42,'.')
    for x in (11,21,31):
        e=21+(x-21)*.1;solid(g,g.poly([(x-1.4,18),(x+1.4,18),(e+1.4,34),(e-1.4,34)]),'G',out='M')
    solid(g,g.poly([(18,33),(24,33),(27,41),(15,41)]),'G');g.fill(g.rect(19,34,1,7)|g.rect(22,34,1,7),'M')
    P=[(0,-5.4),(2.4,-1.8),(3,1.2),(2,3.8),(0,5),(-2,3.8),(-3,1.2),(-2.4,-1.8)]
    def grain(cx,cy,deg,s,c,sh,awn=True,lt=False):
        a=math.radians(deg);p,q=math.cos(a),math.sin(a);m=g.poly([(cx+(x*p-y*q)*s,cy+(x*q+y*p)*s) for x,y in P])
        if awn and 5<cx+8*s*q<37:
            for t in range(4): i,j=math.floor(cx+(5.2+t)*s*q),math.floor(cy-(5.2+t)*s*p);g.fill({(i,j)},'E')
        solid(g,m,c,'C' if lt else None,sh,k=2,sd=(1,0),lk=1,ld=(-1,0))
    def ear(cx,cy,deg,n,c,sh):
        a=math.radians(deg);u=(math.sin(a),-math.cos(a));v=(math.cos(a),math.sin(a))
        for k in range(n):
            for s in (-1,1): grain(cx+u[0]*k*5.6+v[0]*s*3.3,cy+u[1]*k*5.6+v[1]*s*3.3,deg+s*24,.95,c,sh)
        grain(cx+u[0]*(n*5.6-.6),cy+u[1]*(n*5.6-.6),deg,1.08,c,sh,lt=True)
    ear(10.5,19.5,-20,2,'Y','O');ear(31.5,19.5,20,2,'Y','O');ear(21,20,0,2,'Y','O')
    bow(g,W,25,'R','P',None,L=14,tail=9);return g
def rosemary():
    W=42;g=A(W,41,'.')
    def leaf(cx,cy,deg,c,l=7.4,w=4.4):
        a=math.radians(deg);u=(math.sin(a),-math.cos(a));v=(math.cos(a),math.sin(a));Q=[(0,0),(.35*l,.5*w),(.7*l,.42*w),(l,0),(.7*l,-.42*w),(.35*l,-.5*w)]
        m=g.poly([(cx+u[0]*p+v[0]*q,cy+u[1]*p+v[1]*q) for p,q in Q]);solid(g,m,c,out='D')
    def sprig(cx,cy,deg,n,c,step=5,s=1):
        a=math.radians(deg);u=(math.sin(a),-math.cos(a))
        for k in range(n):
            for q in (-1,1): leaf(cx+u[0]*k*step,cy+u[1]*k*step,deg+q*42,c,7.2*s)
        leaf(cx+u[0]*(n*step-2),cy+u[1]*(n*step-2),deg,c,8*s)
    sprig(10,28,-17,3,'M',s=.95);sprig(32,28,17,3,'M',s=.95);sprig(14.5,27.5,-7,3,'G',5.6);sprig(27.5,27.5,7,3,'G',5.6);sprig(21,28,0,4,'L',5)
    for x,y in ((9,16),(31,11),(27,21)):
        m=g.rect(x,y,3,7)|g.rect(x-2,y+2,7,3);solid(g,m,'H',out='D');g.fill(g.rect(x,y+2,3,3),'V')
    b=g.poly([(4,33),(38,33),(33,38),(29,40),(13,40),(9,38)]);solid(g,b,'C',out='D')
    g.fill({p for p in b if p[0]>22+(37-p[1])*.8},'Z');g.fill({p for p in b if p[0]>28+(37-p[1])*.9},'X')
    r=g.rect(2,29,38,3);solid(g,r,'C',out='D');g.fill({p for p in r if p[0]>27},'Z')
    return g
def popper():
    W=42;g=A(W,42,'.');T=(4.5,36);C=(24.5,16.5);L=math.hypot(C[0]-T[0],C[1]-T[1]);u=((C[0]-T[0])/L,(C[1]-T[1])/L);v=(-u[1],u[0])
    cells=[(i,j) for j in range(42) for i in range(42)];uv={(i,j):((i+.5-T[0])*u[0]+(j+.5-T[1])*u[1],(i+.5-T[0])*v[0]+(j+.5-T[1])*v[1]) for i,j in cells}
    def ribbon(P,w,c,shade=None):
        m=set()
        for k in range(len(P)-1):
            for t in range(31): x=P[k][0]+(P[k+1][0]-P[k][0])*t/30;y=P[k][1]+(P[k+1][1]-P[k][1])*t/30;m|={p for p in cells if (p[0]+.5-x)**2+(p[1]+.5-y)**2<=(w/2)**2}
        solid(g,m,c,None,shade)
    # the winding key: a stem out of the cone's side and two round wings with holes
    disc=lambda x,y,r:{p for p in cells if (p[0]+.5-x)**2+(p[1]+.5-y)**2<=r*r}
    q=(4.5+u[0]*17+v[0]*13.6,36+u[1]*17+v[1]*13.6);w1=(q[0]+u[0]*5,q[1]+u[1]*5);w2=(q[0]-u[0]*5,q[1]-u[1]*5)
    key={p for p in cells if abs(uv[p][0]-17)<1.7 and 5<uv[p][1]<14}|disc(*w1,4.3)|disc(*w2,4.1);solid(g,key,'Y',None,'O',k=2)
    for x,y in (w1,w2): g.fill(disc(x,y,1.6),'E')
    cone={p for p in cells if 1<uv[p][0]<=L and abs(uv[p][1])<=1.6+uv[p][0]*.36};solid(g,cone,'B')
    g.fill({p for p in cone if 7<uv[p][0]<=12 or 17<uv[p][0]<=22},'W');lo={p for p in cone if uv[p][1]>.32*(1.6+uv[p][0]*.36)}
    g.fill({p for p in lo if g.a[p[1]][p[0]]=='B'},'N');g.fill({p for p in lo if g.a[p[1]][p[0]]=='W'},'S')
    rim={p for p in cells if ((uv[p][0]-L)/5)**2+(uv[p][1]/13.4)**2<=1};solid(g,rim,'Y');g.fill({p for p in rim if uv[p][1]>4},'O');g.fill({p for p in cells if ((uv[p][0]-L-.6)/2.9)**2+(uv[p][1]/10.6)**2<=1},'E')
    wave=lambda x1,y1,x2,y2,am,n:[(x1+(x2-x1)*t/40+am*math.sin(t/40*n*math.pi)*(y2-y1)/math.hypot(x2-x1,y2-y1),y1+(y2-y1)*t/40-am*math.sin(t/40*n*math.pi)*(x2-x1)/math.hypot(x2-x1,y2-y1)) for t in range(41)]
    ribbon(wave(23,16,14,2.5,3.4,3),3.3,'R');ribbon(wave(28,17,37.5,4,3.4,3),3.3,'G')
    for x,y,c in ((24,2,'Y'),(4,8,'G'),(4,16,'B'),(38,14,'R'),(37,23,'B')): solid(g,g.rect(x,y,3,3),c)
    return g
F={256:popper,295:rosemary,317:lavender,344:wheat};WAS={256:'P0372',295:'P1167',317:'P1157',344:'P1107'}
if __name__=='__main__':
    from PIL import Image,ImageDraw
    out={};im=Image.new('RGB',(4*640,2*640),'#d9d2c4');d=ImageDraw.Draw(im)
    def put(r,X,Y,s=14):
        for y,q in enumerate(r):
            for x,k in enumerate(q):
                if k!='.': d.rectangle([X+x*s,Y+y*s,X+x*s+s-1,Y+y*s+s-1],fill=PAL[k])
    for i,(n,f) in enumerate(F.items()):
        r=specks(closed(f().rows()));out[n]=r;old=json.load(open(f'{H}/../../pictures/{WAS[n]}.json'))['rows']
        body=[''.join(c for c in q) for q in r];v=Counter(''.join(r));v.pop('.',0);p8=lambda R:(lambda P:P)(patches8([q.replace('.','.') for q in R]))
        D=min((round(de(lab(PAL[a]),lab(PAL[b])),1),a+b) for a,b in itertools.combinations(v,2));print(n,len(r[0]),'x',len(r),'N',sum(v.values()),'colours',len(v),'patches',count(r),'was',count(old),'closest',D,dict(v))
        put(old,20+i*640,20);put(r,20+i*640,660)
    json.dump(out,open(H+'/four.json','w'));im.save(sys.argv[1] if len(sys.argv)>1 else '/tmp/four.png')
