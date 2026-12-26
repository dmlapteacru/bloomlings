from summer_kit import *
PAL=dict(Y='#FFDC6B')
def draw():
    g=A(41,41,'S')
    g.fill(g.rect(0,14,41,15),'N')
    cloud(g,17,1,13,6);wave(g,30,23,7,'S');wave(g,18,26,6,'S')
    # the sail
    for m,c in ((g.poly([(35,2),(35,13),(28.5,13)]),'W'),(g.poly([(37,4),(42.5,13),(37,13)]),'R'),(g.poly([(27,14.5),(44,14.5),(41,18.5),(30,18.5)]),'O')): line(g,m);g.fill(m,c)
    # foam, sand
    s={(x,y) for x in range(41) for y in range(41) if y>=29+1.4*math.sin(x/4.2)};g.fill({(x,y-1) for x,y in s}|{(x,y-2) for x,y in s},'W');g.fill(s,'Y')
    # the palm's leaves at the corner
    leaf(g,(-2,3),(5,5),(6,15),2.4,.6,'G','D');leaf(g,(-2,1),(7,-1),(15,5),2.6,.6,'G','D')
    # the umbrella, leaning
    beam(g,(14,18),(12,42),1,'O')
    panels(g,dome(13.5,19.5,13,11.5,6,1.6,5),'RWRWR')
    # the deck chair
    for a,b in (((27.5,31),(22.5,42)),((35,31),(31,42))): beam(g,a,b,1,'O')
    f=g.poly([(25,25),(35,25),(38.5,38),(28.5,38)]);line(g,f);stripes(g,f,'RWRWR',2,25-25/3.7,1/3.7)
    for a,b in (((24.5,24.5),(29.5,43)),((35.5,24.5),(40.5,43))): beam(g,a,b,1,'O')
    # the flower
    leaf(g,(4,36),(1,30),(-3,31),2.2,.6,'G','D');leaf(g,(8,37),(13,32),(18,37),2.4,.6,'G','D')
    pic(g,1,31,F11,dict(C='R',M='Y'))
    return g
