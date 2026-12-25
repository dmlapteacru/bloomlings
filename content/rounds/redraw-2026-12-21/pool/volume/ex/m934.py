"""P0934: an excavator whose body is a plump strawberry."""
import sys;sys.path.insert(0,__import__('os').path.dirname(__import__('os').path.dirname(__import__('os').path.abspath(__file__))))
from vox import *
HI='hi' in sys.argv
red=Mat('ERP',share=(.16,.70,.14),line='E');leaf=Mat('MG',share=(.38,.62),line='M');stem=Mat('MG',share=(.5,.5),line='M')
yel=Mat('OY',share=(.42,.58),line='E');arm=Mat('OY',share=(.36,.64),line='E');track=Mat('D',line='D');glass=Mat('S',line='D');grey=Mat('DX',share=(.30,.70),line='D');hub=Mat('X',line='D',small=True);frame=Mat('D',line='D')
s=Scene(yaw=-26,pitch=15)
B=(-.42,1.95,0);PROF=[(.35,-1.48),(.95,-1.02),(1.42,-.15),(1.55,.55),(1.36,1.12),(.8,1.42),(.1,1.46)]
s.add(at(turned(PROF,.18),*B),red)
for a in range(0,360,60): s.add(at(at(ell(.34,.12,.66),0,0,.62,rx=20),B[0],B[1]+1.46,B[2],ry=a+14),leaf)
s.add(cap((B[0],B[1]+1.4,0),(B[0]+.14,B[1]+1.98,0),.19,.16),stem)
s.add(at(box(.52,.50,.3,.16),.28,1.72,1.18,ry=16),frame);s.add(at(box(.36,.34,.3,.10),.31,1.72,1.30,ry=16),glass)
s.add(at(box(1.45,.22,1.05,.12),-.2,.42,0),yel)
for z in(-.75,.75):
    s.add(at(box(1.72,.48,.38,.44),-.2,-.22,z),track)
    for x in(-1.35,-.58,.18,.95): s.add(at(cyl(.25,.05,.03,axis='z'),x,-.22,z+.40),hub)
