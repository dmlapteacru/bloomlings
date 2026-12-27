"""Things of the Valentine scenes, on lib.A (see motifs.py): crisp hearts, roses, gifts, cups, curtains, lanterns. Outline K, light W."""
from lib import E,line
from motifs import body,ball,heart_mask,cloud,egg,flower,star,bunting,tree,eyes,fence
import math
HM={3:['#.#','###','.#.'],4:['####','####','.##.'],5:['##.##','#####','.###.','..#..'],6:['##..##','######','.####.','..##..'],7:['.##.##.','#######','#######','.#####.','..###..','...#...'],
8:['.##..##.','########','########','.######.','..####..','...##...'],9:['.###.###.','#########','#########','#########','.#######.','..#####..','...###...','....#....'],
10:['.###..###.','##########','##########','##########','.########.','..######..','...####...','....##....'],11:['..##...##..','.####.####.','###########','###########','###########','.#########.','..#######..','...#####...','....###....','.....#.....'],
12:['..###..###..','.##########.','############','############','############','.##########.','..########..','...######...','....####....','.....##.....'],
13:['..###...###..','.#####.#####.','#############','#############','#############','#############','.###########.','..#########..','...#######...','....#####....','.....###.....','......#......'],
14:['..####..####..','.############.','##############','##############','##############','##############','.############.','..##########..','...########...','....######....','.....####.....','......##......']}
def hm(x,y,w,h=None):
    """a crisp heart w cells wide (h: its height, only for the wide ones)"""
    if w in HM: return {(x+i,y+j) for j,r in enumerate(HM[w]) for i,c in enumerate(r) if c=='#'}
    return heart_mask(x,y,w,h or round(w*.92))
def pix(g,x,y,rows,out=None,fl=False):
    """pixel rows ("." empty) with an outline of the colour out round them; fl mirrors them"""
    if fl: rows=[r[::-1] for r in rows]
    m={(x+i,y+j) for j,r in enumerate(rows) for i,c in enumerate(r) if c!='.'}
    if out: line(g,m,out)
    g.map(x,y,rows);return m
def dots(g,cells,c):
    """small cells kept by the tidying"""
    g.fill(cells,c);g.keep|=set(cells)
def hrt(g,x,y,w,c,shade=None,glint='W',out=True,k=2,h=None):
    m=body(g,hm(x,y,w,h),c,shade,out=out,k=k)
    if glint:
        s={(x+2,y+2),(x+3,y+2),(x+2,y+3)} if w>=11 else {(x+1,y+1),(x+2,y+1),(x+1,y+2)}
        g.fill(s,glint);g.keep|=s
    return m
def blossom(g,x,y,c,mid,out=None,big=False):
    """a five-petal blossom 7 cells wide (big: 9), upper left corner at x, y"""
    R=['..###..','..###..','###@###','##@@@##','.##@##.','###.###','.##.##.'] if not big else ['...###...','..#####..','..#####..','###@@@###','###@@@###','####@####','.###.###.','.###.###.','..##.##..']
    m={(x+i,y+j) for j,r in enumerate(R) for i,ch in enumerate(r) if ch!='.'}
    if out: line(g,m,out)
    g.map(x,y,[r.replace('#',c).replace('@',mid) for r in R]);return m
CL={'L':['......####.....','....#######....','..###########..','.#############.','###############','###############','.#############.'],'M':['....###....','..#######..','.#########.','###########','.#########.'],'S':['...###...','.#######.','#########','.#######.']}
def cl(g,x,y,s='M',c='W',fl=False):
    """a cloud with round tops and a flat foot: L 15 by 7, M 11 by 5, S 9 by 4"""
    return pix(g,x,y,[r.replace('#',c) for r in CL[s]],None,fl)
BOWS={15:['.CCCC.....CCCC.','CCCCCCKKKCCCCCC','CCCCCKCCCKCCCCC','CCCCCKCCCKCCCCC','SSSSSSKKKSSSSSS','.SSSS.....SSSS.'],
13:['.CCC.....CCC.','CCCCCKKKCCCCC','CCCCKCCCKCCCC','CCCCKCCCKCCCC','SSSSSKKKSSSSS','.SSS.....SSS.'],
11:['.CCC...CCC.','CCCCKKKCCCC','CCCKCCCKCCC','CCCKCCCKCCC','SSSSKKKSSSS','.SSS...SSS.']}
def bow(g,x,y,w,c,shade=None,out='K'):
    """a ribbon bow 15, 13 or 11 cells wide and 6 high, its knot in the middle"""
    return pix(g,x,y,[r.replace('C',c).replace('S',shade or c) for r in BOWS[w]],out)
def pickets(g,x,y,n,h,back,c='W',w=3,gap=2,rails=(3,)):
    """a white fence without outlines: pointed boards, the gaps in the colour behind"""
    W=n*(w+gap)-gap;g.fill(g.rect(x-gap,y+2,W+2*gap,h-2),back)
    for k in range(n):
        a=x+k*(w+gap);g.fill(g.rect(a,y+1,w,h-1)|g.rect(a+1,y,w-2,1),c)
    for r in rails: g.fill(g.rect(x-gap,y+r,W+2*gap,2),c)
