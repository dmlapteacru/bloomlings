"""Puts the readable pictures into the events: python3 apply.py [--repo] [event ...] (without it only says what would change). The large scenes from work/<code>.json
(python3 check.py writes them), the small ones from small-<event>.json: the same codes, version + 1, their colours in palette-clean.json. A picture whose
cells changed loses its bank (its levels are built again); one with only new colours keeps its candidates but those with accents."""
import sys,glob
from lib import *
H=os.path.dirname(os.path.abspath(__file__));GO='--repo' in sys.argv;OLD=json.load(open(H+'/was.json'));EV=('valentine','easter','summer-fest')
def w(f,o):
    if GO: open(f,'w').write(json.dumps(o,ensure_ascii=False,indent=1)+'\n')
for ev in [a for a in sys.argv[1:] if a in EV] or EV:
    D=B+f'content/events/{ev}';N={c:v for c,v in json.load(open(f'{H}/small-{ev}.json')).items()};miss=[]
    for c,v in OLD.items():
        if v['event']!=ev: continue
        f=f'{H}/work/{c}.json'
        if os.path.exists(f): N[c]=json.load(open(f))
        else: miss.append(c)
    M=json.load(open(f'{D}/rounds/pictures/manifest.json'));by={p['id']:p for p in M['pictures']};pal=json.load(open(f'{D}/palette-clean.json'));new=same=0
    for c,v in sorted(N.items()):
        f=f'{D}/rounds/pictures/{c}.json';p=json.load(open(f));rows=[''.join(x if x.isupper() else '.' for x in r) for r in v['rows']];ch=p['rows']!=rows;pal[c]={k:v['pal'][k] for k in sorted(set(''.join(rows))-{'.'})}
        if ch:
            p['version']=p.get('version',1)+1;p.update(rows=rows,w=len(rows[0]),h=len(rows));m=by[c];n=sum(x!='.' for r in rows for x in r)
            for q in (p,m): q['redrawn']='2026-12-26'
            m.update(version=p['version'],w=p['w'],h=p['h'],N=n,colours=len(pal[c]))
            if 'N' in p: p['N']=n
            if 'colours' in p: p['colours']=len(pal[c])
            w(f,p);w(f'{D}/rounds/bank/{c}.json',dict(picture=c,candidates=[],rejected=[]));new+=1
        else:
            f=f'{D}/rounds/bank/{c}.json';b=json.load(open(f));k=[x for x in b['candidates'] if not x['level'].get('recolor')]
            if len(k)!=len(b['candidates']): b['candidates']=k;w(f,b)
            same+=1
    w(f'{D}/rounds/pictures/manifest.json',M);w(f'{D}/palette-clean.json',pal);sz=[sum(len(r) for r in v['rows']) for v in N.values()]
    print(ev,'pictures',len(N),'redrawn',new,'only colours',same,'not drawn yet',miss,'2000+:',sum(s>=2000 for s in sz))
