import json,random,glob,sys
sys.path.insert(0,'/tmp/claude-0/s/053257380659/scratchpad/mem')
from poolsheets import *
import os
R='/home/user/bloomlings/content/rounds/'
man={p['id']:p for p in json.load(open(R+'pictures/manifest.json'))['pictures']}
was={o['id']:o for o in json.load(open(R+'redraw-2026-12-21/all.json')) if o['set']=='main'}
random.seed(7)
used=[a for a in A if a['state']=='used']
red=random.sample([a for a in used if man[a['code']].get('redrawn')],28); kept=random.sample([a for a in used if not man[a['code']].get('redrawn')],28)
rest=[a for a in used if man[a['code']].get('redrawn') and a not in red]; bef=random.sample(rest,28)
items=[dict(g='free',code=a['code'],title=a['title'],rows=a['rows']) for a in fr]+[dict(g='after',code=a['code'],title=a['title'],rows=a['rows']) for a in red]+[dict(g='kept',code=a['code'],title=a['title'],rows=a['rows']) for a in kept]+[dict(g='before',code=a['code'],title=a['title'],rows=was[a['code']]['rows']) for a in bef]
B=O+'blind/';os.makedirs(B,exist_ok=True)
F2=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf',22)
key={}
for rnd in (1,2):
    it=items[:];random.shuffle(it)
    for s in range(0,len(it),15):
        im=Image.new('RGB',(5*362,3*386),'white');d=ImageDraw.Draw(im);k=s//15+1
        for i,a in enumerate(it[s:s+15]):
            px=max(2,352//max(len(a['rows']),len(a['rows'][0])));t=cube(a['rows'],PAL,px);X=(i%5)*362;Y=(i//5)*386
            im.paste(t,(X+(352-t.width)//2,Y+(352-t.height)//2));d.text((X+4,Y+356),f'#{s+i+1}',fill='black',font=F2);key[f'{rnd}:{s+i+1}']=dict(g=a['g'],code=a['code'],title=a['title'])
        im.save(B+f'r{rnd}-{k:02d}.png')
json.dump(key,open(O+'key.json','w'),ensure_ascii=False);print(len(items))
