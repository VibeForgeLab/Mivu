import json, random, re
from collections import Counter
from facts import languages
dates={
'worldhistory':'Всемирная история · войны|World history · wars|Historia mundial · guerras|世界史 · 战争|世界史 · 戦争|Weltgeschichte · Kriege|Histoire mondiale · guerres|História mundial · guerras',
'historicalevents':'Хронология сражений|Battles in time|Cronología de batallas|战役年代|戦いの年代|Chronik der Schlachten|Chronologie des batailles|Cronologia das batalhas',
'booksdates':'История литературы|Literary history|Historia literaria|文学史|文学史|Literaturgeschichte|Histoire littéraire|História da literatura',
'historicart':'История живописи|History of painting|Historia de la pintura|绘画史|絵画史|Geschichte der Malerei|Histoire de la peinture|História da pintura',
'chemicals':'Открытие элементов|Element discoveries|Descubrimiento de elementos|元素发现|元素の発見|Entdeckung der Elemente|Découverte des éléments|Descoberta dos elementos',
'discovery':'Открытия малых планет|Minor planet discoveries|Descubrimientos de planetas menores|小行星的发现|小惑星の発見|Entdeckung von Kleinplaneten|Découverte des petites planètes|Descoberta de planetas menores',
'missions':'История космических запусков|Space launch history|Historia de lanzamientos espaciales|航天发射史|宇宙打ち上げ史|Geschichte der Raumfahrtstarts|Lancements spatiaux|História dos lançamentos espaciais'}
prompts=[
'Что началось раньше?|Which began first?|¿Qué comenzó antes?|哪项最先开始？|最初に始まったのは？|Was begann zuerst?|Quel événement a commencé en premier ?|O que começou primeiro?',
'Какое произведение появилось раньше?|Which work appeared first?|¿Qué obra apareció primero?|哪部作品最早问世？|最も早く発表された作品は？|Welches Werk entstand zuerst?|Quelle œuvre est apparue en premier ?|Qual obra surgiu primeiro?',
'Что открыли раньше?|Which was discovered first?|¿Qué se descubrió antes?|哪项最早被发现？|最初に発見されたのは？|Was wurde zuerst entdeckt?|Quel élément a été découvert en premier ?|Qual foi descoberto primeiro?',
'Что запустили раньше?|Which was launched first?|¿Qué se lanzó primero?|哪项最早发射？|最初の打ち上げは？|Was wurde zuerst gestartet?|Quel lancement a eu lieu en premier ?|Qual foi lançado primeiro?']
def timeline(data,register,question):
 for i,(key,title) in enumerate(dates.items()):
    items=json.loads((data/(key+'.json')).read_text(encoding='utf8'))
    freq=[Counter(x[l][0] for x in items) for l in languages]
    items=[x for x in items if all(freq[j][x[l][0]]==1 and not re.search(r'\b(1\d{3}|20\d\d)\b',x[l][0]) for j,l in enumerate(languages))]
    rng=random.Random(key)
    years=lambda x:int(x['en'][1])
    prompt=prompts[[0,0,1,1,2,2,3][i]].split('|')
    used=set()
    for lvl,gap in zip(('easy','medium','hard'),([8,3,1] if i==6 else [100,50,20] if i in (2,3) else [55,25,10])):
        rows=[[] for _ in languages]
        seen=set()
        for attempt in range(12000):
            group=sorted(rng.sample(items,4),key=years)
            reverse=i==5 and attempt%2
            if reverse: group.reverse()
            delta=abs(years(group[1])-years(group[0]))
            if delta<gap or (lvl!='easy' and delta>gap*3):continue
            correct=group[0];rng.shuffle(group)
            signature=tuple(sorted(x['en'][0] for x in group))
            if signature in used:continue
            used.add(signature)
            seen.add(signature)
            for j,l in enumerate(languages):
                rows[j].append(dict(Text=('Что открыли позже всего?|Which was discovered last?|¿Qué se descubrió en último lugar?|哪项最后被发现？|最後に発見されたのは？|Was wurde zuletzt entdeckt?|Quel objet a été découvert en dernier ?|Qual foi descoberto por último?'.split('|')[j] if reverse else prompt[j]),Options=[x[l][0] for x in group],CorrectIndex=group.index(correct),Gloss=str(years(correct))))
            if len(seen)>=100:break
        if len(seen)==100:register(key+'-'+lvl,title,'history' if i<2 else 'culture' if i<4 else 'science',lvl,rows)