s.add(cap((1.42,.80,.5),(2.12,3.0,.5),.31,.28),arm);s.add(cap((2.12,3.0,.5),(2.84,1.5,.5),.28,.23),arm)
s.add(at(plate([(-.55,.45),(.40,.50),(.68,.10),(.62,-.40),(.30,-.62),(-.62,-.62),(-.70,-.2)],.55,.12),2.70,.68,.5),grey)
# The hand: the model's cells (run with `raw` to see them) drawn over row by row; a token is a letter and its columns.
ART="""
M16-17
M15 G16-17 M18
M15 G16 M17-18
M11-13 G14-16 M17-21
M8-10 G11-17 M18-19 G20-21 M22-23
M7 G8-10 M11 G12-16 M17-18 G19-21 M22-25
M6 G7-10 M11 G12-16 M17-18 G19-20 M21-25 E26
E5 M6 G7-8 M9-11 G12-15 M16-18 G19 M20-22 R23-25 E26
E4 R5 M6-8 R9-11 M12 G13-15 M16 E17 M18-21 E22 R23-25 E26-27
E4 R5-8 P9-11 E12 M13 G14 M15 E16-17 E18 M19-20 R21-25 E26-27
E3 R4 P5 W6-7 P8-11 R12 E13 M14 E15 R16-18 E19-20 E31-32 R20-25 E26-27 E31-32
E3 R4 P5 W6 P7-11 R12-13 E14 R15-19 E30 Y31-32 E33 R20-25 E26-27 E30
E3 R4 P5-10 R11-19 Y30-33 E34 R20-24 E25-29
E3 R4 P5-10 R11-19 Y30 D31-32 Y33-34 E35 R20-24 E25-29
E3 R4 P5-9 R10-19 Y29-30 D31-32 Y33-34 E35 R20-23 E24-28
E3 R4-5 P6-8 R9-19 Y29-35 E36 R20-23 E24-28
E3 R4-19 Y28-30 O31 Y32-35 E36 R20-22 E23-27
E4 R5-19 Y28-29 O30-31 E32 Y33-36 E37 R20-22 E23-27
E4 R5-13 D14-19 Y27-29 O30-31 E32 Y33-35 O36 E37 R20-22 E23-26
E5 R6-12 D13 W14-15 S16-18 D19-20 Y27-28 O29-30 E31 E33 Y34-35 O36 E37 R21 E22-26
E5 R6-12 D13 W14 S15-17 X18 D19-20 Y26-28 O29-30 E31 E33 Y34-36 O37 E38 R21 E22-25
E6 R7-12 D13 S14-17 X18 D19-20 Y26-27 O28-29 E30 E34 Y35-36 O37 E38 E21-25
E6 R7-12 D13 S14-17 X18 D19-20 Y26-27 O28-29 E30 E34 Y35-36 O37 E38 E21-25
E7 R8-12 D13 S14-15 X16-18 D19-20 E21-24 Y25-27 O28-29 E30 E35 Y36 O37 E38
E7 R8-12 D13-20 E21-24 Y25-26 O27-28 E29 D34 X35-37 D38
E7 Y8 R9-11 E12-13 D14-20 E21-24 Y25-26 O27-28 E29 D32-39
E5-6 Y7-9 R10-11 E12-20 O21-23 Y24-26 O27-28 E29 D31 W32-37 X38 D39-40
E4 Y5-11 E12-18 O19-23 Y24 D25-26 O27-28 E29 D31 W32 X33-37 W38 D39-41
E3 Y4-22 O23-24 D25-26 O27 E28 D30 W31 X32-37 W38 D39-42
E3 O4-8 Y9-23 O24-27 E28 D30 X31-37 W38 D39-42
E3 O4-14 Y15-22 O23-27 E28 D30 X31-37 W38 D39-42
D2-8 O9-19 Y20-21 O22-26 E27 D30 X31-37 W38 D39-41
D1-15 O16-25 D26-27 D30-41
D1-27 D30 W31-32 D33 W34-35 D36 W37-38 D39-40
D1-27 D30 W31-32 D33 W34-35 D36 W37-38 D39
D1-27 D30-31 W32 D33-34 W35 D36-37 W38 D39
D2-27 D31-32 D34-35 D37-38
D3-27
D6-26
D13-24
""".strip().split(chr(10))
def draw():
    g=[['.']*44 for _ in range(43)]
    def put(y,x,c): g[y][x]=c
    for y,l in enumerate(ART,1):
        for t in l.split():
            a,_,b=t[1:].partition('-')
            for x in range(int(a),int(b or a)+1): put(y,x,t[0])
    for x,y in SEEDS:                                                    # seeds in the shade are orange
        for q in(y,y+1): put(q,x,'O' if g[q][x]=='E' else 'Y')
    for x,y in WHEELS:
        for j,r in enumerate(('.XXX.','XWXXX','XXDXX','XXXXX','.XXX.')):
            for i,c in enumerate(r):
                if c!='.': put(y+j,x+i,c)
    for y in(35,37,39): put(y,23,'X');put(y,24,'X');put(y-1,25,'X');put(y-1,26,'X')               # the track's front end: its tread turning down
    for x,y in((16,22),(15,23)): put(y,x,'W')
    return [''.join(r) for r in g]
SEEDS=[(11,12),(18,12),(24,11),(8,15),(15,15),(21,15),(25,14),(6,18),(11,19),(23,18),(17,17),(9,22),(23,21),(6,21),(11,24)]
WHEELS=[(2,33),(9,34),(16,35)]
if __name__=='__main__':
    if HI: s.hi('vol/m934-hi.png')
    save('main-934',s.cells(39,40,inner=False) if 'raw' in sys.argv else draw())
