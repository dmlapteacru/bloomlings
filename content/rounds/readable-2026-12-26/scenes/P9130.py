from summer_kit import *
def draw():
    g=A(37,37,'S')
    cloud(g,2,1,13,6)
    h=E(19,4,30,20);line(g,h);g.fill(h,'G')
    g.fill(g.rect(0,11,37,14),'N');g.fill(g.rect(0,11,37,1),'K')
    g.fill(g.rect(17,11,20,2),'Y');g.fill(g.rect(17,13,20,1)|g.rect(16,11,1,2),'K')
    wave(g,3,14,9,'S');wave(g,14,16,9,'S')
    s={(x,y) for x in range(37) for y in range(37) if y>=22-x*.2+1.5*math.sin(x/3.6)};
    g.fill({(x,y-1-k) for x,y in s for k in range(3)},'W');g.fill(s,'Y')
    pic(g,1,21,SCALLOP,dict(C='P',D='R',E='R'))
    starfish(g,27.5,23.5,8.4,'O');eyes(g,24,29,21,2,3);smile(g,25,25,5);g.fill(g.rect(22,24,2,1)|g.rect(31,24,2,1),'P')
    pic(g,23,29,SNAIL,dict(C='W'))
    return g
