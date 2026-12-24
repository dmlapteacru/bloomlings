#!/usr/bin/env python3
"""draw.py <set-n.svg>… [--sheet out.png]: SVG drafts in cell units → checked cell pictures (out/<set-n>.json) and a before | after sheet."""
from clean import *
import subprocess,tempfile,itertools,collections,re
def cube(rows,pal,px):
    """As the game shows it: soft cubes, a darker front edge under each, thin seams."""
    h,w=len(rows),len(rows[0]);im=Image.new('RGB',(w*px,h*px),(221,212,196));d=ImageDraw.Draw(im)
    for y,r in enumerate(rows):
        for x,c in enumerate(r):
            if c=='.': continue
            q=SP.get(c) or hx(pal[c]);dk=tuple(int(v*.72) for v in q);sm=tuple(int(v*.86) for v in q)
            d.rectangle((x*px,y*px,x*px+px-1,y*px+px-1),fill=dk);d.rectangle((x*px,y*px,x*px+px-1,y*px+px-1-max(1,px//6)),fill=sm)
            d.rectangle((x*px,y*px,x*px+px-2,y*px+px-1-max(1,px//6)),fill=q)
    return im
def item(key):
    s,n=key.split('_')[0].rsplit('-',1); return next(o for o in ALL if o['set']==s and o['n']==int(n))
def assign(fills,main):
    codes=list(PAL)
    if main: return {f:next(c for c in codes if PAL[c].upper()==f) for f in fills}
    from scipy.optimize import linear_sum_assignment as L
    m=np.array([[de00(f,PAL[c]) for c in codes] for f in fills]);a,b=L(m);return {fills[i]:codes[j] for i,j in zip(a,b)}
def build(files):
    t=tempfile.mktemp('.json');subprocess.run(['node',S+'/raster.mjs',t,*files],check=True);R=json.load(open(t));res=[]
    for k,r in R.items():
        o=item(k);e=[]
        if 'error' in r: print(k,'ERROR',r['error']);continue
        used=sorted({v for q in r['rows'] for v in q if v>=0});f=[r['fills'][i] for i in used];main=o['set']=='main'
        if main and any(x not in [v.upper() for v in PAL.values()] for x in f): print(k,'ERROR fills outside the round palette',[x for x in f if x not in [v.upper() for v in PAL.values()]]);continue
        a=assign(f,main);rows=[''.join('.' if v<0 else a[r['fills'][v]] for v in q) for q in r['rows']];pal={a[x]:x for x in f}
        cnt=collections.Counter(''.join(rows));N=sum(v for c,v in cnt.items() if c!='.');N0=len(''.join(o['rows']).replace('.',''))
        if len(f)>12: e.append(f'{len(f)} colours > 12')
        if not main:
            for p,q in itertools.combinations(f,2):
                if de00(p,q)<15.5: e.append(f'{p}~{q} dE {de00(p,q):.0f} < 16')
        small=[pal[c]+f'={v}' for c,v in cnt.items() if c!='.' and v<4]
        if small: e.append('colour under 4 cells '+','.join(small))
        if not .8<=N/N0<=1.25: e.append(f'cells {N} vs {N0} before (keep within 80-125 %)')
        edge=collections.Counter(rows[0]+rows[-1]+''.join(q[0]+q[-1] for q in rows)).most_common(1)[0][0]
        st=stats(rows);json.dump(dict(rows=rows,pal=pal),open(f'{S}/out/{k}.json','w'))
        print(k,o['title'],f"{r['W']}x{r['H']} (was {o['w']}x{o['h']}) cells {N} (was {N0}) colours {len(f)} background {cnt[edge]/len(''.join(rows))*100:.0f}% specks {st[1]*100:.1f}%",'| '+'; '.join(e) if e else 'OK');res.append((k,o,rows,pal))
    return res
def bsheet(res,out,box=300,cols=3):
    n=len(res);rn=-(-n//cols);im=Image.new('RGB',(cols*(2*box+30),rn*(box+26)),'white');d=ImageDraw.Draw(im)
    for i,(k,o,rows,pal) in enumerate(res):
        X=(i%cols)*(2*box+30);Y=(i//cols)*(box+26)
        for j,(r,p) in enumerate(((o['rows'],palof(o)),(rows,pal))):
            px=max(2,box//max(len(r),len(r[0])));im.paste(cube(r,p,px),(X+j*(box+6),Y))
        d.text((X+2,Y+box+4),f"{k} {o['title']}",fill='black',font=F)
    im.save(out)
if __name__=='__main__':
    a=sys.argv[1:];out=None
    if '--sheet' in a: i=a.index('--sheet');out=a[i+1];del a[i:i+2]
    r=build(a)
    if out and r: bsheet(r,out)
