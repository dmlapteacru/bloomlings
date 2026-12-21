from clean import *
import collections
BOX={'valentine':{3:(18,13,35,35),6:(12,23,36,36),8:(5,0,40,42),11:(5,22,38,32),13:(14,15,42,42),16:(9,1,38,38),19:(10,10,40,42),22:(4,6,44,44),24:(2,8,40,40),27:(12,20,42,36),29:(8,10,40,38),32:(6,10,40,38),34:(8,20,42,36),36:(8,12,42,40),38:(12,10,38,36),41:(8,12,42,42),43:(12,12,34,40),46:(10,12,42,43),48:(2,0,40,40),49:(6,18,42,40),51:(8,0,38,40)},
'easter':{3:(14,8,40,42),8:(20,10,39,42),11:(0,20,42,37),13:(10,10,34,34),16:(4,6,38,44),17:(8,4,44,32),19:(14,14,38,38),22:(16,12,36,42),24:(10,0,34,32),27:(8,10,46,49),28:(5,18,46,36),31:(20,14,38,36),33:(0,14,42,44),36:(8,16,44,40),38:(8,8,46,44),41:(0,18,42,36),42:(2,10,46,43),44:(14,12,41,40),47:(14,4,36,46),49:(14,14,39,39),51:(2,0,42,44),52:(2,12,48,38)},
'summer-fest':{4:(4,24,46,33),9:(2,12,46,42),12:(10,2,45,42),14:(2,12,46,38),17:(6,0,42,46),19:(10,18,46,38),22:(8,26,48,32),24:(2,28,52,29),27:(12,0,38,36),29:(14,22,38,32),32:(20,6,39,46),35:(10,14,40,42),36:(8,20,44,32),38:(8,16,40,38),41:(2,14,46,44),43:(4,10,48,40),46:(4,0,48,52),48:(4,0,45,46),51:(4,14,48,39),53:(10,0,40,46),58:(0,18,42,38),61:(4,12,48,42),63:(8,8,42,42),64:(4,24,52,34)}}
def fold(rows,pal):
    """No colour under 6 cells: it folds into its nearest."""
    while 1:
        c=collections.Counter(''.join(rows));s=[k for k,v in c.items() if v<6]
        if not s or len(c)<3: return rows
        t=min((k for k in c if k!=s[0]),key=lambda k:de00(pal[s[0]],pal[k]));rows=[r.replace(s[0],t) for r in rows]
def make():
    R={}
    for s,b in BOX.items():
        for n,(x,y,w,h) in b.items():
            o=next(o for o in ALL if o['set']==s and o['n']==n);p=palof(o);w=min(w,o['w']-x);h=min(h,o['h']-y)
            a=fold(clean(o['rows'],p,13),p);c=fold(clean([r[x:x+w] for r in o['rows'][y:y+h]],p,12),p)
            R[f'{s}-{n}']=(o,p,a,c)
    return R
if __name__=='__main__':
    R=make()
    for s in BOX:
        L=[v for k,v in R.items() if k.startswith(s+'-')]
        for part in range(2):
            it=[]
            for o,p,a,c in L[part*12:(part+1)*12]:
                for t,r in(('было',o['rows']),('чистка',a),('крупно',c)): it.append((r,p,f"{o['n']} {t} {stats(r)[0]}"))
            if it: sheet(it,9,270,f'sc-{s}-{part}.png')
    b=[stats(o['rows']) for o,p,a,c in R.values()];a_=[stats(a) for o,p,a,c in R.values()]
    print('patches',np.median([x[0] for x in b]),'->',np.median([x[0] for x in a_]),'specks',np.median([x[1] for x in b]),'->',np.median([x[1] for x in a_]))
