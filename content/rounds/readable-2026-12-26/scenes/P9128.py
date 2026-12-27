from summer_kit import *
PAL=dict(B='#B5652B')
def draw():
    g=A(44,44,'S')
    for a in ((-8,20,30,22),(20,16,34,24)): body(g,E(*a),'D')
    # the bunting
    bunting(g,(1,9,17,25,33,41),0,'RYPRYP',7,7,3)
    # the table and its boards
    m=E(-6,31,56,26,2.6);line(g,m);g.fill(m,'B');g.fill(g.rect(0,40,44,1),'K')
    # the sunflowers
    leaf(g,(6,31),(1,26),(-3,30),2.2,.6,'G')
    pic(g,14,12,SUN_S,dict(C='Y',M='B',E='Y'));pic(g,0,9,SUN,dict(C='Y',M='B',E='Y'))
    # the jug
    h=E(36,19,8,11,2.2)-E(38,21,4,7,2.2);line(g,h);g.fill(h,'S')
    m=g.rect(28,14,11,8)|E(26,18,14,18,2.4);line(g,m);g.fill(m,'S');g.fill({p for p in E(27,19,12,16,2.4) if p[1]>20},'P');g.fill(g.rect(28,14,11,2),'W');g.fill(g.rect(30,17,2,3),'W')
    for x,y in ((28,23),(33,27)): g.fill(E(x,y,5,5),'Y')
    # the melon
    melon(g,16,24,11.5,0,((10,26),(15,26),(20,26),(12,29),(18,29)))
    melon(g,26,33,6.5,0,((24,35),(27,35)))
    m=E(35,36,8,6)|g.rect(34,38,1,2);line(g,m);g.fill(m,'Y');g.fill(g.rect(37,37,2,1)|g.rect(37,38,1,1),'W')
    return g
