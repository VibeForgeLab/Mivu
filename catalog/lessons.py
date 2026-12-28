import random, sqlite3, itertools, math
from fractions import Fraction

levels=['easy','medium','hard']
roles=['junior','middle','senior']
def drills(register,question):
 def practice(key,title,category,level,prompt,entries,count=120):
    rows=[[] for _ in range(8)]
    rng=random.Random(key+level)
    seen=set()
    for caption,result,others in entries:
        if caption in seen:continue
        seen.add(caption)
        if others is None:
            v=int(result)
            others=[v+i for i in [-5,-4,-3,-2,-1,1,2,3,4,5] if v+i>=0]
        q=question('',result,others,rng)
        for j,t in enumerate(prompt.split('|')): rows[j].append(dict(q,Text=t+'\n'+caption))
        if len(seen)==count:break
    assert len(rows[0])>=100,(key,level,len(rows[0]))
    register(key+'-'+level,title,category,level,rows)
 notes='C C♯ D D♯ E F F♯ G G♯ A A♯ B'.split()
 def pitch(x):return notes[x%12]+str(x//12)
 for tier,lev in enumerate(levels):
    rng=random.Random(lev)
    def intervals():
        for i in range(600):
            start=rng.randrange(24,61)
            gap=rng.randint(1,7) if tier==0 else rng.randint(1,12) if tier==1 else rng.randint(13,24)
            if tier==1 and i%2:gap=-gap
            yield pitch(start)+' → '+pitch(start+gap),abs(gap),range(1,9 if tier==0 else 13 if tier==1 else 25)
    practice('solfege','Сольфеджио · интервалы|Solfège · intervals|Solfeo · intervalos|视唱练耳 · 音程|ソルフェージュ · 音程|Gehörbildung · Intervalle|Solfège · intervalles|Solfejo · intervalos','music',lev,'Сколько полутонов между нотами?|How many semitones separate the notes?|¿Cuántos semitonos separan las notas?|相隔多少个半音？|何半音離れていますか？|Wie viele Halbtöne liegen zwischen den Tönen?|Combien de demi-tons séparent ces notes ?|Quantos semitons separam as notas?',intervals())
    def rhythm():
        for _ in range(500):
            units=[2,4,8] if not tier else [2,4,8,16] if tier==1 else [4,8,16,32]
            vals=[Fraction(rng.choice([1,1,3]) if tier else 1,rng.choice(units)) for n in range(5+tier)]
            v=sum(vals);step=Fraction(1,units[-1])
            yield ' + '.join(map(str,vals)),v,[v+i*step for i in [-3,-2,-1,1,2,3]]
    practice('rhythm','Ритм · длительности|Rhythm · durations|Ritmo · duraciones|节奏 · 时值|リズム · 音価|Rhythmus · Notenwerte|Rythme · durées|Ritmo · durações','music',lev,'Найдите суммарную длительность в целых нотах.|Total duration in whole notes?|Duración total en redondas|以全音符为单位求总时值。|全音符を単位に合計は？|Gesamtdauer in ganzen Noten?|Durée totale en rondes ?|Duração total em semibreves?',rhythm())
    def chords():
        qualities=[('maj',(0,4,7)),('m',(0,3,7)),('dim',(0,3,6)),('aug',(0,4,8))]
        if tier:qualities=[('maj7',(0,4,7,11)),('m7',(0,3,7,10)),('7',(0,4,7,10)),('m7♭5',(0,3,6,10))]
        for i in range(500):
            root=rng.randrange(24,60);label,seq=rng.choice(qualities)
            missing=rng.choice(seq[1:])
            args=[pitch(root+k) if k!=missing else '?' for k in seq]
            if tier==2:args=args[1:]+[pitch(root+12)]
            yield notes[root%12]+label+'   '+ ' · '.join(args),pitch(root+missing),[pitch(root+k) for k in range(1,12) if k not in seq]
    practice('chords','Гармония · аккорды|Harmony · chords|Armonía · acordes|和声 · 和弦|和声 · 和音|Harmonie · Akkorde|Harmonie · accords|Harmonia · acordes','music',lev,'Заполните пропуск по высоте звука. Используются диезы.|Complete the chord by pitch. Use sharps.|Completa el acorde por altura. Usa sostenidos.|按音高补全和弦，使用升号。|音高で和音を完成させます。シャープ表記です。|Ergänze die Tonhöhe. Verwende Kreuze.|Complétez la hauteur manquante avec des dièses.|Complete pela altura do som. Use sustenidos.',chords())
    def chess():
        files='abcdefgh'
        for a,b in itertools.product(range(64),repeat=2):
            x,y=a%8,a//8;u,v=b%8,b//8
            if a>=b:continue
            i,j=abs(x-u),abs(y-v)
            if tier==0:n=max(i,j)
            elif tier==1:n=1 if i*j==0 else 2
            else:
                if (i+j)%2:continue
                n=1 if i==j else 2
            yield files[x]+str(y+1)+' → '+files[u]+str(v+1),n,range(1,9)
    entries=list(chess());rng.shuffle(entries)
    p=['король|king|rey|王|キング|König|roi|rei','ладья|rook|torre|车|ルーク|Turm|tour|torre','слон|bishop|alfil|象|ビショップ|Läufer|fou|bispo'][tier].split('|')
    prompt='Минимум ходов на пустой доске|Fewest moves on an empty board|Mínimo de jugadas en tablero vacío|空棋盘上的最少步数|空の盤での最短手数|Wenigste Züge auf leerem Brett|Minimum de coups sur un échiquier vide|Menor número de lances no tabuleiro vazio'
    practice('chess','Шахматы · маршруты фигур|Chess · piece paths|Ajedrez · recorridos|国际象棋 · 路径|チェス · 経路|Schach · Wege|Échecs · trajets|Xadrez · trajetos','games',lev,'|'.join(t+' · '+u for t,u in zip(prompt.split('|'),p)),entries)
    def codes():
        for n in range(1,257):
            base=[2,16,8][tier]
            encoded=format(n,['b','X','o'][tier])
            yield f'{encoded} ({base}) → ? (10)',n,[n+1,n+base,n+2,n+base*2,n*2]
    practice('systems','Системы счисления|Number systems|Sistemas numéricos|进位制|記数法|Zahlensysteme|Bases numériques|Sistemas numéricos','tech',roles[tier],'Переведите в десятичную систему.|Convert to decimal.|Convierte a decimal.|转换为十进制。|十進数に変換。|Ins Dezimalsystem umrechnen.|Convertissez en décimal.|Converta para decimal.',codes(),256)
    output='Что будет выведено?|What is the output?|¿Cuál es la salida?|输出是什么？|出力は？|Was wird ausgegeben?|Quel résultat est affiché ?|Qual é a saída?'
    def shell():
        for _ in range(500):
            a,b,c=rng.sample(range(1,40),3)
            if tier==0:
                vals=[(f'echo {a} {b} {c} | wc -w',3),(f'echo {a}-{b}-{c} | cut -d- -f2',b),(f"printf '%s\\n' {a} {b} {c} | sort -n | head -1",min(a,b)),(f"printf '%s\\n' {a} {b} {c} | tail -1",c),(f'echo $(({a}+{b}*{c}))',a+b*c)]
            elif tier==1:
                vals=[(f'x=({a} {b} {c}); echo "${{x[1]}}"',b),(f'v={a}:{b}:{c}; echo "${{v##*:}}"',c),(f"echo {a} {b} {c} | awk '{{print $2+$3}}'",b+c),(f"printf '%s\\n' {a} {b} {c} | sort -rn | tail -1",min(a,b)),(f'echo $(({a}%{b}+{c}))',a%b+c)]
            else:
                vals=[(f'x={a}; (x={b}); echo "$x"',a),(f'x={a}; f() {{ local x={b}; }}; f; echo "$x"',a),(f'x={a}; {{ x={b}; }}; echo "$x"',b),(f'false | true; echo $((${{PIPESTATUS[0]}}+{a}))',a+1),(f"printf '%s\\n' {a} {b} {c} | awk 'NR>1 {{s+=$1}} END {{print s}}'",b+c)]
            s,v=rng.choice(vals);yield s,v,None
    practice('bash','Linux · практика Bash|Linux · Bash practice|Linux · práctica Bash|Linux · Bash 练习|Linux · Bash 演習|Linux · Bash-Praxis|Linux · exercices Bash|Linux · prática Bash','tech',roles[tier],output,shell())
    with sqlite3.connect(':memory:') as db:
        def sql():
            for _ in range(500):
                a,b,c=rng.sample(range(1,30),3)
                f=rng.choice([['SUM(x)','MIN(x)','MAX(x)','COUNT(*)','SUM(x+1)'],['COUNT(DISTINCT x)','SUM(x) FILTER(WHERE x%2=0)','MAX(x)-MIN(x)','SUM(CASE WHEN x>10 THEN x ELSE 0 END)'],['SUM(x) OVER (ORDER BY x ROWS UNBOUNDED PRECEDING)','DENSE_RANK() OVER (ORDER BY x)','LAG(x) OVER (ORDER BY x)','LEAD(x) OVER (ORDER BY x)']][tier])
                sql=f'WITH t(x) AS (VALUES ({a}),({b}),({c}),({b}))\nSELECT {f} FROM t'+(' ORDER BY x LIMIT 1 OFFSET 2' if tier==2 else '')
                v=db.execute(sql).fetchone()[0]
                if v is not None:yield sql,v,None
        practice('sql','SQL · SQLite|SQL · SQLite|SQL · SQLite|SQL · SQLite|SQL · SQLite|SQL · SQLite|SQL · SQLite|SQL · SQLite','tech',roles[tier],output,sql())
    def js():
        for _ in range(500):
            a,b,c=rng.sample(range(2,31),3)
            code,value=rng.choice([[(f'{a}+{b}*{c}',a+b*c),(f'{a}%{b}',a%b),(f'[{a},{b},{c}][1]',b),(f'Math.floor({a}/{b})',a//b)],[(f'[{a},{b},{c}].map(x=>2*x)[1]',2*b),(f'[{a},{b},{c}].reduce((x,y)=>x+y,0)',a+b+c),(f'[{a},{b},{c}].slice(1)[0]',b),(f'null ?? {a}',a)],[(f'(()=>{{let x={a}; const f=()=>x; x+={b}; return f()}})()',a+b),(f'((x,y=x+{a})=>y)({b})',a+b),(f'(()=>{{const a=[{a}];const b=[...a];a[0]={c};return b[0]}})()',a),(f'[{a},{b},{c}].sort((a,b)=>a-b).at(-1)',max(a,b))]][tier])
            yield 'console.log('+code+');',value,None
    practice('js',['JavaScript']*8,'tech',roles[tier],output,js())


