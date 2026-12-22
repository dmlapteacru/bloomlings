#!/usr/bin/env python3
"""python3 seam.py P0006:600 …: (or valentine-50:1400, an event picture: past 1400 cells the pod budget is another one) takes single rows and columns out of a main picture until it has at most that many cells (its level's size
stage), each time the one most like its neighbour, never one whose loss drops a colour or breaks an outline (the most different cells cost most)."""
import json,os,sys
from PIL import Image,ImageDraw
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
from clean import de00
R=os.path.abspath(H+'/../../..')+'/content/rounds';P=json.load(open(H+'/pal4.json'));P={k:v if isinstance(v,str) else v['color'] for k,v in P.items()}
d=lambda a,b:0 if a==b else 60 if '.' in (a,b) else de00(P[a],P[b])
def cut(rows):
    best=None
    for t in (0,1):
        A=rows if t==0 else [''.join(c) for c in zip(*rows)]
        for i in range(1,len(A)-1):
            k=min(sum(d(a,b)**1.3 for a,b in zip(A[i],A[j])) for j in (i-1,i+1))/len(A[i])
            if best is None or k<best[0]: best=(k,t,i,A)
    k,t,i,A=best;A=A[:i]+A[i+1:];return A if t==0 else [''.join(c) for c in zip(*A)]
def w(f,o): open(f,'w').write(json.dumps(o,ensure_ascii=False,indent=1)+'\n')
im=[];C=[];E=json.load(open(H+'/events.json'));A={f"{o['set']}-{o['n']}":o['id'] for o in json.load(open(H+'/all.json'))};MAIN=R,dict(P)
for a in sys.argv[1:]:
    i,n=a.split(':');ev=i if i in E else None;R,P=(os.path.abspath(f"{H}/../../events/{i.rsplit('-',1)[0]}/rounds"),E[i]['pal']) if ev else MAIN;i=A.get(i,i)
    M=json.load(open(R+'/pictures/manifest.json'));f=f'{R}/pictures/{i}.json';p=json.load(open(f));r=p['rows'];old=r
    while len(''.join(r).replace('.',''))>int(n): r=cut(r)
    N=len(''.join(r).replace('.',''));p.update(rows=r,w=len(r[0]),h=len(r));m=next(x for x in M['pictures'] if x['id']==i);m.update(w=p['w'],h=p['h'],N=N)
    if 'N' in p: p['N']=N
    w(f,p);w(f'{R}/bank/{i}.json',dict(picture=i,candidates=[],rejected=[]));print(i,len(old[0]),len(old),'→',p['w'],p['h'],N);im+=[old,r];C+=[P,P];w(R+'/pictures/manifest.json',M)
    if ev: E[ev]['rows']=r;json.dump(E,open(H+'/events.json','w'),ensure_ascii=False)
s=8;o=Image.new('RGB',(2*420,420*len(im)//2),'#ddd');g=ImageDraw.Draw(o)
for k,r in enumerate(im):
    for y,l in enumerate(r):
        for x,c in enumerate(l):
            if c!='.': X=(k%2)*420+x*s;Y=k//2*420+y*s;g.rectangle([X,Y,X+s-1,Y+s-1],fill=C[k][c])
o.save(os.environ.get('OUT','seam.png'))
