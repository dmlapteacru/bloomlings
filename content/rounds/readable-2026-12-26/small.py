"""The small event pictures (under 1340 cells): at most nine shades, any two at least 26 apart, stray cells of the folded shades tidied.
python3 small.py [event ...] writes small-<event>.json and work/small-<event>-<n>.png (now | new)."""
import sys
from lib import *
# where the rule takes the wrong shade away (a violet egg into a grey wheel): the shades to fold by hand
MERGE=dict(P9111='JE',P9010='AE',P9102='ZY JE BS',P9310='VE RP',P9318='XN RO',P9014='JE',P9019='LG AO WC',P9305='LG SB YO',P9315='FP EJ',P9328='MG')
def fold(R,pal,K,by=''):
    """the shade whose cells cost least to repaint goes into its nearest one, until K are left (white and the darkest stay)"""
    cnt=collections.Counter(c for r in R for c in r if c.isupper());L={c:lab(pal[c]) for c in cnt};m={}
    dark=min(cnt,key=lambda c:L[c][0]);light=max(cnt,key=lambda c:L[c][0]-math.hypot(*L[c][1:])/3)
    for a,b in by.split():
        m[a]=b;cnt[b]+=cnt.pop(a)
    while len(cnt)>K:
        a,b=min(((a,b) for a in cnt for b in cnt if a!=b and a not in (dark,light)),key=lambda q:cnt[q[0]]**.5*de(L[q[0]],L[q[1]])**2.6)
        m[a]=b;cnt[b]+=cnt.pop(a)
        for k in m:
            if m[k]==a: m[k]=b
    return [''.join(m.get(c,c) for c in r) for r in R],m
def main(evs):
    for ev in evs:
        out={}
        v=[x for x in sets() if x[0]==ev and metrics(x[4])['N']<1340];ch=[]
        for s,n,c,t,R,pal in v:
            k=len({x for r in R for x in r if x.isupper()});Q,m=fold(R,pal,9,MERGE.get(c,'')) if k>9 else (R,{});cols=sorted({x for r in Q for x in r if x.isupper()});P,D=tune(pal,cols,goal=27,maxmove=14,turn=9)
            if D[0][0]<26: P,D=tune(pal,cols,goal=28,maxmove=19,it=8000,seed=7,turn=12)
            if D[0][0]<24.5: P,D=tune(pal,cols,goal=29,maxmove=26,it=9000,seed=5,turn=26)
            out[c]=dict(event=ev,level=n,title=t,rows=Q,pal=P,changed=Q!=R);ch.append((c,t,k,R,pal,Q,P,D[0]))
        print(ev,len(v),'folded',sum(x[2]>9 for x in ch),'closest now',min(x[7][0] for x in ch),'under 26:',[(x[0],x[7]) for x in ch if x[7][0]<26])
        for p in range(0,len(ch),20):
            o=Image.new('RGB',(5*400,4*225),'white');d=ImageDraw.Draw(o)
            for i,x in enumerate(ch[p:p+20]):
                a,b=draw(x[3],x[4],8),draw(x[5],x[6],8)
                for j,im in enumerate((a,b)): im.thumbnail((190,195),Image.LANCZOS);o.paste(im,(i%5*400+j*195,i//5*225+16))
                d.text((i%5*400,i//5*225+2),f'{x[0]} L{0} {x[2]}->{len(x[6])} {x[7][0]}',fill='black')
            o.save(os.path.dirname(os.path.abspath(__file__))+f'/work/small-{ev}-{p//20}.png')
        json.dump(out,open(os.path.dirname(os.path.abspath(__file__))+f'/small-{ev}.json','w'),ensure_ascii=False)
if __name__=='__main__': main(sys.argv[1:] or ('valentine','easter','summer-fest'))
