#!/usr/bin/env python3
"""Puts the final event pictures (events.json, written by events_final.py) into content/events/<event>/rounds/pictures (the same codes, version + 1),
their own colours into content/events/<event>/palette-clean.json, and empties the banks of the pictures that changed: their levels are built again."""
import json,os,sys
H=os.path.dirname(os.path.abspath(__file__));R=os.path.abspath(H+'/../../..')
E=json.load(open(sys.argv[1] if len(sys.argv)>1 else H+'/events.json'));A={f"{o['set']}-{o['n']}":o for o in json.load(open(H+'/all.json'))}
def w(f,o): open(f,'w').write(json.dumps(o,ensure_ascii=False,indent=1)+'\n')
for ev in ('valentine','easter','summer-fest'):
    D=f'{R}/content/events/{ev}';pal={};M=json.load(open(f'{D}/rounds/pictures/manifest.json'));by={p['id']:p for p in M['pictures']};n=0
    for k,v in E.items():
        if not k.startswith(ev+'-'): continue
        i=A[k]['id'];f=f'{D}/rounds/pictures/{i}.json';p=json.load(open(f));rows=v['rows'];pal[i]={c:v['pal'][c] for c in sorted(set(''.join(rows))-set('.#~'))}
        if p['rows']!=rows: p['version']=p.get('version',1)+1
        p.update(rows=rows,w=len(rows[0]),h=len(rows));m=by[i]
        for q in (p,m): q['redrawn']='2026-12-22'
        m.update(version=p['version'],w=p['w'],h=p['h'],N=len(''.join(rows).replace('.','')),colours=len(pal[i]));
        if 'N' in p: p['N']=m['N']
        if 'colours' in p: p['colours']=m['colours']
        m.pop('usedBy',None);p.pop('usedBy',None);w(f,p);n+=1
        w(f'{D}/rounds/bank/{i}.json',dict(picture=i,candidates=[],rejected=[]))
    w(f'{D}/rounds/pictures/manifest.json',M);w(f'{D}/palette-clean.json',pal)
    c=json.load(open(f'{D}/event.json'));q=f'content/events/{ev}/palette-clean.json'
    if q not in c['palettes']: c['palettes'].append(q)
    w(f'{D}/event.json',c);print(ev,n)
