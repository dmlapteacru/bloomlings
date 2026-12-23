"""Sprig's Garden's gems, the blocks of its shapes (the owner's word of 2026-12-23: "improve the texture of these cubes a little, so
they look more elegant, like crystals; now they look smeared"; then, of four cuts shown beside the old block, "we add the 3rd"):
the clear crystal, the rounded block cut from coloured crystal glass. A crisp edge of its own deep tone, a bevel of eight faces
lit from the upper left, a table of four clean planes with a slanting ridge, a window of light at the upper left, and the light
that went through it gathered in the far corner. Every tone is on one ladder in OKLCH, its shades turned toward a deeper
neighbour hue and its lights toward a brighter one, so no colour turns grey; the colours are the kit's own tokens
(minigame.garden.gem.*, read from DesignTokens.cs).

Writes client/Assets/Bloomlings/Art/Decor/Resources/Decor/garden-gems.png, the seven gems in a row, and their cells to the kit's
SprigGardenGemSheet.cs. A cell is 176 px, twice a bed's gem on a 1080 px phone.

Usage: python3 -I tools/sprig-garden/gem_sheet.py
"""
import hashlib, os, re
import numpy as np
from PIL import Image, ImageDraw

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.normpath(os.path.join(HERE, '..', '..'))
DECOR = os.path.join(REPO, 'client', 'Assets', 'Bloomlings', 'Art', 'Decor', 'Resources', 'Decor')
DESIGN = os.path.join(REPO, 'client', 'Assets', 'Bloomlings', 'UI', 'Design')
KINDS, CELL, MARGIN = 'IOTLJSZ', 176, 4

# ---- the crystal: laid out in 256 units, drawn at S times the size and box-reduced ----
S=4;N=256*S
Y,X=(np.mgrid[0:N,0:N].astype(np.float32)+.5)/S
# ---- colour: a tone ladder in OKLCH, the shade turned toward a deeper, more saturated neighbour hue ----
M1=np.array([[.4122214708,.5363325363,.0514459929],[.2119034982,.6806995451,.1073969566],[.0883024619,.2817188376,.6299787005]])
M2=np.array([[.2104542553,.7936177850,-.0040720468],[1.9779984951,-2.4285922050,.4505937099],[.0259040371,.7827717662,-.8086757660]])
def lch(rgb):
    c=np.array(rgb)/255.;c=np.where(c<=.04045,c/12.92,((c+.055)/1.055)**2.4);l,a,b=M2@np.cbrt(M1@c);return l,float(np.hypot(a,b)),float(np.degrees(np.arctan2(b,a))%360)
def srgb(l,c,h):
    for k in range(60):
        cc=c*(1-k/60);a,b=cc*np.cos(np.radians(h)),cc*np.sin(np.radians(h));v=np.linalg.inv(M1)@((np.linalg.inv(M2)@np.array([l,a,b]))**3)
        if v.min()>-1e-3 and v.max()<1.001: break
    v=np.clip(v,0,1);return np.where(v<=.0031308,v*12.92,1.055*v**(1/2.4)-.055)*255
# degrees the hue turns at the deepest step, at the lightest and in the light gathered inside
TURN={'I':(24,-8,-16),'O':(-30,12,18),'T':(9,-20,-30),'L':(-10,6,4),'J':(-19,16,32),'S':(-10,8,12),'Z':(8,-12,-13)}
def ladder(rgb,kind):
    l,c,h=lch(rgb);dn,up,lit=TURN[kind]
    def tone(t,vivid=0.):
        """t from -1 (the edge) over 0 (the block's own colour) to 1 (the palest light); vivid keeps the light's colour full."""
        if t<=0: return srgb(l-(.25+.08*(l-.6))*-t,c*(1+.12*-t),h+dn*-t)
        return srgb(l+(.985-l)*t,c*(1-t**1.6*.8*(1-vivid)),h+(up*(1-vivid)+lit*vivid)*min(1,t*1.6))
    return tone
# ---- drawing ----
def box(x0,y0,x1,y1,r):
    """Signed distance to a rounded box, negative inside."""
    qx=np.abs(X-(x0+x1)/2)-(x1-x0)/2+r;qy=np.abs(Y-(y0+y1)/2)-(y1-y0)/2+r
    return np.hypot(np.maximum(qx,0),np.maximum(qy,0))+np.minimum(np.maximum(qx,qy),0)-r
def fill(d): return np.clip(.5-d*S,0,1)
def poly(pts):
    m=Image.new('L',(N*2,N*2));ImageDraw.Draw(m).polygon([(x*S*2,y*S*2) for x,y in pts],fill=255);return np.asarray(m.resize((N,N),Image.BOX),np.float32)/255
