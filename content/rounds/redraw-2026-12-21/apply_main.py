#!/usr/bin/env python3
"""Puts the final main pictures (main_rows.json, written by main_final.py) into content/rounds/pictures (the same codes, version + 1) and remembers
what their levels were (was.json), so each is built again at its place: the same class, recipe and slot. The old candidates leave the banks."""
import json,os
H=os.path.dirname(os.path.abspath(__file__));R=os.path.abspath(H+'/../../..')+'/content/rounds'
N=json.load(open(H+'/main_rows.json'));M=json.load(open(R+'/pictures/manifest.json'));by={p['id']:p for p in M['pictures']};was={}
def w(f,o): open(f,'w').write(json.dumps(o,ensure_ascii=False,indent=1)+'\n')
def cls(n): return 'Super Hard' if n%15==0 else 'Hard' if n%5==0 else 'Normal'
for n,rows in N.items():
    n=int(n);lf=f'{R}/levels/L{n:04d}.json';L=json.load(open(lf));i=L['picture'];c=L['checks'] or {}
    plan=None
    for d in sorted(os.listdir(R+'/runs')):
        f=f'{R}/runs/{d}/mechanics.json'
        if os.path.exists(f): plan=next((x for x in json.load(open(f))['levels'] if x['level']==n),plan)
    was[n]=dict(picture=i,cls=L['cls'],recipe=L['recipe'],intro=L.get('intro'),breather=bool(L.get('breather')),slot='intro' if L.get('intro') else L['cls'] if L['cls']!='Normal' else 'breather' if L.get('breather') else 'after-hard' if cls(n-1)!='Normal' else 'regular',
        N=L['N'],colours=L['colours'],P=L['P'],linked=L['linked'],hidden=L['hidden'],cells=L.get('cells'),latches=L.get('latches'),share=L['random']['share'],candidate=L.get('candidate'),hand=bool(L.get('hand')),channelKind=c.get('channelKind') or (plan or {}).get('channelKind'),
        greedyLoses=not L['strategies'].get('most-now|left') and not L['strategies'].get('most-now|right'),forced=c.get('forced'),stuck=(c.get('pressure') or {}).get('stuck'))
    f=f'{R}/pictures/{i}.json';p=json.load(open(f));p.update(rows=rows,w=len(rows[0]),h=len(rows),version=p.get('version',1)+1,redrawn='2026-12-22');m=by[i]
    m.update(version=p['version'],w=p['w'],h=p['h'],N=len(''.join(rows).replace('.','')),colours=len(set(''.join(rows))-{'.'}),redrawn='2026-12-22')
    for k in('N','colours'):
        if k in p: p[k]=m[k]
    p.pop('usedBy',None);m.pop('usedBy',None);w(f,p);os.remove(lf);w(f'{R}/bank/{i}.json',dict(picture=i,candidates=[],rejected=[]))
w(R+'/pictures/manifest.json',M);w(H+'/was.json',was);print(len(was))
