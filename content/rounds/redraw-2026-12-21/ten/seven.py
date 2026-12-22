import json,math,sys,os
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from art import *
def kite():            # L126: a patchwork kite with a tail of bows
    p=Pic(40,46);cx,t,m,b=20,1,17,36
    for (x0,y0,x1,y1) in ((20,36,23,39.4),(23,39.4,17,43),(17,43,21,46)): p.put(p.layer().line(x0,y0,x1,y1,1.4,'E'))
    for (x,y,c) in ((23.4,39.4,'R'),(16.4,43,'B')):
        l=p.layer().poly([(x,y),(x-5,y-2.8),(x-5,y+2.8)],c).poly([(x,y),(x+5,y-2.8),(x+5,y+2.8)],c).rect(x-1,y-1,x+1,y+1,'Y');p.put(l,'E')
    d=lambda x,y:abs(x-cx)/18+((m-y)/(m-t) if y<m else (y-m)/(b-m))
    q=lambda x,y:(0 if x<cx else 1)+(0 if y<m else 2)
    l=p.layer()
    for k,(c,e) in enumerate((('R','Y'),('O','C'),('B','C'),('G','Y'))):
        l.fill(lambda x,y,k=k:q(x,y)==k and d(x,y)<=1,c).fill(lambda x,y,k=k:q(x,y)==k and .74<d(x,y)<=1 and int(abs(x-cx))%4>1,e)
    l.fill(lambda x,y:(abs(x-cx)<=1 or abs(y-m)<=1) and d(x,y)<=1,'E')
    r=lambda x,y:abs(x-cx)+abs(y-m)
    l.fill(lambda x,y:r(x,y)<=11.6,'E').fill(lambda x,y:r(x,y)<=10.4,'V').fill(lambda x,y:r(x,y)<=10.4 and (abs(x-cx)>7 or abs(y-m)>7),'P')
    for a in range(8):
        w=-math.pi/2+a*math.pi/4;l.ell(cx+4*math.cos(w),m+4*math.sin(w),1.7,1.7,'C')
    l.ell(cx,m,3.4,3.4,'C')
    l.ell(cx,m,2.2,2.2,'Y');p.put(l,'E');return p.rows()
