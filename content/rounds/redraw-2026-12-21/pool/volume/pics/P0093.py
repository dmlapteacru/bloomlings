import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=18,pitch=10)
def outline(k):
    pts=[(-3.0,3.0),(-1.5,3.35),(0,3.0),(1.5,3.35),(3.0,3.0),(3.0,.6),(2.55,-1.2),(1.5,-2.5),(0,-3.5),(-1.5,-2.5),(-2.55,-1.2),(-3.0,.6)]
    return [(a*k,b*k) for a,b in pts]
def quad(P):
    r=np.full(len(P),-1);r[(P[:,0]<0)!=(P[:,1]>0.1)]=0
    return r
red=Mat('ERP',share=(.15,.65,.2),line='E',pattern=quad,subs=(Mat('NB',share=(.35,.65),line='E'),))
s.add(plate(outline(1.0),.55,.45),Mat('AOY',share=(.2,.3,.5),line='E'))
def bulge(f):
    return f
s.add(at(both(plate(outline(.77),.5,.35),at(ell(3.4,4.2,1.1),0,0,-.3)),0,.02,.4),red)
pet=Mat('ZC',share=(.3,.7),line='E')
for k in range(5):
    a=math.radians(k*72+90)
    s.add(at(ell(.7,.7,.3),.92*math.cos(a),.2+.92*math.sin(a),1.15),pet)
s.add(at(ball(.55),0,.2,1.35),Mat('OY',line='A'))
# --- the cells gone over by hand (painted with e1_p0093.py, then retouched) ---
ART="""
 1 ....EEEEEE..........EEEEEE....
 2 .EEECCCCCCEEE....EEEOOOOOOEEE.
 3 ECCCCYYYYYYCCEEEEOOOOOOOOOOOAE
 4 ECYYYYYYYYYYYYCOOOOOOOOOOOOOAE
 5 ECCCYEEEEEEEYYYOOOEEEEEEEOCCAE
 6 ECCAEPPPPPPPEEYOEEBBBNNNNECAAE
 7 ECYYEPRRRRRRRPEEBBBBBNNNNEOOAE
 8 ECYYEPPPRRRRRRRBBBBBBNNNNEOOAE
 9 ECYYEPPPRRRRRRRBBBBBBBNNNEOOAE
10 ECYYEPPPRRRRRRRBBBBBBBNNNEOOAE
11 ECYYEPPPRRRREEEEEEBBBNNNNEOOAE
12 ECYYEPPPRRRECCCCCCEBBNNNNEOOAE
13 ECYYEPPPRRECCCCCCCCEBNNNNEOOAE
14 ECYYEPPPEEECCCCCCCYEEENNNEOOAE
15 ECYYEPPECCCEYCCCCYECCCENNEOOAE
16 ECYYEPECCCCCEEEEEECCCCCENEOOAE
17 ECYYEPECCCCCEOYYOOECCCCENEOOAE
18 ECYYEPECCCCYEYCYOOEYCCCENEOAAE
19 .EYYYEEYCCYEEYYYOOEEYCYEEOOAE.
20 .ECYYEBEYYEEEEOOOEEEEYEREOOAE.
21 .ECYYEBBEEECCCEEEECCEERREOOAE.
22 .ECYYEBBECCCCCEECCCCCERREOAAE.
23 ..EYYEBBECCCCCEECCCCCEREOOAE..
24 ..ECYYENEYCCCYEREYCCCEREOOAE..
25 ..ECYYYENEYYYENRREYYEREOOAAE..
26 ...EYYYYENEEENNRRREEREOOAAE...
27 ....EYYYYENNNNNRRRRREOOAAE....
28 .....EYYYYENNNNRRRREOOAAE.....
29 ......EYYYYENNNRRREOOAAE......
30 .......EYYYYENNRREOOAAE.......
31 ........EYYYYENREOOAAE........
32 .........EYYYYEEOOAAE.........
33 ..........EYYYCCAAAE..........
34 ...........EEYCAAEE...........
35 .............EYAE.............
36 ..............EE..............
"""
run('P0093',s,30,35,art=ART)

# afterwards the lines between the petals were lightened from E to A in the json
