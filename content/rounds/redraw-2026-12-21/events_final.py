import sys; sys.path[:0]=['/tmp/claude-0/s/053257380659/scratchpad/lv','/home/user/bloomlings/content/rounds/redraw-2026-12-21']
from shrink import *; from tune import tune; from multiprocessing import Pool
SC=None
FACES={'easter-3','easter-16','easter-28','easter-42'}  # small faces: these scenes keep the most cells
def loss(a,b):
    """How much of the scene is told differently after it was drawn on fewer cells: mean colour difference, the small contrasting things most."""
    (r,p),(q,p2)=a,b;h,w=len(r),len(r[0]);H,W=len(q),len(q[0]);t=0
    for y in range(h):
        for x in range(w):
            c=q[int((y+.5)*H/h)][int((x+.5)*W/w)]
            if c!=r[y][x]: t+=min(40,de00(p[r[y][x]],p[c]))
    return t/h/w
def sizes(n,lo=1400,hi=2700): return [lo*(hi/lo)**(i/(n-1)) for i in range(n)]
def one(a):
    k,o,p,A,side=a;q=shrink(o['rows'],p,*side) if side else A;return k,q,loss((A,p),(q,p))
def pal(a):
    k,rows,p=a;cs=sorted(set(''.join(rows))-set('.#~'));h=[p[c] for c in cs];best=None
    for goal,dr in ((22,5),(22,7),(21,9),(20,11),(20,14)):
        r,D=tune(h,dr,6000,seed=1);m=D.min();best=(dict(zip(cs,r)),m,dr)
        if m>=goal: break
    return k,best
if __name__=='__main__':
    SC=make();out={}
    with Pool(3) as P:
        for s in ('valentine','easter','summer-fest'):
            L=[(k,*v) for k,v in SC.items() if k.startswith(s+'-')]
            mid=P.map(one,[(k,o,p,a,(round(o['w']*(1700/(o['w']*o['h']))**.5),round(o['h']*(1700/(o['w']*o['h']))**.5))) for k,o,p,a,c in L])
            rank=sorted(mid,key=lambda t:t[2]+(9 if t[0] in FACES else 0));S_=sizes(len(L));job=[]
            for (k,_,_),z in zip(rank,S_):
                o,p,a,c=SC[k];f=(z/(o['w']*o['h']))**.5;job.append((k,o,p,a,(round(o['w']*f),round(o['h']*f)) if f<.985 else None))
            for k,q,l in P.map(one,job): out[k]=dict(rows=q,pal={c:SC[k][1][c] for c in set(''.join(q))},loss=round(l,2))
        for o in ALL:
            k=f"{o['set']}-{o['n']}"
            if o['set']!='main' and k not in out: r=json.load(open(f'{S}/out/{k}.json'));out[k]=dict(rows=r['rows'],pal=r['pal'],loss=0)
        for k,(pl,m,dr) in P.map(pal,[(k,v['rows'],v['pal']) for k,v in out.items()],chunksize=4): out[k].update(pal0=out[k]['pal'],pal=pl,de=round(float(m),1),drift=dr)
    json.dump(out,open('events.json','w'),ensure_ascii=False)
    import collections
    print(collections.Counter(int(v['de']) for v in out.values()),collections.Counter(v['drift'] for v in out.values()));print(sorted((v['de'],k) for k,v in out.items())[:12])