def line(pts,w):
    m=Image.new('L',(N*2,N*2));ImageDraw.Draw(m).line([(x*S*2,y*S*2) for x,y in pts],fill=255,width=int(w*S*2),joint='curve');return np.asarray(m.resize((N,N),Image.BOX),np.float32)/255
def ramp(x0,y0,x1,y1):
    """0 at the first point, 1 at the second."""
    dx,dy=x1-x0,y1-y0;return np.clip(((X-x0)*dx+(Y-y0)*dy)/(dx*dx+dy*dy),0,1)
def glow(x,y,rx,ry,p=2.):
    d=np.clip(1-((X-x)/rx)**2-((Y-y)/ry)**2,0,1);return d**p
def mix(a,b,t): return np.asarray(a,np.float32)*(1-t[...,None])+np.asarray(b,np.float32)*t[...,None]
def smooth(t): return t*t*(3-2*t)
def gem(rgb,kind):
    T=ladder(rgb,kind);im=np.zeros((N,N,3),np.float32);white=np.array((255,253,246.))
    def put(col,m,a=1.):
        nonlocal im;m=(m*a)[...,None];im=im*(1-m)+np.asarray(col,np.float32)*m
    A0,A1,R,B=1,255,44,7                                # the body, its corners and the deep edge's width
    x0,x1,y0,y1,C=34,222,32,217,22                      # the table and its corners: the front face a little taller than the back one
    body=fill(box(A0,A0,A1,A1,R));put(T(-1),np.ones_like(X))
    # the bevel: four long faces and four corner ones, lit from the upper left; the far corner lets the gathered light out
    b0,b1=A0+B,A1-B;r=R-B;inner=fill(box(b0,b0,b1,b1,r))
    o=[(b0+r,b0),(b1-r,b0),(b1,b0+r),(b1,b1-r),(b1-r,b1),(b0+r,b1),(b0,b1-r),(b0,b0+r)]
    t=[(x0+C,y0),(x1-C,y0),(x1,y0+C),(x1,y1-C),(x1-C,y1),(x0+C,y1),(x0,y1-C),(x0,y0+C)]
    ext=lambda p,q,k:(q[0]+(p[0]-q[0])*k,q[1]+(p[1]-q[1])*k)
    #     outer tone, tone at the table, and the tone's lift along the face (from its first corner to its second)
    face=[(.68,.40,0),(.30,.06,0),(-.34,-.62,.26),(.12,.46,0),(-.62,-.40,-.24),(-.58,-.42,0),(-.02,-.22,.12),(.90,.64,0)]
    for i in range(8):
        a,b=o[i],o[(i+1)%8];c,d=t[(i+1)%8],t[i];m=poly([ext(a,d,2.2),ext(b,c,2.2),ext(b,c,-.45),ext(a,d,-.45)])*inner
        lo,hi,up=face[i];g=mix(T(lo),T(hi),ramp((a[0]+b[0])/2,(a[1]+b[1])/2,(c[0]+d[0])/2,(c[1]+d[1])/2))
        put(g,m)
        if up: k=smooth(ramp(*(a+b if up>0 else b+a)));put(T(max(lo,hi)+abs(up)),m*k,.8)
    # the table's planes: a lit one at the left, a deep one at the upper right with its far corner cut, and the one the light gathers in
    td=box(x0,y0,x1,y1,C);tm=fill(td)
    P,U=(124,y0),(76,y1);Q=(P[0]+(U[0]-P[0])*.57,y0+(y1-y0)*.57);V,W=(x1,96),(174,y0)
    def edge(p,q,w):
        """1 along the ridge p-q, falling off within w units on its right-hand side only (seen from p to q)."""
        dx,dy=q[0]-p[0],q[1]-p[1];d=((X-p[0])*dy-(Y-p[1])*dx)/np.hypot(dx,dy);return np.clip(1+d/w,0,1)**2*(d<0)
    left=poly([(x0,y0),P,U,(x0,y1)])*tm;up=poly([P,(x1,y0),V,Q])*tm;cut=poly([W,(x1,y0),V])*tm;low=poly([Q,V,(x1,y1),U])*tm
    put(mix(T(-.06),T(-.46),smooth(ramp(105,60,206,92))),up)
    put(mix(T(.10),T(-.24),ramp(218,36,192,82)),cut)
    put(mix(T(.36),T(.0),smooth(ramp(50,40,78,215))),left);put(T(.5),edge(P,U,20)*left,.45)
    put(mix(T(-.22),T(.16,1),smooth(ramp(98,128,172,192))),low)
    far=poly([(x1,126),(x1,y1),(124,y1)])*tm             # one more clean edge, no line: the far corner, full of light
    put(T(.20,1),glow(172,172,90,80,1.3)*low,.8);put(mix(T(.38,1),T(.60,1),smooth(ramp(172,170,214,208))),far)
    # ridges: a fine light line, bright where it faces the light
    tl=np.clip(1-(X+Y-90)/200,0,1);br=np.clip((X+Y-330)/90,0,1)
    put(T(.75),line([P,U],2.6)*tm,.85);put(T(.7),line([Q,V],2.6)*tm*(.45+.55*ramp(*Q,*V)),.8)
    for i in range(8): put(T(.7),line([o[i],t[i]],2.2)*inner,(.55,.35,.2,.4,.4,.2,.35,.55)[i])
    rim=np.clip(1.8-np.abs(td+1.2),0,1);put(T(.92),rim*(.22+.78*np.maximum(tl,br)))
    # the window's light, broken where it crosses the ridge
    put(mix(white,T(.88),smooth(ramp(58,52,80,104))),poly([(47,64),(64,47),(113,47),(103,88),(47,93)]),.97)
    put(white,poly([(127,51),(152,51),(143,85),(118,88)])*(1-smooth(ramp(121,68,152,76))),.55)
    al=np.clip(body*255,0,255);out=np.dstack([im,al]).reshape(256,S,256,S,4)
    al=out[...,3].mean((1,3));w=out[...,3:]+.01;rgbs=(out[...,:3]*w).mean((1,3))/w.mean((1,3))
    return Image.fromarray(np.clip(np.dstack([rgbs,al])+.5,0,255).astype(np.uint8),'RGBA')


