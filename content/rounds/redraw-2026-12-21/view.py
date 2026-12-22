import os,sys; H=os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0,H)
from clean import *; from draw import cube
def grid(items,cols,box,out):
    n=len(items);rn=-(-n//cols);im=Image.new('RGB',(cols*(box+6),rn*(box+18)),'white');d=ImageDraw.Draw(im)
    for i,(r,p,t) in enumerate(items):
        px=max(2,box//max(len(r),len(r[0])));X=(i%cols)*(box+6);Y=(i//cols)*(box+18);im.paste(cube(r,p,px),(X,Y));d.text((X,Y+box+2),t,fill='black')
    im.save(out)
if __name__=='__main__':
    E=json.load(open(H+'/events.json'));N={f"{o['set']}-{o['n']}":o for o in ALL}
    big=[k for k in E if len(''.join(E[k]['rows']))> 1330 and E[k]['loss']>=0 and N[k]['w']>=50]
    for s in ('valentine','easter','summer-fest'):
        ks=sorted([k for k in big if k.startswith(s)],key=lambda k:len(''.join(E[k]['rows'])))
        grid([(E[k]['rows'],E[k]['pal'],f"{k} {len(''.join(E[k]['rows']))} loss {E[k]['loss']}") for k in ks],6,330,f'big-{s}.png')
        sm=sorted([k for k in E if k.startswith(s) and k not in big],key=lambda k:int(k.rsplit('-',1)[1]))
        grid([(E[k]['rows'],E[k]['pal'],f"{k}") for k in sm],10,200,f'small-{s}.png')
