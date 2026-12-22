import sys; sys.path[:0]=['/home/user/bloomlings/content/rounds/redraw-2026-12-21','.']
from view import *; import collections
P=json.load(open('pal4.json'));out={};it=[];BR={43,50,60}
def fewer(rows,k):
    """At most k materials: again and again the colour that changes the picture least goes into its nearest one (its cells × the distance, more where it borders that colour: a detail would vanish)."""
    log=''
    while True:
        cnt=collections.Counter(''.join(rows));cnt.pop('.',0)
        if len(cnt)<=k and min(cnt.values())>=6: return rows,log
        adj=collections.Counter();h=len(rows);w=len(rows[0])
        for y in range(h):
            for x in range(w):
                for u,v in((x+1,y),(x,y+1)):
                    if u<w and v<h and rows[y][x]!=rows[v][u]: adj[frozenset((rows[y][x],rows[v][u]))]+=1
        def cost(a,b): return cnt[a]*de00(P[a],P[b])**1.3+2.2*adj[frozenset((a,b))]*de00(P[a],P[b])
        c=[a for a in cnt if cnt[a]<6] if len(cnt)<=k else list(cnt)
        a,b=min(((a,b) for a in c for b in cnt if a!=b),key=lambda t:cost(*t));rows=[r.replace(a,b) for r in rows];log+=f' {a}→{b}({cnt[a]})'
if __name__=='__main__':
    d=collections.Counter()
    for o in ALL:
        n=o['n'];f=f"{S}/out/main-{n}.json"
        if o['set']!='main' or not os.path.exists(f) or n in BR: continue
        r=json.load(open(f))['rows'];old=len(set(''.join(o['rows']))-set('.#b'));new=len(set(''.join(r))-{'.'});k=max(9,min(10,old)) if n>9 else 9
        q,log=fewer(r,k);out[str(n)]=q;d[old,new,len(set(''.join(q))-{'.'})]+=1
        if log: it.append((r,P,f'{n} {new}')); it.append((q,P,f"{n} {len(set(''.join(q))-{'.'})}{log}"))
    print(sorted(d.items()),len(it)//2);json.dump(out,open('main_rows.json','w'))
    for i in range(0,len(it),72): grid(it[i:i+72],12,160,f'fold{i//72}.png')
