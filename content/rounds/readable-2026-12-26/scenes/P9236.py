from motifs import *
from lib import *
PAL=dict(O='#F0A04B',B='#A35A24',Y='#FFD24D',N='#2B3FA8')
def draw():
    g=A(40,40,'N')
    # curtains and the window's cross
    g.fill(g.rect(26,9,14,2)|g.rect(32,0,2,26),'W');g.fill(g.rect(28,3,2,2)|g.rect(36,14,2,2)|g.rect(36,4,2,2),'Y')
    c=g.poly([(0,0),(12,0),(9,14),(5,26),(0,30)]);line(g,c);g.fill(c,'P');g.fill(g.poly([(4,0),(7,0),(5,14),(2,26),(1,26)]),'R')
    # ears, head
    for x in (6,23): body(g,E(x,3,8,8),'O');g.fill(E(x+2,5,4,4),'Y')
    h=body(g,E(7,5,23,19,2.5),'O','B',k=2)
    m=E(13,14,11,8);g.fill(m,'Y')
    g.fill(g.rect(16,14,5,2)|g.rect(17,16,3,1)|g.rect(18,17,1,2)|g.rect(16,19,5,1),'K');eyes(g,12,22,10,3,4)
    g.fill(g.rect(9,15,3,2)|g.rect(25,15,3,2),'P')
    # body, feet
    b=body(g,E(6,23,25,20,2.6),'O','B',k=2)
    for x in (5,24): body(g,E(x,33,9,9),'O');g.fill(E(x+2,35,5,5),'Y')
    # the heart box he holds
    heart(g,10,22,18,16,'R',None,'W')
    g.fill(g.rect(18,24,2,13),'W');g.fill(g.rect(10,27,18,2)&heart_mask(10,22,18,16),'W')
    for x in (7,25): body(g,E(x,26,6,6),'O')
    # a present beside him
    body(g,g.rect(33,26,8,14),'P');g.fill(g.rect(36,26,2,14)|g.rect(33,31,8,2),'W')
    return g
