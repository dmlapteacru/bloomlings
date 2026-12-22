import json,sys,os
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H+'/..')
from view import grid
P=json.load(open(H+'/../pal4.json'));R=H+'/../..';it=[]
for f in sys.argv[2:]:
    for k,r in json.load(open(H+'/'+f)).items():
        L=json.load(open(f'{R}/levels/L{int(k):04d}.json'));o=json.load(open(f"{R}/pictures/{L['picture']}.json"))['rows'];c=lambda q:[x.replace('#','.').replace('b','.') for x in q]
        t=''.join(c(r)).replace('.','');it+=[(c(o),P,f'L{k} now {len("".join(c(o)).replace(".",""))}'),(c(r),P,f'new {len(r[0])}x{len(r)} N {len(t)} col {len(set(t))} few {[(q,t.count(q)) for q in set(t) if t.count(q)<6]}')]
grid(it,6,330,sys.argv[1])
