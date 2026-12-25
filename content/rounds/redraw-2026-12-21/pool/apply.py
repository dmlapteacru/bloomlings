#!/usr/bin/env python3
"""python3 apply.py: puts the pictures the owner accepted on the sheets 1-6 («Принимаю», 2026-12-25) into content/rounds/pictures: the same codes and titles,
version + 1, the old rows kept in the history, approved. The rows are volume/pics/<code>.json brought to nine colours by volume/nine.json, without empty rows and
columns round them. A bank of levels built on the old rows is emptied. heroes.json: the new characters, which take the next free numbers in its order, once.
Then: node tools/rounds/pictures.mjs publish."""
import json,os
from collections import Counter
H=os.path.dirname(os.path.abspath(__file__));V=H+'/volume';R=os.path.abspath(H+'/../..');DAY='2026-12-25'
rd=lambda f:json.load(open(f));NINE=rd(V+'/nine.json');M=rd(R+'/pictures/manifest.json');by={p['id']:p for p in M['pictures']}
def w(f,o): open(f,'w').write(json.dumps(o,ensure_ascii=False,indent=1)+'\n')
def rows(code):
    r=rd(f'{V}/pics/{code}.json')['rows']
    for a,b in NINE.get(code) or []: r=[q.replace(a,b) for q in r]
    while not r[0].strip('.'): r=r[1:]
    while not r[-1].strip('.'): r=r[:-1]
    n=max(map(len,r));r=[q.ljust(n,'.') for q in r];a=min(len(q)-len(q.lstrip('.')) for q in r);b=max(len(q.rstrip('.')) for q in r);return [q[a:b] for q in r]
def size(r): v=Counter(''.join(r));v.pop('.',None);assert len(v)<=9 and max(len(r),len(r[0]))<=44,(len(v),len(r),len(r[0]));return dict(rows=r,w=len(r[0]),h=len(r),N=sum(v.values()),colours=len(v),volumes=dict(v))
def stage(level,n): return level if level>50 or n<=(600 if level<=9 else 1000 if level<=24 else 1200) and n>=500 else 61 if n>1200 else 25 if n>1000 else 10
KEYS=('id','seq','version','title','theme','family','direction','forLevel','w','h','N','colours','status','batch','note','usedBy','rights','rightsNote','rightsAt','redrawn')
emptied=done=0
for code in sorted(f[:-5] for f in os.listdir(V+'/pics') if f[0]=='P' and f.endswith('.json')):
    f=f'{R}/pictures/{code}.json';p=rd(f);s=size(rows(code))
    if p['rows']==s['rows']: continue
    assert not p.get('usedBy') and p['status']=='approved',code
    if p.get('redrawn')!=DAY:
        p['history']=(p.get('history') or [])+[dict(version=p['version'],title=p['title'],status=p['status'],note=p.get('note'),rows=p['rows'])];p['version']+=1
    p.update(s,forLevel=stage(p['forLevel'],s['N']),redrawn=DAY,decidedAt=DAY);w(f,p);m=by[code];m.update({k:p[k] for k in KEYS if k in p and (k in m or k=='redrawn')});done+=1
    b=f'{R}/bank/{code}.json'
    if os.path.exists(b) and (rd(b).get('candidates') or rd(b).get('rejected')): w(b,dict(picture=code,candidates=[],rejected=[]));emptied+=1
hf=H+'/heroes.json';heroes=rd(hf) if os.path.exists(hf) else [];new=0
for h in heroes:
    s=size(rows(h['draft']))
    if 'code' not in h:
        seq=max(p['seq'] for p in M['pictures'])+1;h['code']=f'P{seq:04d}';new+=1
        p=dict(id=h['code'],seq=seq,version=1,title=h['title'],theme='heroes-2026-12-25',family=h['family'],direction=h['direction'],subject=h['subject'],source='оригинальный',forLevel=61,**s,status='approved',batch='heroes-2026-12-25',createdAt=DAY,history=[],note=None,decidedAt=DAY)
        w(f"{R}/pictures/{h['code']}.json",p);M['pictures'].append({**{k:p[k] for k in KEYS if k in p},'usedBy':None})
    else: assert rd(f"{R}/pictures/{h['code']}.json")['rows']==s['rows'],h
if heroes: w(hf,heroes)
w(R+'/pictures/manifest.json',M);print('redrawn',done,'banks emptied',emptied,'new heroes',new)
