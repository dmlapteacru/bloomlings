"""python3 sheet.py <out.png> [--cols 2] <level…>: the owner's sheet, each level's picture now and new, side by side (the board's own cubes)."""
import json,os,sys
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H+'/..')
from draw import cube
from PIL import Image,ImageDraw,ImageFont
P=json.load(open(H+'/../pal4.json'));R=H+'/../..';N={**json.load(open(H+'/six.json')),**json.load(open(H+'/four.json'))}
T={'23':'фонтан','43':'динозавр','50':'витраж','60':'улитка','126':'воздушный змей','139':'утка-детектив','154':'Пиноккио','179':'картошка-качок','237':'лес в коробке','250':'гадкий утёнок'}
a=sys.argv[2:];C=2
if a[0]=='--cols': C=int(a[1]);a=a[2:]
f=lambda s:ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf',s);B,G=520,24
rows=-(-len(a)//C);im=Image.new('RGB',(C*(2*B+3*G)+G,rows*(B+90)+G),'#f6efe0');d=ImageDraw.Draw(im);c=lambda q:[x.replace('#','.').replace('b','.') for x in q]
for i,k in enumerate(a):
    X,Y=G+(i%C)*(2*B+3*G),G+(i//C)*(B+90);lv=json.load(open(f'{R}/levels/L{int(k):04d}.json'));old=json.load(open(f"{R}/pictures/{lv['picture']}.json"))['rows']
    d.text((X,Y),f'L{k} · {T[k]}',fill='#5a3a1e',font=f(26))
    for j,(q,t) in enumerate(((old,'сейчас'),(N[k],'новая'))):
        px=B//max(len(q),len(q[0]));p=cube(c(q),P,px);x=X+j*(B+G);im.paste(p,(x+(B-p.width)//2,Y+48+(B-p.height)//2));d.text((x+B-90,Y+6),t,fill='#9a7a50',font=f(22))
im.save(sys.argv[1]);print(im.size)
