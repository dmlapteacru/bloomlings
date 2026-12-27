"""python3 sheet.py out.png P9231 ... : the finished scenes (work/*.json) on one sheet, old small beside new."""
import sys
from check import *
def sheet(out,cs,cols=4,S=440):
    from PIL import ImageFont
    f=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf',17);n=len(cs);o=Image.new('RGB',(cols*(S+170),-(-n//cols)*(S+30)),'white');d=ImageDraw.Draw(o)
    for k,c in enumerate(cs):
        j=json.load(open(f'{H}/work/{c}.json'));R=j['rows'];im=draw(R,j['pal'],20);z=S/max(im.size);im=im.resize((round(im.width*z),round(im.height*z)),Image.LANCZOS);ev,t,R0,p0=was(c);q=draw(R0,p0,8);q=q.resize((160,160*q.height//q.width),Image.LANCZOS)
        x=k%cols*(S+170);y=k//cols*(S+30);o.paste(im,(x,y+24));o.paste(q,(x+S+4,y+24));p,cr=patches8(R);d.text((x,y+2),f'{c} {t} {len(R[0])}x{len(R)} · {p} пятен',font=f,fill='black')
    o.save(out);print(out,o.size)
if __name__=='__main__': sheet(sys.argv[1],sys.argv[2:])
