"""Short targeted exercises. Each task carries the relation used for feedback."""
import random, math, ipaddress, statistics, itertools, posixpath
from fractions import Fraction as F

def applied(register,question):
 def topic(key,category,title,prompt,fn):
    for j,level in enumerate(('junior','middle','senior') if category=='tech' else ('easy','medium','hard')):
        rng=random.Random(key+level)
        seen=set();rows=[[] for _ in range(8)]
        for trial in range(4000):
            a,b,c,d=rng.sample(range(2,14+j*14),4)
            x,correct,pool,hint=fn(j,a,b,c,d,rng)
            if x in seen:continue
            if pool is None:
                v=F(correct)
                pool=[v+F(i,v.denominator) for i in [-5,-3,-2,-1,1,2,3,5] if v<0 or v+F(i,v.denominator)>=0]
            q=question('',correct,pool,rng)
            seen.add(x)
            for i,t in enumerate(prompt.split('|')):
                rows[i].append(dict(q,Text=t+'\n'+x,Gloss=hint))
            if len(seen)==110:break
        assert len(seen)>=100,(key,level,len(seen))
        register(key+'-'+level,title,category,level,rows)
 calc='Вычислите|Calculate|Calcula|计算|計算してください|Berechne|Calculez|Calcule'
 missing='Найдите пропущенное значение|Find the missing value|Halla el valor que falta|找出缺失值|空欄の数値は？|Finde den fehlenden Wert|Trouvez la valeur manquante|Determine o valor ausente'
 def perm(j,a,b,c,d,r):
    n=r.randrange(1,512);mask=r.randrange(1,512)
    def bits(v):return ''.join(x if v & (256>>k) else '-' for k,x in enumerate('rwxrwxrwx'))
    def octal(v):return f'{v:03o}'
    v=(n if j<2 else 0o666 & ~mask)
    f=bits if j!=1 else octal
    if j==2:
        n=r.choice([0o777,0o666,0o755,0o700,0o660,0o640,0o750])
        v=n & ~mask
    s=[f'chmod {octal(n)} file → ?',f'{bits(n)} → chmod ??? file',f'umask {octal(mask)} · open(O_CREAT, 0{octal(n)}) → ?'][j]
    return s,f(v),[f(v ^ (1<<k)) for k in range(9)],'r = 4 · w = 2 · x = 1' if j<2 else f'{octal(n)} & ~{octal(mask)} = {octal(v)}'
 topic('permissions','tech','Linux · права доступа|Linux · file permissions|Linux · permisos|Linux · 权限|Linux · 権限|Linux · Dateirechte|Linux · permissions|Linux · permissões','Определите права (без ACL).|Find the permissions (no ACL).|Permisos sin ACL|确定权限（无 ACL）|権限は？（ACL なし）|Rechte ohne ACL|Permissions sans ACL|Permissões sem ACL',perm)
 def paths(j,a,b,c,d,r):
    f,g,h,k=r.sample('src logs temp app build docs lib data bin etc cache test'.split(),4)
    start='/'+f+'/'+g
    relative=[f'../{h}',f'./{h}/../../{k}',f'../{h}/./{g}/../../{k}/../{g}'][j]
    v=posixpath.normpath(start+'/'+relative)
    return start+'\ncd '+relative+' && pwd',v,[f'/{f}',f'/{g}',f'/{h}',f'/{k}',start+'/'+h,'/'+g+'/'+k],v
 topic('paths','tech','Linux · пути|Linux · paths|Linux · rutas|Linux · 路径|Linux · パス|Linux · Pfade|Linux · chemins|Linux · caminhos','Все каталоги существуют. Что выведет pwd?|All directories exist. What does pwd print?|Las carpetas existen. ¿Qué muestra pwd?|目录都存在，pwd 输出什么？|すべてのディレクトリが存在。pwd の出力は？|Alle Verzeichnisse existieren. Ausgabe von pwd?|Tous les dossiers existent. Résultat de pwd ?|Todas as pastas existem. Saída de pwd?',paths)
 def network(j,a,b,c,d,r):
    p=r.choice([[8,16,24],[25,26,27,28,29,30],[11,13,17,19,21,23]][j])
    ip=ipaddress.ip_interface(f'10.{r.randrange(256)}.{r.randrange(256)}.{r.randrange(1,255)}/{p}')
    v=ip.network.network_address
    return str(ip),v,[ip.ip,ip.network.broadcast_address,v+1,v+2,v+3,v+4,ip.network.netmask],str(ip.network.netmask)
 topic('ipv4','tech','Сети · IPv4|Networks · IPv4|Redes · IPv4|网络 · IPv4|ネットワーク · IPv4|Netze · IPv4|Réseaux · IPv4|Redes · IPv4','Каков адрес сети?|What is the network address?|¿Cuál es la dirección de red?|网络地址是什么？|ネットワークアドレスは？|Wie lautet die Netzadresse?|Quelle est l’adresse réseau ?|Qual é o endereço de rede?',network)
 def rgb(j,a,b,c,d,r):
    rgb=[r.randint(0,255) for _ in range(3)]
    def hx(v):return '#'+''.join(f'{x:02X}' for x in v)
    if j==2:
        rgb=[17*r.randrange(16) for _ in rgb]
        return '#'+hx(rgb)[1::2],str(tuple(rgb)),[str(tuple(x)) for x in itertools.permutations(rgb)]+[str(tuple(y+1 if y<255 else 254 for y in rgb)) for _ in range(1)]+[str(tuple(y^v for y in rgb)) for v in [1,2,4,8]],hx(rgb)
    if j==1:return hx(rgb),str(tuple(rgb)),[str(tuple(y^v for y in rgb)) for v in [1,16,32,8,2]],'R · G · B'
    return str(tuple(rgb)),hx(rgb),[hx([x^v for x in rgb]) for v in [1,2,8,16,32]],'RGB → #RRGGBB'
 topic('rgb','tech','HTML и CSS · цвета|HTML and CSS · colors|HTML y CSS · colores|HTML 和 CSS · 颜色|HTML と CSS · 色|HTML und CSS · Farben|HTML et CSS · couleurs|HTML e CSS · cores','Выберите тот же цвет.|Select the same color.|Elige el mismo color.|选择相同颜色。|同じ色を選択。|Wähle dieselbe Farbe.|Choisissez la même couleur.|Escolha a mesma cor.',rgb)
 def stack(j,a,b,c,d,r):
    start=r.sample(range(1,30),7)
    v=start[:4]
    ops=[]
    for i in range(1+j):
        if j==0 or r.randrange(2):ops.append('push('+str(start[i+4])+')');v.append(start[i+4])
        else:ops.append('pop()');v.pop()
    if j==0:ops.append('pop()');v.pop()
    return str(start[:4])+' → '+' → '.join(ops)+' → pop()',v[-1],start,'LIFO'
 topic('stack','tech','Структуры данных · стек|Data structures · stack|Estructuras · pila|数据结构 · 栈|データ構造 · スタック|Datenstrukturen · Stapel|Structures · pile|Estruturas · pilha','Вершина справа. Что вернёт последний pop?|Top at right. What does the last pop return?|Cima a la derecha. ¿Qué devuelve el último pop?|栈顶在右，最后一次 pop 返回什么？|右端が先頭。最後の pop は？|Spitze rechts. Ergebnis des letzten pop?|Sommet à droite. Que renvoie le dernier pop ?|Topo à direita. Resultado do último pop?',stack)
 def sorting(j,a,b,c,d,r):
    v=r.sample(range(1,45),6+j)
    s=str(v)
    def swap(k,l):v[k],v[l]=v[l],v[k]
    alternatives=[]
    for n in range(4):
        swap(n,min(range(n,len(v)),key=v.__getitem__))
        alternatives.append(str(v))
    return s+f' · k = {j+1}',alternatives[j],alternatives+[s,str(sorted(v)),str(sorted(v,reverse=True)),str(v[::-1]),str(v[1:]+v[:1]),str(v[2:]+v[:2])],'min → 1, 2, …'
 topic('sorting','tech','Алгоритмы · сортировка выбором|Algorithms · selection sort|Algoritmos · selección|算法 · 选择排序|アルゴリズム · 選択ソート|Algorithmen · Selectionsort|Algorithmes · tri par sélection|Algoritmos · seleção','Массив после k шагов. Меняем минимум с первым неотсортированным элементом.|After k passes, swapping the minimum with the first unsorted element.|Tras k pasos, intercambia el mínimo con el primer elemento sin ordenar.|每次将最小值与未排序首项交换，k 次后？|未整列の先頭と最小値を交換。k 回後は？|Nach k Schritten. Minimum mit erstem unsortiertem Element tauschen.|Après k étapes, en échangeant le minimum avec le premier élément non trié.|Após k etapas, trocando o mínimo com o primeiro elemento não ordenado.',sorting)
 def units(j,a,b,c,d,r):
    n=r.randint(2,250)
    return [(f'{n} KiB → ? B',1024*n,None,'1 KiB = 1024 B'),(f'{n} MiB → ? bit',n*8388608,None,'1 MiB = 2²⁰ B'),(f'{a} GiB + {n} MiB → ? KiB',(a*1024+n)*1024,None,'1 GiB = 1024 MiB')][j]
 topic('storage','tech','Компьютерная грамотность · память|Computing · storage|Informática · almacenamiento|计算机 · 存储|コンピューター · 容量|IT · Speicher|Informatique · stockage|Informática · armazenamento',missing,units)
 def matrices(j,a,b,c,d,r):
    return [(f'[{a}, {b}] · [{c}, {d}]ᵀ',a*c+b*d,None,'ac + bd'),(f'det [[{a}, {b}], [{c}, {d}]]',a*d-b*c,None,'ad − bc'),(f'A = [[{a}, {b}], [{c}, {d}]] · det(A²)',(a*d-b*c)**2,None,'det(A²) = det(A)²')][j]
 topic('matrix','science','Линейная алгебра|Linear algebra|Álgebra lineal|线性代数|線形代数|Lineare Algebra|Algèbre linéaire|Álgebra linear',calc,matrices)
 def seq(j,a,b,c,d,r):
    v=[[a+i*b for i in range(5)],[a*(2+b%5)**i for i in range(5)],[a,b,a+b,a+2*b,2*a+3*b]][j]
    return ', '.join(map(str,v[:4]))+', ?  ·  '+['+d','×q','xₙ = xₙ₋₁ + xₙ₋₂'][j],v[4],None,[f'd = {b}',f'q = {2+b%5}',f'{v[2]} + {v[3]}'][j]
 topic('sequence','science','Числовые последовательности|Number sequences|Sucesiones|数列|数列|Zahlenfolgen|Suites|Sequências',missing,seq)
 def logic(j,a,b,c,d,r):
    code=[f'({a} < {b}) ∧ ({c} > {d})',f'¬({a} > {b}) ∨ ({c} = {d})',f'({a} > {b}) ⊕ ({c} < {d})'][j]
    v=[(a<b) and (c>d),not(a>b) or c==d,(a>b)^(c<d)][j]
    return code+' · (A, B, '+['A ∧ B','¬A ∨ B','A ⊕ B'][j]+')',f'{int(a<b if j==0 else a>b)}{int(c>d if j==0 else c==d if j==1 else c<d)}{int(v)}',[format(i,'03b') for i in range(8)],['AND','NOT / OR','XOR'][j]
 topic('logic','science','Математическая логика|Boolean logic|Lógica booleana|布尔逻辑|論理演算|Aussagenlogik|Logique booléenne|Lógica booleana','A и B — сравнения слева и справа. 1 = истина.|A and B are the left and right comparisons. 1 = true.|A y B son las comparaciones izquierda y derecha. 1 = verdadero.|A、B 是左右比较，1 为真。|A と B は左右の比較。1 は真。|A und B sind die Vergleiche links und rechts. 1 = wahr.|A et B sont les comparaisons gauche et droite. 1 = vrai.|A e B são as comparações à esquerda e à direita. 1 = verdadeiro.',logic)
 def trig(j,a,b,c,d,r):
    k=r.choice([0,30,45,60,90,120,135,150,180,210,225,240,270,300,315,330])+360*r.randrange(10)
    name=r.choice(['sin','cos']);t=(k+(90 if name=='cos' else 0))%360
    v={0:'0',30:'1/2',45:'√2/2',60:'√3/2',90:'1'}[min(t%180,180-t%180)]
    if t>180:v='−'+v
    angle=[str(k)+'°',str(k-3600)+'°',f'{F(k,180)}·π'][j]
    return f'{name}({angle})',v,['0','1','−1','1/2','−1/2','√2/2','−√2/2','√3/2','−√3/2'],f'{name}({k%360}°)'
 topic('trig','science','Тригонометрия|Trigonometry|Trigonometría|三角函数|三角関数|Trigonometrie|Trigonométrie|Trigonometria',calc,trig)



 from labs import labs
 labs(topic)
