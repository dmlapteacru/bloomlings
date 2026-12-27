"""python3 try.py P9231 [...] [--hard]: builds a level from work/<code>.json in a scratch copy of its event (never in the repository): the mechanics
in turn until one is accepted. "no" for all of them means the picture itself: too hard (one colour closes the rest in) or too easy (everything open)."""
import sys,os,subprocess,shutil
from check import *
T=os.environ.get('READABLE_TRIAL','/tmp/readable-trial')
def put(c):
    ev=EV[c[1:3]];d=f'{T}/{ev}'
    if not os.path.isdir(d): shutil.copytree(B+f'content/events/{ev}/rounds',d)
    n=json.load(open(f'{H}/work/{c}.json'));f=f'{d}/pictures/{c}.json';p=json.load(open(f));M=json.load(open(d+'/pictures/manifest.json'));w,h=len(n['rows'][0]),len(n['rows'])
    p['rows']=n['rows']
    for q in [p]+[m for m in M['pictures'] if m['id']==c]:
        q.update(w=w,h=h);q.pop('usedBy',None)
        if 'N' in q: q['N']=w*h
        if 'colours' in q: q['colours']=len(n['pal'])
    json.dump(p,open(f,'w'),ensure_ascii=False,indent=1);json.dump(M,open(d+'/pictures/manifest.json','w'),ensure_ascii=False,indent=1);json.dump(dict(picture=c,candidates=[],rejected=[]),open(f'{d}/bank/{c}.json','w'));return d
if __name__=='__main__':
    hard='--hard' in sys.argv
    for c in [a for a in sys.argv[1:] if a.startswith('P')]:
        d=put(c);out=[]
        for r in (('links','latch+links','links+hidden') if hard else ('hidden','cells','none','links','latch')):
            o=subprocess.run(['timeout','40','node',B+'tools/rounds/levels.mjs','build',c,'--classes','Hard' if hard else 'Normal','--recipes',r,'--candidates','8','--want','1','--minutes','0.5','--no-intro','--accents','off'],cwd=B,env={**os.environ,'ROUNDS_DIR':d},capture_output=True,text=True).stdout
            l=[x for x in o.split('\n') if 'принято' in x];ok=bool(l) and 'принято 0' not in l[0];out.append(f"{r}: {'yes' if ok else 'no'}"+('' if ok or not l else ' '+l[0][l[0].find('{'):][:150]))
            if ok: break
        print(c,'BUILDS' if ok else 'DOES NOT BUILD',' | '.join(out))
