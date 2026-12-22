#!/usr/bin/env python3
"""The colour an accent of an event level is shown in (2026-12-22): the builder may recolour 2–4 cubes to a material the picture has not (17 §6);
the event shows it in the round palette's colour, which may lie too near one of the picture's own. Every such material of a picture's banked
candidates gets the nearest colour to the round palette's that is GOAL from each of the picture's own, added to palette-clean.json."""
import json,os,sys
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H);R=os.path.abspath(H+'/../../..')
import numpy as np
from tune import de,rgb2lab
from soft import lab2rgb
P=json.load(open(H+'/pal4.json'));P={k:v if isinstance(v,str) else v['color'] for k,v in P.items()};GOAL=20.4
L=lambda hx:rgb2lab(np.array([[int(h[i:i+2],16) for i in(1,3,5)] for h in hx])/255.)
g=np.random.default_rng(1);N=0
for ev in ('valentine','easter','summer-fest'):
    f=f'{R}/content/events/{ev}/palette-clean.json';pal=json.load(open(f))
    for i,p in pal.items():
        rows=json.load(open(f'{R}/content/events/{ev}/rounds/pictures/{i}.json'))['rows'];own=set(''.join(rows))-set('.#~');b=json.load(open(f'{R}/content/events/{ev}/rounds/bank/{i}.json'))
        used=set().union(*[set(''.join(c['level']['rowsBottomFirst'])) for c in b['candidates']] or [set()])&set(P);X=[p[c] for c in sorted(own)]
        for k in list(p):
            if k not in own: del p[k]
        for a in sorted(used-own):
            A=L(X);o=L([P[a]])[0];T=[o]+[o+g.normal(0,s,3) for s in np.repeat(np.linspace(2,45,60),120)]
            T=np.array(T);r=lab2rgb(T);ok=(r.min(1)>=-1e-6)&(r.max(1)<=1+1e-6);ok[0]=True;T=T[ok];d=de(T[:,None],A[None]).min(1);T=T[d>=GOAL]
            if not len(T): print(ev,i,a,'none');continue
            t=T[np.argmin(de(T,o[None]))];h=P[a] if np.allclose(t,o) else '#%02X%02X%02X'%tuple(int(round(v*255)) for v in np.clip(lab2rgb(t),0,1))
            if h!=P[a]: N+=1
            p[a]=h;X.append(h)
    open(f,'w').write(json.dumps(pal,ensure_ascii=False,indent=1)+'\n')
print('moved',N)
