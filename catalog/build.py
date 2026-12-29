from descriptions import describe
"""Build the embedded offline lessons. Python 3.10+, no network or third party packages."""
from pathlib import Path
import gzip, json, random, re, collections
from practice_sets import extend
from lessons import drills
from applied import applied
from timeline import timeline
from facts import facts
here=Path(__file__).resolve().parent
data=here/'data'
assets=here.parent/'src/Assets'
out=assets/'catalog-sets'
out.mkdir(exist_ok=True)
languages='ru en es zh ja de fr pt'.split()
sets=[]
def question(text,answer,pool,rng,**kw):
    other=list(dict.fromkeys(str(x) for x in pool if str(x).casefold()!=str(answer).casefold()))
    options=[str(answer)]+rng.sample(other,3)
    rng.shuffle(options)
    return dict(Text=text,Options=options,CorrectIndex=options.index(str(answer)),**kw)
def register(key,title,category,level,rows):
    sets.append(dict(Id=key,Titles=title.split('|') if isinstance(title,str) else title,Category=category,Level=level,Questions=rows))
def words():
    names=['Русский|Russian|Ruso|俄语|ロシア語|Russisch|Russe|Russo','Английский|English|Inglés|英语|英語|Englisch|Anglais|Inglês',
      'Испанский|Spanish|Español|西班牙语|スペイン語|Spanisch|Espagnol|Espanhol','Китайский|Chinese|Chino|中文|中国語|Chinesisch|Chinois|Chinês',
      'Японский|Japanese|Japonés|日语|日本語|Japanisch|Japonais|Japonês','Немецкий|German|Alemán|德语|ドイツ語|Deutsch|Allemand|Alemão',
      'Французский|French|Francés|法语|フランス語|Französisch|Français|Francês','Португальский|Portuguese|Portugués|葡萄牙语|ポルトガル語|Portugiesisch|Portugais|Português']
    prompt='Какое слово подходит к картинке?|Which term matches the picture?|¿Qué palabra corresponde a la imagen?|哪个词与图片相符？|絵に合う言葉はどれですか？|Welches Wort passt zum Bild?|Quel mot correspond à l’image ?|Qual palavra corresponde à imagem?'.split('|')
    vocab=[x.split('\t') for x in (data/'lexicon.tsv').read_text(encoding='utf8').splitlines() if x.strip()]
    for t,lang in enumerate(languages):
        for j,level in enumerate('A1 A2 B1 B2 C1 C2'.split()):
            block=vocab[j*len(vocab)//6:(j+1)*len(vocab)//6]
            rows=[[] for _ in languages]
            for i,rec in enumerate(block):
                rng=random.Random(rec[0]+lang)
                answer=rec[t+1]
                pool=[w[t+1] for w in block if w[0]!=rec[0] and not any(a in b or b in a for a,b in zip(w[1:],rec[1:]))]
                q=question('',answer,pool,rng,Picture=rec[0])
                for l in range(8):
                    rows[l].append(dict(q,Text=prompt[l],Gloss=rec[l+1]))
            register('vocab-'+lang+'-'+level,names[t],'language',level,rows)
def initial():
    for path in sorted(data.glob('*.json')):
        s=json.loads(path.read_text(encoding='utf8'))
        if not isinstance(s,dict) or 'Questions' not in s:continue
        if s['Id']=='composers':
            for j,qs in enumerate(s['Questions']):
                for work,author in [('Die Zauberflöte, K. 620','Wolfgang Amadeus Mozart'),('Lohengrin','Richard Wagner'),('Tosca','Giacomo Puccini'),('La Bohème (1896)','Giacomo Puccini'),('Nabucco','Giuseppe Verdi'),('Turandot (1926)','Giacomo Puccini'),('L’elisir d’amore','Gaetano Donizetti'),('Lucia di Lammermoor','Gaetano Donizetti'),('Norma','Vincenzo Bellini'),('Madama Butterfly','Giacomo Puccini'),('Il trovatore','Giuseppe Verdi'),('Otello (1887)','Giuseppe Verdi')]:
                    if work.startswith('Die '):continue
                    qs.append(question(qs[0]['Text'].replace('Symphony No. 5 in C minor',work),author,['Giacomo Puccini','Giuseppe Verdi','Richard Wagner','Gaetano Donizetti','Vincenzo Bellini'],random.Random(work)))
        if s['Id']=='currencies':
            for q in s['Questions'][0]:q['Text']='Укажите код валюты (ISO 4217) · '+q['Text'].split('валюты ')[-1].rstrip('?')
        if s['Id']=='capitals':
            names=json.loads((data/'countries2.json').read_text(encoding='utf8'))
            for j,lang in enumerate(languages):
                table={x['en'][1]:x[lang][1] for x in names}
                if not j:
                    table.update(dict(zip("Saint John's|Sucre|Reykjavik|Ulan Bator|Abuja|Oslo|Yaren|City of San Marino|Lobamba|Nuku'alofa|Washington D.C.|Sana'a".split('|'),'Сент-Джонс|Сукре|Рейкьявик|Улан-Батор|Абуджа|Осло|Ярен|Сан-Марино|Лобамба|Нукуалофа|Вашингтон|Сана'.split('|'))))
                table['Colombo']={0:'Шри-Джаяварденепура-Котте',3:'斯里贾亚瓦德纳普拉科特',4:'スリジャヤワルダナプラコッテ'}.get(j,'Sri Jayawardenepura Kotte')
                s['Questions'][j]=[q for q in s['Questions'][j] if q['Options'][q['CorrectIndex']] not in ('Yaren','Lobamba')]
                for q in s['Questions'][j]:
                    q['Options']=[table.get(x,x) for x in q['Options']]
            for q in s['Questions'][0]:q['Text']='Назовите столицу страны «'+q['Text'].removeprefix('Какая столица у ').rstrip('?')+'».'
        if s['Id']=='films':
            for i in range(8):s['Questions'][i]=s['Questions'][i][:300]
        if s['Id'].startswith('elements-'):
            for j,qs in enumerate(s['Questions']):
                symbols=[re.search(r'symbol ([A-Z][a-z]?)\?',x['Text']) for x in s['Questions'][1]]
                pool=[m[1] for m in symbols if m]
                for q,m in zip(list(qs),symbols):
                    if m:
                        el=q['Options'][q['CorrectIndex']]
                        prompt='Выберите символ элемента|Choose the symbol for|Elige el símbolo de|选择元素符号|元素記号を選択|Elementsymbol für|Symbole de|Símbolo de'.split('|')[j]
                        qs.append(question(prompt+' · '+el,m[1],pool,random.Random(el)))
            if s['Id']=='elements-easy':
                for l,qs in enumerate(s['Questions']):
                    for i in range(1,31):
                        name=qs[i-1]['Options'][qs[i-1]['CorrectIndex']]
                        prompt='Сколько электронов в нейтральном атоме?|Electrons in a neutral atom?|¿Cuántos electrones en un átomo neutro?|中性原子的电子数？|中性原子の電子数は？|Elektronenzahl eines neutralen Atoms?|Électrons dans un atome neutre ?|Elétrons no átomo neutro?'.split('|')[l]
                        qs.append(question(prompt+' · '+name,i,range(1,35),random.Random(i)))
        sets.append(s)
def write(path,obj):
    content=json.dumps(obj,ensure_ascii=False,separators=(',',':')).encode()
    path.write_bytes(gzip.compress(content,compresslevel=7,mtime=0))
def compile_catalog():
    initial()
    words()
    extend(sets)
    drills(register,question)
    applied(register,question)
    facts(data,register,question)
    timeline(data,register,question)
    for level in ('junior','middle','senior'):
        linux=next(x for x in sets if x['Id']=='linux-terminal-'+level)
        shell=next(x for x in sets if x['Id']=='bash-'+level)
        for q,extra in zip(linux['Questions'],shell['Questions']):q.extend(extra)
        sets.remove(shell)
    tech=next(x for x in sets if x['Id']=='programming-languages')
    apps=next(x for x in sets if x['Id']=='programs')
    tech['Titles']='Создатели языков и программ|Language and software creators|Creadores de lenguajes y software|语言与软件开发者|言語とソフトの開発者|Sprach- und Softwareentwickler|Créateurs de langages et logiciels|Criadores de linguagens e software'.split('|')
    for j,row in enumerate(tech['Questions']):
        row.extend(apps['Questions'][j])
        for software,author in [('Blender','Blender Foundation'),('Mozilla Firefox','Mozilla'),('Visual Studio Code','Microsoft'),('IntelliJ IDEA','JetBrains'),('LibreOffice','The Document Foundation'),('Photoshop','Adobe'),('iOS','Apple'),('Godot Engine','Godot Foundation'),('Unreal Engine','Epic Games'),('Krita','KDE'),('Chrome','Google'),('PyCharm','JetBrains'),('Xcode','Apple'),('Eclipse IDE','Eclipse Foundation'),('Autodesk Maya','Autodesk'),('Premiere Pro','Adobe'),('Edge','Microsoft'),('Excel','Microsoft'),('Safari','Apple'),('Android Studio','Google'),('PowerPoint','Microsoft'),('After Effects','Adobe'),('Illustrator','Adobe'),('Final Cut Pro','Apple'),('AutoCAD','Autodesk')]:
            row.append(question(apps['Questions'][j][0]['Text'].split('\n')[0]+'\n'+software,author,['Microsoft','Adobe','Apple','JetBrains','Autodesk','Epic Games'],random.Random(software)))
    sets.remove(apps)
    index=[];ids=set()
    for entry in sets:
        key=entry['Id']
        assert key not in ids and re.fullmatch('[a-zA-Z0-9-]+',key),key
        ids.add(key)
        rows=entry['Questions']
        assert len(rows)==len(entry['Titles'])==8,key
        # Keep a question only if each language has an unambiguous and distinct prompt.
        seen=[set() for _ in languages]
        valid=[[] for _ in languages]
        assert len(set(map(len,rows)))==1,key
        for parallel in zip(*rows):
            keys=[(q['Text'],q.get('FlagCode'),q.get('Picture'),tuple(sorted(q['Options'])) if q.get('Gloss') and not q.get('Picture') else None) for q in parallel]
            if any(k in s for s,k in zip(seen,keys)): continue
            if any(len({s.strip().casefold() for s in q['Options']})!=len(q['Options']) for q in parallel):continue
            for i,q in enumerate(parallel):
                assert q['Text'].strip() and all(x.strip() for x in q['Options']) and 0<=q['CorrectIndex']<len(q['Options'])<=5,key
                if q.get('FlagCode'):assert (assets/'flags'/(q['FlagCode']+'.png')).exists()
                if q.get('Picture'):assert (assets/'words'/(q['Picture']+'.png')).exists()
                seen[i].add(keys[i]);valid[i].append(q)
        n=len(valid[0])
        assert 0<n<=(500 if entry['Category']=='language' else 300),(key,n)
        write(out/(key+'.gz'),valid)
        index.append({k:v for k,v in entry.items() if k!='Questions'}|{'Count':n,'Descriptions':describe(entry,valid)})
    write(assets/'catalog-index.json.gz',dict(Languages=languages,Sets=index))
    report='\n'.join(f"{e['Id']}\t{e['Titles'][0]}\t{e['Level']}\t{e['Count']}" for e in index)
    (here/'inventory.tsv').write_text('ID\tТема\tУровень\tВопросы\n'+report+'\n',encoding='utf-8-sig')
    print(len(index),len(set(e['Titles'][0] for e in index)),sum(e['Count'] for e in index))
    print([(e['Id'],e['Count']) for e in index if e['Count']<100])
if __name__=='__main__':compile_catalog()
