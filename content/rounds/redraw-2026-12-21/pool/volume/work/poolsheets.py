import json,glob,sys,os
sys.path.insert(0,'/home/user/bloomlings/content/rounds/redraw-2026-12-21')
from draw import cube,PAL
from PIL import Image,ImageDraw,ImageFont
PAL=json.load(open('/home/user/bloomlings/content/rounds/redraw-2026-12-21/pal4.json'))
O='/tmp/claude-0/s/053257380659/scratchpad/mem/pool/'
A=sorted((json.load(open(f)) for f in glob.glob('/home/user/bloomlings/content/rounds/approved/pool/*.json')),key=lambda a:a['code'])
fr=[a for a in A if a['state']=='free']
F=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf',18)
def sheet(its,cols,box,out,title=False):
    rn=-(-len(its)//cols);im=Image.new('RGB',(cols*(box+10),rn*(box+30)),'white');d=ImageDraw.Draw(im)
    for i,a in enumerate(its):
        px=max(2,box//max(a['w'],a['h']));t=cube(a['rows'],PAL,px);X=(i%cols)*(box+10);Y=(i//cols)*(box+30)
        im.paste(t,(X+(box-t.width)//2,Y+(box-t.height)//2));d.text((X+4,Y+box+4),a['code']+(' '+a['title'][:20] if title else ''),fill='black',font=F)
    im.save(out)
if __name__=='__main__':
    json.dump([{k:a.get(k) for k in('code','title','subject','family','direction','source','w','h','N','colours','stages')} for a in fr],open(O+'titles.json','w'),ensure_ascii=False,indent=0)
    for s in range(0,len(fr),14): sheet(fr[s:s+14],5,352,O+f'blind-{s//14+1:02d}.png')
    for s in range(0,len(fr),42): sheet(fr[s:s+42],7,264,O+f'title-{s//42+1}.png',True)
    print(len(fr),[ (x,fr[x*14]['code']) for x in range(0,24)])
