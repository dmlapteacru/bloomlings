from scenes import *
import glob,re
def var(rows,pal=None,l=None):
    t=''.join(rows).replace('.','');d=dict(r=rows,n=len(t),k=len(set(t)-set('#b')))
    if pal is not None: d['p']={c:pal[c] for c in set(t)-set('#b')}
    if l: d['l']=l
    return d
def bg(rows):
    e=collections.Counter(rows[0]+rows[-1]+''.join(r[0]+r[-1] for r in rows)).most_common(1)[0][0];return round(100*''.join(rows).count(e)/len(''.join(rows)))
NOTE={'valentine-5':'Открытка с сердцем выглядывает из открытого конверта, раньше конверт был закрыт.','valentine-10':'Одна открытая коробка-сердце, вид сверху, без крышки.','valentine-23':'Очки надеты на жёлтый смайлик.','valentine-37':'Котики сидят на фоне полной луны, хвосты обвивают красное сердце.','valentine-47':'Два ряда сердец вместо одного.','easter-26':'Пряник-цветок заменён двумя пряниками-яйцами.','main-38':'Самое слабое место: ластик на качалке можно принять за телевизор.','main-51':'Совок теперь стоит прямо, закат нарисован внутри лопасти.','main-61':'Трубкозуб немного похож на кролика.','main-153':'Крылья стали птичьими вместо листьев.','main-167':'Мастерская внутри бусины всё ещё мелкая.','main-203':'Самолёт читается сразу, а то, что он из воды, видно только по цвету и каплям.','main-228':'Свёкла целиком стала сердцем.','main-221':'Кубиков стало на 27 % больше.'}
DROP=set(json.load(open(S+'/drop.json'))) if os.path.exists(S+'/drop.json') else set()
SC=make();items=[]
order=['main','valentine','easter','summer-fest']
for o in sorted(ALL,key=lambda o:(order.index(o['set']),o['n'])):
    k=f"{o['set']}-{o['n']}";ev=o['set']!='main';v=[var(o['rows'],palof(o) if ev else None)];w='Картинка читается, менять не предлагаю.'
    f=f'{S}/out/{k}.json'
    if k in SC:
        _,p,a,c=SC[k];v+=[var(a,p,'чистка'),var(c,p,'крупный план')]
        w=f"Большая сцена: отдельных пятен было {stats(o['rows'])[0]}, после чистки {stats(a)[0]}, на крупном плане {stats(c)[0]}."
        w+=f" Кубик на крупном плане шире в {max(o['w'],o['h'])/max(len(c[0]),len(c)):.1f} раза.".replace('.',',',1) if False else f" На крупном плане кубики крупнее в {str(round(o['w']/len(c[0]),1)).replace('.',',')} раза, а уровень короче: {len(''.join(c))} кубиков вместо {len(''.join(o['rows']))}."
    elif k not in DROP and os.path.exists(f):
        r=json.load(open(f));v.append(var(r['rows'],r['pal'] if ev else None,'перерисовка'))
        a,b=bg(o['rows']),bg(r['rows'])
        w='Перерисована: контур, тени и детали.'+(f' Фон занимал {a} % кубиков, теперь {b} %.' if ev and b<a-3 else '')
    if len(v)>1 and k in NOTE: w+=' '+NOTE[k]
    items.append(dict(s=o['set'],n=o['n'],t=o['title'],w=w,v=v))
data=json.dumps(dict(pal=PAL,items=items),ensure_ascii=False,separators=(',',':'))
open(S+'/kartinki.html','w').write(open(S+'/page.html').read().replace('__DATA__',data.replace('</','<\\/')))
print(len(items),'items,',sum(len(i['v'])>1 for i in items),'with variants,',len(data)//1024,'KB')