def curtain(g,side,top,waist,foot,yw,h,c,fold,tie):
    """a curtain gathered at the row yw: its widths at the top, the waist and the foot"""
    F=lambda m:{(g.w-1-x,y) for x,y in m} if side else m
    a=F(g.poly([(-1,-1),(top,-1),(top-1.5,yw*.4),(waist,yw),(-1,yw)])|g.poly([(-1,yw),(waist,yw),(foot,h),(foot,h+1),(-1,h+1)]));line(g,a);g.fill(a,c)
    g.fill(F(g.poly([(top*.35,-1),(top*.65,-1),(top*.5,yw*.45),(waist*.35,yw),(waist*.1,yw),(top*.25,yw*.45)])|g.poly([(waist*.35,yw),(waist*.65,yw),(foot*.7,h+1),(foot*.35,h+1)])),fold)
    t=F(g.rect(-1,yw-1,waist+2,3));line(g,t);g.fill(t,tie);return a

def leaf2(g,x,y,c,fl=False,dn=False,out='K'):
    """a leaf 7 by 4 pointing to the upper right (fl left, dn down)"""
    R=['...CCCC','.CCCCCC','CCCCCC.','CCCC...'];R=R[::-1] if dn else R
    return pix(g,x,y,[r.replace('C',c) for r in R],out,fl)
def rose(g,x,y,c,shade,s=9,out='K'):
    """a round rose seen from above: petals about a curl; s 9 or 7"""
    R={9:['..CCCCC..','.CCCSSSC.','CCCSCCCSC','CCSCCSCSC','CCSCSSCSC','CCSCCCCSC','CCCSSSSCC','.CCCCCCC.','..CCCCC..'],
       10:['..CCCCCC..','.CCSSSSCC.','CCSSCCSSCC','CSSCCCCSCC','CSSCSSCSCC','CSSCSSSSCC','CCSSCCCCSC','CCCSSSSSCC','.CCCCCCCC.','..CCCCCC..'],
       7:['..CCC..','.CSSSC.','CSCCCSC','CSCSSSC','CSSCCCC','.CCSSC.','..CCC..']}[s]
    return pix(g,x,y,[r.replace('C',c).replace('S',shade) for r in R],out)
def rosy(g,x,y,c,shade,s=10,out='K'):
    """a rose from the side: the curl on top, the outer petals' edges below; 10 by 9 or 8 by 7"""
    R={10:['..SSSSSS..','.SSCCCCSS.','CCSSCCSSCC','CCCSSSSCCC','CCCCSSCCCC','SCCCCCCCCS','SSCCCCCCSS','.SSCCCCSS.','..CCCCCC..'],
       8:['..SSSS..','.SSCCSS.','CCSSSSCC','CCCSSCCC','SSCCCCSS','.SSCCSS.','..CCCC..']}[s]
    return pix(g,x,y,[r.replace('C',c).replace('S',shade) for r in R],out)

FLAME=['...Y...','...YY..','..YYY..','..YYYY.','.YYYYY.','.YYWWY.','.YYWWY.','..YYY..']
def candle(g,x,y,h,dish=True,shade='P',gold='Y'):
    """a candle 5 cells wide with its flame (7 by 8, the upper left corner x, y), h the wax, on a golden dish"""
    c=g.rect(x+1,y+9,5,h);line(g,c);g.fill(c,'W');g.fill(g.rect(x+4,y+11,2,h-2),shade)
    pix(g,x,y,[r.replace('Y',gold) for r in FLAME],'K')
    if dish: d=g.rect(x,y+9+h,7,2)|g.rect(x+1,y+11+h,5,1);line(g,d);g.fill(d,gold)

SWAN=['.......WWWWWW.....','.....WWWWWWWWWW...','....WWWWWWWWWWWW..','....WWWWWWWWKKWR..','....WWWWW..WKKWRR.','....WWWW...WWWWRRR','....WWWWW...WWWRR.','.....WWWWW........','......WWWWW.......','.......WWWWW......','W......WWWWWW.....','WW....WWWWWWWW....','WWWWWWWWWWWWWWW...','WWWWWWWWWWWWWWWW..','.WWSSSSSSWWWWWWW..','.WWWSSSSSSWWWWWW..','..WWWSSSSSWWWWWW..','..WWWWWWWWWWWWW...','...WWWWWWWWWWW....','.....WWWWWWW......']
def lily(g,x,y,c='P',mid='W',pad='G',w=13):
    """a water lily 9 wide on its pad w wide"""
    p=E(x,y+4,w,5,2.6);line(g,p);g.fill(p,pad);k=(w-9)//2
    return pix(g,x+k,y,[r.replace('C',c).replace('M',mid) for r in ['....C....','C..CCC..C','CCCCMCCCC','CCCMMMCCC','.CCCCCCC.','..CCCCC..']],'K')
def pennants(g,xs,y,cols,w=7):
    """pointed flags on a cord"""
    a=min(xs);b=max(xs)+w;g.fill(g.rect(a-1,y,b-a+2,1),'K')
    for i,x in enumerate(xs):
        m=set()
        for j in range((w+1)//2): m|=g.rect(x+j,y+1+j,w-2*j,1)
        if w>5: m={(px,py+1) for px,py in m}|g.rect(x,y+1,w,1)
        line(g,m);g.fill(m,cols[i%len(cols)])
def cupcake(g,x,y,f,sh,c,d,top='R'):
    """a cupcake 9 wide and 10 high: berry, frosting f with its shade sh, a paper cup of c and d"""
    return pix(g,x,y,[r.replace('t',top).replace('f',f).replace('s',sh).replace('c',c).replace('d',d) for r in ['...ttt...','...ttt...','..fffff..','.fffffff.','fffffffff','fffffssss','.ccdddcc.','.ccdddcc.','.ccdddcc.','..cdddc..']],'K')

def star7(g,x,y,c,out='K'):
    """a star 7 by 6 with thick arms"""
    return pix(g,x,y,[r.replace('C',c) for r in ['...C...','..CCC..','CCCCCCC','.CCCCC.','.CCCCC.','.CC.CC.']],out)
