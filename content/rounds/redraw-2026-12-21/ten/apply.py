#!/usr/bin/env python3
"""python3 apply.py [--repo] n…: puts the redrawn pictures of these levels (six.json, four.json) into ROUNDS_DIR (a trial copy; --repo: content/rounds): the same codes,
version + 1; what each level was goes to ten/was.json (once), the level leaves its place and the picture's bank is emptied, as apply_main.py."""
import json,os,sys
from collections import Counter
H=os.path.dirname(os.path.abspath(__file__));A=sys.argv[1:];repo='--repo' in A;R=os.path.abspath(H+'/../..') if repo else os.environ['ROUNDS_DIR']
N={**json.load(open(H+'/six.json')),**json.load(open(H+'/four.json'))};M=json.load(open(R+'/pictures/manifest.json'));by={p['id']:p for p in M['pictures']}
wf=H+'/was.json';was=json.load(open(wf)) if os.path.exists(wf) else {}
def w(f,o): open(f,'w').write(json.dumps(o,ensure_ascii=False,indent=1)+'\n')
cls=lambda n:'Super Hard' if n%15==0 else 'Hard' if n%5==0 else 'Normal'
for n in map(int,[x for x in A if x!='--repo']):
    lf=f'{R}/levels/L{n:04d}.json';rows=N[str(n)]
    if os.path.exists(lf):
        L=json.load(open(lf));c=L['checks'] or {}
        was.setdefault(str(n),dict(picture=L['picture'],cls=L['cls'],recipe=L['recipe'],intro=L.get('intro'),slot=L['cls'] if L['cls']!='Normal' else 'breather' if L.get('breather') else 'after-hard' if cls(n-1)!='Normal' else 'regular',
            N=L['N'],colours=L['colours'],P=L['P'],columns=L['columns'],linked=L['linked'],hidden=L['hidden'],cells=L.get('cells'),share=L['random']['share'],bridge=L.get('bridge'),bridgeSide=L.get('bridgeSide'),channelKind=c.get('channelKind'),
            greedyLoses=not L['strategies'].get('most-now|left') and not L['strategies'].get('most-now|right')));os.remove(lf)
    i=was[str(n)]['picture'];f=f'{R}/pictures/{i}.json';p=json.load(open(f));v=Counter(''.join(rows));[v.pop(k,0) for k in '.#b'];m=by[i]
    if p['rows']==rows: continue
    if p.get('redrawn')!='2026-12-23': p['version']+=1
    p.update(rows=rows,w=len(rows[0]),h=len(rows),redrawn='2026-12-23',N=sum(v.values()),colours=len(v),volumes=dict(v));m.update({k:p[k] for k in('version','w','h','N','colours','redrawn')})
    p.pop('usedBy',None);m.pop('usedBy',None);w(f,p);os.path.exists(f'{R}/bank/{i}.json') and w(f'{R}/bank/{i}.json',dict(picture=i,candidates=[],rejected=[]));print(n,i,'v',p['version'],p['N'],p['colours'])
w(R+'/pictures/manifest.json',M);w(wf,was)
