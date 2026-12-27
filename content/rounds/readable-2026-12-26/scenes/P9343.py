from easter_kit import *
PAL=dict(S='#8FE3FF',G='#5CC43A',D='#0B5C4A',O='#F58A1F',Y='#FFD31A',P='#FF9CC8',V='#8A4FE0')
BF=['.KKKKKK......','KVVVVVVKK....','KVVVVVVVVK...','KVVYYYVVVVK..','KVYYYYYVVVVK.','KVYYYYYYVVVVK','KVVYYYYYYVVVK','.KVVYYYYYYVVK','.KVVVYYYYYVVK','..KVVVYYYYVVK','...KKVVVVVVVK','....KKKKVVVVK','...KVVVVVVVVK','..KVVVPPPVVVK','..KVVPPPPPVVK','..KVVPPPPVVVK','..KKVVPPVVVK.','...KKVVVVVK..','.....KKKKK...']
BS=['.KKKK...','KPPPPKK.','KPYYPPPK','KPYYYPPK','.KPYYPPK','..KPPPPK','.KPPPPPK','.KPYYPPK','.KPYPPK.','..KPPK..','...KK...']
def fly(g,x,y,rows,f=None,body=3):
    """a butterfly from its left half: the mirror and room for a body between"""
    w=len(rows[0])
    for j,r in enumerate(rows):
        for i,q in enumerate(r):
            if q=='.': continue
            q=(f or {}).get(q,q);g.fill({(x+i,y+j)},q);g.fill({(x+2*w+body-1-i,y+j)},q)
def draw():
    g=A(40,41,'S')
    g.fill(cloud(g,28,1,13,6),'W')
    h=E(-16,16,34,30,2.2)|E(20,13,40,34,2.2);line(g,h);g.fill(h,'D')
    m=E(-14,23,70,40,2.3);line(g,m);g.fill(m,'G')
    # the big butterfly
    fly(g,0,3,BF)
    b=E(12,8,5,14,2.6);line(g,b);g.fill(b,'O');g.fill(g.rect(12,11,5,2)|g.rect(12,15,5,2)|g.rect(12,19,5,2)&b,'Y');g.fill({(12,2),(11,1),(10,0),(9,0),(16,2),(17,1),(18,0),(19,0)},'K');h=E(11,3,7,6,2.4);line(g,h);g.fill(h,'O')
    g.fill({(13,1),(12,0),(16,1),(17,0),(13,2),(16,2)} if 0 else set(),'K')
    g.fill({(12,5),(12,6),(16,5),(16,6),(13,7),(14,7),(15,7)},'K')
    # the small one
    fly(g,22,19,BS,body=2);b=g.rect(30,20,2,10);line(g,b);g.fill(b,'O')
    # flowers
    for x,y in ((1,25),(10,28)):
        q=g.rect(x+3,y+8,1,14);line(g,q);g.fill(q,'D');q=leaf(g,x+3.4,y+16,x-.8,y+9,3.4)|leaf(g,x+3.6,y+16,x+7.8,y+9,3.4)|g.rect(x+3,y+8,1,9);g.fill(q,'D')
        tulip(g,x,y,'V','V')
    daisy(g,20,31,True);daisy(g,32,33)
    return g
