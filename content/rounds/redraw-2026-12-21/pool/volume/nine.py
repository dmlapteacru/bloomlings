"""nine.py: brings a picture to nine colours: the colour whose loss costs least goes into its nearest tone in the picture (ΔE2000 x cells), as often as needed.
python3 nine.py try <sheet.png> codes… shows before | after; python3 nine.py write codes… writes nine.json, the moves, applied by final()."""
import sys,json,os,collections
from sheet import *
from clean import de00
M=S+'/nine.json'
HAND={k:[tuple(m) for m in v.split()] for k,v in {
 'P0208':'JE','P0351':'WS','P0836':'LG','P0840':'ZC','P0847':'OY','P0960':'ZY','P0967':'CY','P1095':'OA','P0842':'OY','P0856':'JN','P0872':'JE OA','P0874':'YR','P0875':'ZW','P0877':'ZC',
 'P0889':'LG','P0934':'SW MD','P1099':'ZC','P1107':'LG','P1123':'XD','P1145':'SB JE'}.items()}
def moves(rows,n=9,fixed=()):
    c=collections.Counter(''.join(rows));c.pop('.',None);out=[]
    for a,b in fixed: c[b]+=c.pop(a,0);out.append([a,b])
    while len(c)>n:
        k,a,b=min((c[a]**.8*min((de00(PAL[a],PAL[b]),b) for b in c if b!=a)[0],a,min((de00(PAL[a],PAL[b]),b) for b in c if b!=a)[1]) for a in c);out.append([a,b]);c[b]+=c.pop(a)
    return out
def apply(rows,mv):
    for a,b in mv: rows=[r.replace(a,b) for r in rows]
    return rows
def final(code):
    r=json.load(open(f'{S}/pics/{code}.json'))['rows'];mv=json.load(open(M)).get(code) if os.path.exists(M) else None;return apply(r,mv or [])
if __name__=='__main__':
    m=sys.argv[1];codes=sys.argv[3:] if m=='try' else sys.argv[2:]
    if m=='try':
        b=250;cols=4;im=Image.new('RGB',(cols*(2*b+20),-(-len(codes)//cols)*(b+26)),'white');d=ImageDraw.Draw(im)
        for i,c in enumerate(codes):
            r=json.load(open(f'{S}/pics/{c}.json'))['rows'];mv=moves(r,fixed=HAND.get(c,()));X=i%cols*(2*b+20);Y=i//cols*(b+26)
            for j,q in enumerate((r,apply(r,mv))): d.rectangle((X+j*(b+4),Y,X+j*(b+4)+b,Y+b),fill=(221,212,196));one(im,q,X+j*(b+4),Y,b)
            cn=collections.Counter(''.join(r));d.text((X+4,Y+b+3),c+' '+' '.join(f'{a}{cn[a]}>{z}' for a,z in mv),fill='black',font=F)
        im.save(sys.argv[2])
    else:
        o=json.load(open(M)) if os.path.exists(M) else {}
        for c in codes: o[c]=moves(json.load(open(f'{S}/pics/{c}.json'))['rows'],fixed=HAND.get(c,()))
        json.dump(o,open(M,'w'))
