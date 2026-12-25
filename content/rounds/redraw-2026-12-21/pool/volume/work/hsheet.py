"""python3 hsheet.py <out.png> H01 H02 …: a row a new picture without an old one: the picture | at phone size | the smooth model if any."""
from sheet import *
def go(out,codes):
    im=Image.new('RGB',(B+240+B//2+40,len(codes)*(B+30)),'white');d=ImageDraw.Draw(im)
    for i,c in enumerate(codes):
        Y=i*(B+30);f=f'{S}/pics/{c}.json';h=f'{S}/pics/{c}-hi.png'
        for X,b in((0,B),(B+10,230)): d.rectangle((X,Y,X+b,Y+b),fill=(221,212,196))
        if os.path.exists(f): r=json.load(open(f))['rows'];one(im,r,0,Y,B);t=cube(r,PAL,8);k=215/max(t.size);t=t.resize((int(t.width*k),int(t.height*k)),Image.LANCZOS);im.paste(t,(B+10+(230-t.width)//2,Y+(230-t.height)//2))
        if os.path.exists(h): im.paste(Image.open(h).resize((B//2,B//2)),(B+250,Y))
        d.text((6,Y+B+4),f'{c}: new | phone size | model',fill='black',font=F2)
    im.save(out)
if __name__=='__main__': go(sys.argv[1],sys.argv[2:])