# ---- the sheet ----
def tokens():
    """The gems' colours as the kit has them."""
    with open(os.path.join(DESIGN, 'DesignTokens.cs'), encoding='utf-8') as f:
        text = f.read()
    return {k: re.search(r'GardenGem%s = Rgba\.FromHex\("#([0-9A-F]{6})"\)' % k, text).group(1) for k in KINDS}


def small(im):
    """The gem at the cell's size (Lanczos on premultiplied colour)."""
    a = np.asarray(im, float)
    a[..., :3] *= a[..., 3:] / 255
    planes = [np.asarray(Image.fromarray(a[..., i].astype(np.float32)).resize((CELL, CELL), Image.LANCZOS), float) for i in range(4)]
    al = np.clip(planes[3], 0, 255)
    rgb = np.dstack(planes[:3]) * 255 / np.maximum(al, 1e-3)[..., None]
    return Image.fromarray(np.uint8(np.clip(np.dstack([np.where(al[..., None] > .5, rgb, 0), al]) + .5, 0, 255)), 'RGBA')


def main():
    colours = tokens()
    step = CELL + 2 * MARGIN
    sheet = Image.new('RGBA', (len(KINDS) * step, step))
    lines = ['// Written by tools/sprig-garden/gem_sheet.py from the cells of Decor/garden-gems.png; do not edit by hand.',
             'namespace Bloomlings.Client.UI.Design', '{',
             '    /// <summary>',
             "    /// Sprig's Garden's gems as pictures (<c>Decor/garden-gems.png</c>): each shape's cell in the sheet's own pixels, and the",
             '    /// token colour (<c>minigame.garden.gem.*</c>) it was cut in; run the script again after changing one.',
             '    /// </summary>',
             '    public static class SprigGardenGemSheet', '    {',
             '        public const int Width = %d, Height = %d;' % sheet.size, '']
    for i, k in enumerate(KINDS):
        rgb = tuple(int(colours[k][j:j + 2], 16) for j in (0, 2, 4))
        sheet.paste(small(gem(rgb, k)), (i * step + MARGIN, MARGIN))
        x = i * step + MARGIN
        lines.append('        public static readonly Box %s = new Box(%df, %df, %df, %df);' % (k, x, MARGIN, x + CELL, MARGIN + CELL))
    lines += ['', '        /// <summary>The colours the gems were cut in, in the cells\' order (I, O, T, L, J, S, Z).</summary>',
              '        public static readonly string[] Colours = { %s };' % ', '.join('"#%s"' % colours[k] for k in KINDS), '    }', '}', '']
    path = os.path.join(DECOR, 'garden-gems.png')
    sheet.save(path, optimize=True)
    with open(os.path.join(DESIGN, 'SprigGardenGemSheet.cs'), 'w', encoding='utf-8', newline='\n') as f:
        f.write('\n'.join(lines))
    print('garden-gems.png', sheet.width, 'x', sheet.height, os.path.getsize(path), 'bytes', hashlib.sha256(open(path, 'rb').read()).hexdigest())


if __name__ == '__main__':
    main()
