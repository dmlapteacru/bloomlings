import sys; sys.path.insert(0,'/home/user/bloomlings/content/rounds/redraw-2026-12-21')
from clean import *; import collections
from scenes import make,fold
from draw import cube
def shrink(rows,pal,W,H,lam=10):
    """The scene drawn on fewer cells: every new cell takes the colour that covers most of it, rare and contrasting colours (outlines, eyes, highlights) weighing more; then cleaned."""
    h,w=len(rows),len(rows[0]);K=12;cnt=collections.Counter(''.join(rows));N=w*h
    wt={c:min(1.9,max(.9,(N/len(cnt)/v)**.28)) for c,v in cnt.items()}
    A=np.array([[ord(c) for c in r] for r in rows]);out=[]
    xs=[np.clip(((np.arange(K)+.5)/K+i)*w/W,0,w-1e-6) for i in range(W)];ys=[np.clip(((np.arange(K)+.5)/K+j)*h/H,0,h-1e-6) for j in range(H)]
    g=np.minimum(np.arange(K),np.arange(K)[::-1])+2.;ww=np.outer(g,g).ravel()
    for j in range(H):
        r=''
        for i in range(W):
            q=A[ys[j].astype(int)][:,xs[i].astype(int)].ravel();s={}
            for c in np.unique(q): s[c]=ww[q==c].sum()*wt[chr(c)]
            r+=chr(max(s,key=s.get))
        out.append(r)
    return fold(clean(out,pal,lam),pal)
if __name__=='__main__':
    SC=make();ks=['easter-3','easter-11','easter-16','easter-22','valentine-8','valentine-24','summer-fest-22','summer-fest-48']
    im=[]
    for k in ks:
        o,p,a,c=SC[k];im.append([(a,p)]+[(shrink(o['rows'],p,round(o['w']*f),round(o['h']*f)),p) for f in(.86,.76,.68)])
    px=6;B=60*px+10;s=Image.new('RGB',(4*B*2,4*(B+16)),'white');d=ImageDraw.Draw(s)
    for n,row in enumerate(im):
        for m,(r,p) in enumerate(row):
            q=max(2,(60*px)//max(len(r),len(r[0])));X=((n%2)*4+m)*B;Y=(n//2)*(B+16);s.paste(cube(r,p,q),(X,Y));d.text((X,Y+B-6),f"{ks[n]} {len(r[0])}x{len(r)} = {len(''.join(r))}",fill='black')
    s.save('shrink.png')