def duck():            # L139: a duck detective, one eye huge in the magnifier
    p=Pic(38,38)
    p.put(p.layer().ell(16,33,13.5,9,'A').rect(0,36,38,38,'A',on='A').shade('A','E',2,0),'E')                         # the coat
    l=p.layer().poly([(8,26),(24,26),(20,37),(12,37)],'Y').poly([(8,25),(15.5,33),(9,34)],'Z').poly([(24,25),(16.5,33),(23,34)],'Z');p.put(l,'E')
    l=p.layer().ell(16,17.5,11,10.5,'Y').shade('Y','O',1,1);p.put(l,'E')                                              # the head
    l=p.layer().ell(16,8,11.5,6.6,'A').rect(3,8,29,11.5,'A');[l.c.pop(k) for k in list(l.c) if k[1]>11]
    l.fill(lambda x,y:(int(x)//3+int(y)//3)%2==0,'Z',on='A').rect(3,10,29,12,'E',on='AZ').ell(16,1.9,2,1.6,'O');p.put(l,'E')   # the deerstalker
    p.put(p.layer().ell(4.6,15,2.6,4.6,'A').fill(lambda x,y:int(y)%4<2,'Z',on='A'),'E')
    p.put(p.layer().ell(10.5,17,2.9,3.3,'W').ell(11.2,17.4,1.5,1.9,'J').dots('W',(10,16)),'E')                         # the small eye
    p.put(p.layer().ell(15.5,23.2,6.4,2.9,'O').rect(9,23,22,24,'E',on='O'),'E')                                        # the bill
    p.put(p.layer().line(30.5,25,34.5,34,2.6,'N'),'E')                                                                 # the glass
    l=p.layer().ell(26,17,8.4,8.4,'N').ell(26,17,6.9,6.9,'S').ell(26,17,5.2,5.6,'W').ell(26.4,17.6,3.1,3.4,'N').ell(26.6,17.8,1.9,2.1,'J').dots('W',(24,15),(25,15),(24,16));p.put(l,'E')
    p.put(p.layer().ell(31.5,31,3.2,2.6,'Y'),'E');return p.rows()
def pinocchio():       # L154: Pinocchio's head, the nose grown long
    p=Pic(38,37)
    p.put(p.layer().ell(14.5,38,13,8.5,'R').rect(13,30,16,37,'Y',on='R'),'E')
    p.put(p.layer().poly([(14.5,32),(6.4,28.4),(6.4,35.6)],'B').poly([(14.5,32),(22.6,28.4),(22.6,35.6)],'B').rect(13,30.4,16,33.6,'Y'),'E')
    p.put(p.layer().ell(2.9,20.5,2.4,2.9,'Z').ell(3.1,20.5,1,1.4,'A'),'E')
    p.put(p.layer().ell(14.5,20,11.4,10.6,'Z').shade('Z','A',1,1),'E')
    p.put(p.layer().poly([(2,11),(4,6),(12,11.5),(9.6,14),(8,17),(4,17.6)],'E').poly([(11,9),(25,9),(25.6,16),(20,12.8)],'E'))
    p.put(p.layer().poly([(4.6,10.2),(19,-.8),(25,10.2)],'Y').rect(2.4,8.6,27,11,'O').shade('Y','O',2,0),'E')
    p.put(p.layer().poly([(20,8),(24,1),(30.4,.6),(27.4,5),(22,9)],'R').line(21,8.4,28,1.6,.9,'W',on='R'),'E')
    for x in (10.5,18.5): p.put(p.layer().ell(x,17.6,2.4,3,'W').ell(x+.5,18.2,1.5,1.9,'B').rect(x-.2,17.4,x+1.2,18.9,'E',on='B'),'E')
    p.put(p.layer().rect(18,21.4,36.6,25,'Z').rect(18,24,36.6,25,'A').ell(35,23.2,1.9,2.1,'O').rect(24,22,26,24,'A'),'E')
    p.put(p.layer().ell(7,23.6,1.9,1.4,'P'))
    p.put(p.layer().ell(13.4,25.2,4.6,3.2,'R').rect(8,20,19,25,'Z',on='R').rect(10,25,17,26,'W',on='R'),'E')
    p.put(p.layer().rect(8.6,21,18,24.9,'Z'));p.put(p.layer().dots('E',(8,24),(18,24)));return p.rows()
def potato():          # L179: a potato bodybuilder holds a barbell up
    p=Pic(40,40)
    p.put(p.layer().rect(0,36,40,40,'X').rect(0,36,40,37,'E'))
    p.put(p.layer().rect(2,5,38,7,'X'),'E')
    for x,c in ((1,'N'),(4.4,'B'),(33,'B'),(36.4,'N')): p.put(p.layer().rect(x,1 if c=='B' else 2.6,x+2.6,11 if c=='B' else 9.4,c),'E')
    for s in (1,-1):
        X=lambda x:20+s*(x-20)
        p.put(p.layer().line(X(28),25,X(34.6),19.6,5.4,'Y').line(X(34.6),19,X(31),9,3.8,'Y').ell(X(33.6),18.4,3,3.4,'Y').shade('Y','A',1,1),'E')
        p.put(p.layer().ell(X(31),6.4,2.7,2.5,'Y'),'E')
        p.put(p.layer().ell(X(24.6),35.6,4.4,2.2,'N'),'E')
    p.put(p.layer().line(20.4,12,20.4,9.4,1.2,'G').ell(17.6,9.6,2.7,1.5,'G').ell(23.2,9.2,2.7,1.5,'G'),'E')
    l=p.layer().ell(20.4,22.4,8.6,10.4,'Y').ell(20,27,11.2,8.6,'Y').rect(16,14,19,15,'W',on='Y');p.put(l,'E')
    for x in (16,24.4):
        p.put(p.layer().ell(x,21,2.9,3.1,'W'),'E');p.put(p.layer().rect(x+.8,20,x+3.4,23,'E'))
    p.put(p.layer().rect(13.4,16.4,18,17.6,'E').rect(23,16.4,27,17.6,'E'))
    p.put(p.layer().poly([(17.4,25.4),(23.6,25.4),(22.4,27.8),(18.6,27.8)],'R'),'E',True)
    p.put(p.layer().rect(11,33,29,34,'E').rect(28,32,30,33,'E').rect(29,31,30,32,'E'));p.put(p.layer().poly([(11.4,26.6),(14.6,26.6),(16.6,28.6),(23.8,28.6),(26,26.6),(29.4,26.6),(30,29),(28,33),(12,33),(9.4,29)],'R').rect(19.4,30.2,21.6,32.2,'W'))
    p.put(p.layer().rect(25,13,27,15,'A').rect(13,24,15,26,'A').rect(26,25,28,26,'A'));return p.rows()
def matchbox():        # L237: a forest grown in an open matchbox
    p=Pic(40,37)
    def tree(x,b,h,w):
        p.put(p.layer().rect(x-1,b-2,x+1,b+3,'A'),'E');l=p.layer()
        for k in range(3): y=b-h+k*h*.27;l.poly([(x,y),(x+w*(.55+.22*k),y+h*.46),(x-w*(.55+.22*k),y+h*.46)],'G')
        l.fill(lambda u,v:u<x-.6 and (u-x+w)*.6+v*.35<b*.35+1,'L',on='G');p.put(l,'M')
    tree(7.5,19,15,5.4);tree(32.5,19,14,5.4);tree(20,19,19,7)
    p.put(p.layer().ell(13.2,19.4,3.6,3.2,'R').rect(9,19.4,18,23,'C').dots('C',(12,17),(14,18),(15,18),(11,18)),'E')
    p.put(p.layer().ell(26.6,20,2.6,2.4,'R').rect(22,20,31,23,'C').dots('C',(26,18),(27,19)),'E')
    p.put(p.layer().poly([(3,20.6),(37,20.6),(38,25),(2,25)],'L').fill(lambda x,y:int(x)%5==1 and y>22,'G',on='L'),'E')
    l=p.layer().rect(1,24,39,37,'B').rect(1,33.4,39,37,'A').rect(6,26.6,34,32.6,'C');p.put(l,'N')
    p.put(p.layer().ell(20,30,2.9,2.6,'R').poly([(20,26),(22.4,29.6),(17.4,29.6)],'R').ell(20,30.6,1.6,1.7,'O'))
    for s in (1,-1):
        x=lambda v:20+s*(v-20);p.put(p.layer().rect(min(x(25),x(31)),29,max(x(25),x(31)),30.6,'A').rect(min(x(30),x(32)),28.4,max(x(30),x(32)),31,'R'))
    return p.rows()
def duckling():        # L250: the ugly duckling on the pond, a swan in the water under it
    p=Pic(36,36,'S')
    p.put(p.layer().rect(0,17,36,36,'B'))
    p.put(p.layer().ell(12.6,5,4.8,2.2,'W').ell(9.6,4,3.4,2.8,'W'))
    for x,h in ((1.5,4),(4.5,8),(34.5,3)): p.put(p.layer().line(x,h+3,x,20,1.2,'M'));p.put(p.layer().ell(x,h+1.6,1.3,2.9,'A'))
    l=p.layer().ell(17,17.2,11,6.4,'X').poly([(6,16),(3.4,10.4),(11,14)],'X').shade('X','D',1,1);p.put(l,'D')
    p.put(p.layer().ell(14.4,16.6,5.6,3.4,'D').ell(13.8,15.8,4.4,2.2,'X'),'D')
    p.put(p.layer().poly([(28.6,8.4),(35,10.6),(28.6,13)],'O').rect(28.6,10.6,35,11.4,'D',on='O'),'D')
    l=p.layer().ell(24.4,9.6,5.8,5.8,'X').shade('X','D',0,1);p.put(l,'D')
    p.put(p.layer().line(22.8,4,21.4,1,1.2,'D').line(24.8,3.8,25.4,.8,1.2,'D'))
    p.put(p.layer().ell(25.6,8.6,2.1,2.4,'W').rect(25,8,27,10,'D'))
    l=p.layer().ell(15,27.6,10.4,3.5,'W').poly([(5,27),(2,33),(10,30)],'W').line(23.6,27,28,30,2.8,'W').line(28,30,25.6,33.4,2.4,'W').ell(24.6,33.4,2.3,1.8,'W');p.put(l,'N')
    p.put(p.layer().poly([(22.6,31.8),(18.4,33.6),(22.6,35)],'O'),'N');p.put(p.layer().dots('D',(24,33)))
    p.put(p.layer().ell(12.6,27.4,5,1.7,'S'))
    p.put(p.layer().rect(30.4,25,34.6,26,'N').rect(31,33.6,35,34.6,'N').rect(8,33.6,14,34.6,'N'));return p.rows()
if __name__=='__main__':
    d={'126':kite,'139':duck,'154':pinocchio,'179':potato,'237':matchbox,'250':duckling};o={k:f() for k,f in d.items() if len(sys.argv)<2 or k in sys.argv[1:]}
    json.dump(o,open(os.path.dirname(os.path.abspath(__file__))+'/six.json','w'))
