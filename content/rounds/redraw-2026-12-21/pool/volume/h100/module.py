"""python3 h100/module.py <first> <last> <out.mjs>: the finished pictures as a draft module for tools/rounds/pictures.mjs."""
import json,sys,os
V=os.path.dirname(os.path.dirname(os.path.abspath(__file__)));T=json.load(open(V+'/hundred.json'))['list'];a,b,out=int(sys.argv[1]),int(sys.argv[2]),sys.argv[3]
o=['// The hundred pictures of the owner\'s word of 2026-12-28 («Нужны картинки. Ты сможешь сгенерить 100 штук на разные тематики?»), P1224–P1323, in the volume style:','// content/rounds/redraw-2026-12-21/pool/volume/h100/ (models and hand work), hundred.json (the list). Drawn again the same day after his word','// «Элементы на картинках съехали. Так же есть сильное ощущение что некоторые картинки у нас были …»: seen straight on, the repeated subjects replaced.','export default {theme:"Сто картинок на разные темы",pictures:[']
for n in range(a,b+1):
    k=f'P{n}';t,f,s=T[k];r=json.load(open(f'{V}/pics/{k}.json'))['rows'];o.append(' {title:%s,family:%s,subject:%s,source:"оригинал Bloomlings",forLevel:451,rows:['%tuple(json.dumps(x,ensure_ascii=False) for x in(t,f,s)));o+=['  "%s",'%q for q in r];o.append(' ]},')
o.append(']};');open(out,'w').write('\n'.join(o)+'\n');print(out,b-a+1)
