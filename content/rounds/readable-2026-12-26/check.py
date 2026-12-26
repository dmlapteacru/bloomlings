"""python3 check.py P9231 [P9236 ...] [--big]: draws the scenes of scenes/<code>.py, prints their numbers and what is still wrong, and writes
work/<code>.png: the owner's picture | the new one | both at phone size. Writes work/<code>.json when nothing is wrong."""
import sys,os,importlib.util
from lib import *
H=os.path.dirname(os.path.abspath(__file__));os.makedirs(H+'/work',exist_ok=True)
EV={'92':'valentine','93':'easter','91':'summer-fest','90':'summer-fest'}
def scene(c):
    s=importlib.util.spec_from_file_location(c,f'{H}/scenes/{c}.py');m=importlib.util.module_from_spec(s);s.loader.exec_module(m)
    g=m.draw();keep=set(getattr(m,'KEEP',()))|g.keep;R=tidy(g.rows(),keep);cols=sorted({x for r in R for x in r});base=dict(PAL);base.update(getattr(m,'PAL',{}));P,D=tune(base,cols);return R,P,D
def was(c):
    ev=EV[c[1:3]];s=json.load(open(H+'/was.json'))[c];return ev,s['title'],s['rows'],s['pal']
def faults(R,D,big=False):
    h=len(R);w=len(R[0]);N=w*h;cnt=collections.Counter(x for r in R for x in r);p,t=patches8(R);F=[]
    if len(cnt)>9: F.append(f'{len(cnt)} shades, at most 9 with the outline')
    if D[0][0]<27: F.append(f'shades {D[0][1]} only {D[0][0]} apart, at least 27')
    if p>(95 if big else 75): F.append(f'{p} patches, at most {95 if big else 75}')
    if t>8: F.append(f'{t} crumbs of 1-3 cells, at most 8')
    if cnt['K']>.25*N: F.append(f"outline {100*cnt['K']//N} % of the cells, at most 25")
    for c,n in cnt.items():
        if n<10: F.append(f'shade {c} on {n} cells only, at least 10')
    idx,C=comps(R);m=max(len(cs) for c,cs in C)
    if m>.2*N: F.append(f'one empty area of {100*m//N} % of the picture, at most 20')
    b=collections.Counter([R[0][x] for x in range(w)]+[R[h-1][x] for x in range(w)]+[R[y][0] for y in range(h)]+[R[y][w-1] for y in range(h)]);e=sum(b.values());o=[c for c,n in b.items() if n>=4]
    if len(o)<3: F.append(f'only {len(o)} colours reach the edge (4 cells each), at least 3: {dict(b)}')
    if b.most_common(1)[0][1]>.55*e: F.append(f'{b.most_common(1)[0][0]} takes {100*b.most_common(1)[0][1]//e} % of the edge, at most 55')
    return F,dict(cells=N,size=f'{w}x{h}',shades=len(cnt),patches=p,crumbs=t,outline=f"{100*cnt['K']//N}%",closest=D[0],share={c:n for c,n in cnt.most_common()})
if __name__=='__main__':
    for c in [a for a in sys.argv[1:] if a.startswith('P')]:
        R,P,D=scene(c);ev,t,R0,p0=was(c);big=len(R)*len(R[0])>=2000;F,I=faults(R,D,big);print(c,t,I);print('   ','OK' if not F else 'WRONG: '+'; '.join(F))
        a=draw(R0,p0,24).resize((760,760*len(R0)//len(R0[0])),Image.NEAREST);s=max(1,760//max(len(R),len(R[0])));b=draw(R,P,24);b=b.resize((760*b.width//max(b.size),760*b.height//max(b.size)),Image.NEAREST)
        o=Image.new('RGB',(1790,770),'white');o.paste(a,(0,0));o.paste(b,(770,0))
        for k,i in enumerate((a,b)): q=i.resize((i.width*240//760,i.height*240//760),Image.LANCZOS);o.paste(q,(1540,k*260))
        o.save(f'{H}/work/{c}.png');f=f'{H}/work/{c}.json'
        if not F: json.dump(dict(title=t,rows=R,pal=P),open(f,'w'),ensure_ascii=False)
        elif os.path.exists(f): os.remove(f)
