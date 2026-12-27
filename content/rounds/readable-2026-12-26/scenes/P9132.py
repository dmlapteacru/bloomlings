from summer_kit import *
FIRE=['.......R.......','......RR.......','......RRR......','.....RRRR...R..','..R..RRRRR..R..','..RR.RRRRRR.RR.','.RRRRRROORRRRR.','.RRRRROOORRRRR.','RRRRROOOOORRRRR','RRRROOOOOOORRRR','RRROOOOYOOOORRR','RRROOOYYYOOORRR','RRROOYYYYYOORRR','RRROOYYYYYOORRR','.RRROYYYYYORRR.','.RRROOYYYOORRR.','..RRROOYOORRR..']
def draw():
    g=A(39,39,'P')
    g.fill(E(20,1,13,13,2.1),'Y')
    # the mountains, the lake
    body(g,g.poly([(9,18),(19,8),(24,12),(29,8),(38,18),(38,20),(8,20)]),'V')
    g.fill(g.rect(0,16,39,12),'N');g.fill(g.rect(0,15,39,1),'K');g.fill(g.rect(26,17,8,2)|g.rect(28,20,5,1),'Y')
    # the shore
    m=E(-10,24,59,40);line(g,m);g.fill(m,'G')
    # the tree
    m=g.poly([(3,6),(8,6),(8,20),(10,29),(-1,29),(2,20)]);line(g,m);g.fill(m,'B')
    for a in ((-7,-5,18,13),(8,-6,13,11)): body(g,E(*a),'G')
    # a stump with a lantern, a log to sit on
    m=g.rect(-2,32,9,9);line(g,m);g.fill(m,'B');m=E(-3,29,11,5,2.2);line(g,m);g.fill(m,'O')
    m=g.rect(1,21,5,9);line(g,m);g.fill(m,'Y');g.fill(g.rect(1,21,5,2)|g.rect(1,28,5,2),'N')
    m=g.rect(34,27,7,7);line(g,m);g.fill(m,'B');m=E(31,27,6,7,2.2);line(g,m);g.fill(m,'O');g.fill(g.rect(33,29,2,3),'B')
    # the fire on its logs
    pic(g,12,15,FIRE)
    for a,b in (((13.5,36.5),(25.5,32.5)),((13.5,32.5),(25.5,36.5))):
        beam(g,a,b,1.6,'B')
        for e in (a,b): m=disc(int(e[0])+.5,int(e[1])+.5,1.6);g.fill(m,'O')
    return g
