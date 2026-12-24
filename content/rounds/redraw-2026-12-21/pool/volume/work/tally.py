import json,collections,re
P='/tmp/claude-0/s/053257380659/scratchpad/mem/pool/'
d=json.load(open('/tmp/claude-0/-home-user-bloomlings/59f43c58-ab71-559d-ac45-4ce0b9ef7799/tasks/wmuxbau57.output'))
d=d.get('result',d) if isinstance(d,dict) else d
key=json.load(open(P+'key.json'));T={t['code']:t for t in json.load(open(P+'titles.json'))}
R=collections.defaultdict(list)
for x in d:
    for i in x['items']:
        k=key[f"{x['r']}:{i['n']}"];R[(k['g'],k['code'])].append({**i,'r':x['r'],'title':k['title']})
print(len(R),collections.Counter(len(v) for v in R.values()))
def cl(v):
    a=sorted(x['verdict'] for x in v); s=sum(x['score'] for x in v)/len(v)
    return a,s
for g in('before','after','kept','free'):
    it=[v for (q,c),v in R.items() if q==g]
    print(g,len(it),'score',round(sum(x['score'] for v in it for x in v)/sum(map(len,it)),2),'sure',round(sum(x['sure'] for v in it for x in v)/sum(map(len,it)),2),collections.Counter('/'.join(cl(v)[0]) for v in it))
src=collections.defaultdict(list)
for (g,c),v in R.items():
    if g=='free': src[T[c]['source']].append(v)
for s,it in src.items(): print(s,len(it),'score',round(sum(x['score'] for v in it for x in v)/sum(map(len,it)),2),collections.Counter('/'.join(cl(v)[0]) for v in it))
json.dump({f'{g}|{c}':v for (g,c),v in R.items()},open(P+'reads.json','w'),ensure_ascii=False)
