from fractions import Fraction as F
import random, math
def labs(topic):
 def lab(key,group,title,instruction,forms):
    def make(j,a,b,c,d,r):
        return forms[j](a,b,c,d)
    topic(key,group,title,instruction,make)
 fill='Найдите пропуск.|Fill in the missing value.|Completa el valor.|填入缺失值。|空欄を埋めてください。|Ergänze den Wert.|Complétez la valeur.|Complete o valor.'
 def exercise(s,v,hint):return s,v,None,hint
 lab('nuclear','science','Ядерная физика · состав ядра|Nuclear physics · nucleons|Física nuclear · nucleones|核物理 · 核子|原子核の構成|Kernphysik · Nukleonen|Physique nucléaire · nucléons|Física nuclear · núcleons',fill,[
 lambda a,b,c,d:exercise(f'Z = {a+b}, N = {a+c} → A = ?',2*a+b+c,'A = Z + N'),
 lambda a,b,c,d:exercise(f'A = {2*a+b+c}, Z = {a+b} → N = ?',a+c,'N = A − Z'),
 lambda a,b,c,d:exercise(f'A₁ = {a+b}, A₂ = {a+c}, Z₁ = Z₂ = {a} → N₂ − N₁ = ?',c-b,'ΔN = ΔA')])
 lab('waves','science','Физика волн|Wave physics|Ondas|波动|波動|Wellenphysik|Ondes|Ondas',fill,[
 lambda a,b,c,d:exercise(f'λ = {b} m, f = {a*10} Hz → v = ? m/s',a*b*10,'v = λf'),
 lambda a,b,c,d:exercise(f'v = {a*b} m/s, λ = {b} cm → f = ? Hz',100*a,'f = v/λ'),
 lambda a,b,c,d:exercise(f'v = {a*100} m/s, T = {c} ms → λ = ? cm',a*c*10,'λ = vT')])
 lab('photons','science','Квантовая физика · фотоны|Quantum physics · photons|Física cuántica · fotones|量子物理 · 光子|量子物理 · 光子|Quantenphysik · Photonen|Physique quantique · photons|Física quântica · fótons',fill,[
 lambda a,b,c,d:exercise(f'f₂/f₁ = {a}/{b} → E₂/E₁ = ?',F(a,b),'E = hf'),
 lambda a,b,c,d:exercise(f'λ₁ = {a*25} nm, λ₂ = {b*25} nm → E₂/E₁ = ?',F(a,b),'E = hc/λ'),
 lambda a,b,c,d:exercise(f'N₁ = {a}, N₂ = {b}, f₁ = {c} THz, f₂ = {d} THz → N₂hf₂/(N₁hf₁) = ?',F(b*d,a*c),'E = Nhf')])
 lab('space','science','Астрономия · световой путь|Astronomy · light travel|Astronomía · luz|天文 · 光程|天文学 · 光の距離|Astronomie · Lichtweg|Astronomie · trajet lumineux|Astronomia · percurso da luz','Примите c ≈ 300 000 км/с.|Use c ≈ 300,000 km/s.|Usa c ≈ 300 000 km/s.|取 c ≈ 300 000 km/s。|c ≈ 300 000 km/s とする。|Mit c ≈ 300 000 km/s.|Prenez c ≈ 300 000 km/s.|Use c ≈ 300 000 km/s.',[
 lambda a,b,c,d:exercise(f't = {a} min {b} s → s = ? km',(a*60+b)*300000,'s = ct'),
 lambda a,b,c,d:exercise(f's = {(a*60+b)*300000} km → t = ? s',a*60+b,'t = s/c'),
 lambda a,b,c,d:exercise(f'A → B → A : {a} min {b} s · AB = ? km',(a*60+b)*150000,'AB = ct/2')])
 lab('maps','geography','География · масштаб карт|Map scales|Escala de mapas|地图比例尺|地図の縮尺|Kartenmaßstab|Échelles des cartes|Escalas de mapas',fill,[
 lambda a,b,c,d:exercise(f'1 : {a*1000} · {b} cm → ? m',a*b*10,'1 m = 100 cm'),
 lambda a,b,c,d:exercise(f'1 : {a*10000} · ? cm → {b} km',F(10*b,a),'1 km = 100000 cm'),
 lambda a,b,c,d:exercise(f'1 : {a*10000} · {b} cm² → ? m²',b*(a*100)**2,'S₂/S₁ = k²')])
 lab('tempo','music','Темп и пульс|Tempo and pulse|Tempo y pulso|速度与脉搏|テンポと拍|Tempo und Puls|Tempo et pulsation|Tempo e pulsação',fill,[
 lambda a,b,c,d:exercise(f'{a*10+40} BPM · {b} min → ♩ × ?', (a*10+40)*b,'♩ = BPM × min'),
 lambda a,b,c,d:exercise(f'♩ = {a*5+60} BPM · 4/4 × {b} → ? s',F(240*b,a*5+60),'t = 60 × 4n / BPM'),
 lambda a,b,c,d:exercise(f'♩ = {a*3+80} BPM · 7/8 × {b} → ? s',F(210*b,a*3+80),'t = 60 × 3.5n / BPM')])
 lab('density','nature','Экология · плотность популяции|Ecology · population density|Ecología · densidad|生态 · 种群密度|生態 · 個体群密度|Ökologie · Populationsdichte|Écologie · densité|Ecologia · densidade',fill,[
 lambda a,b,c,d:exercise(f'N = {a*100}, S = {b} km² → N/km² = ?',F(100*a,b),'D = N/S'),
 lambda a,b,c,d:exercise(f'N = {a*10}, S = {b} ha → N/km² = ?',F(a*1000,b),'1 km² = 100 ha'),
 lambda a,b,c,d:exercise(f'(N₁,S₁) = ({a*10},{b} ha), (N₂,S₂) = ({c*10},{d} ha) → (N₁+N₂)/(S₁+S₂) = ? /ha',F(10*(a+c),b+d),'D = ΣN/ΣS')])
 lab('discount','daily','Скидки и покупки|Shopping and discounts|Compras y descuentos|购物与折扣|買い物と割引|Einkauf und Rabatt|Achats et remises|Compras e descontos','Какова итоговая цена?|Final price?|¿Precio final?|最终价格？|最終価格は？|Endpreis?|Prix final ?|Preço final?',[
 lambda a,b,c,d:exercise(f'{a*100} → −{b*5}%',a*(100-5*b),'P × (1 − r)'),
 lambda a,b,c,d:exercise(f'{a*100} × {b} → −{c}%',a*b*(100-c),'nP × (1 − r)'),
 lambda a,b,c,d:exercise(f'{a*100} → −{b}% → −{c}%',F(a*(100-b)*(100-c),100),'P × (1 − r₁)(1 − r₂)')])
 lab('kitchen','daily','Кулинария · порции|Cooking · portions|Cocina · raciones|烹饪 · 份量|料理 · 分量|Kochen · Portionen|Cuisine · portions|Cozinha · porções','Сохраните пропорции рецепта.|Keep recipe proportions.|Mantén la proporción.|保持食谱比例。|レシピの比率を保ちます。|Rezept proportional anpassen.|Gardez les proportions.|Mantenha a proporção.',[
 lambda a,b,c,d:exercise(f'{a} × 1 = {a*b*10} g → {c} × 1 = ? g',b*c*10,'m₂ = m₁n₂/n₁'),
 lambda a,b,c,d:exercise(f'{a} × 1 = {b} L → {c} × 1 = ? mL',F(b*c*1000,a),'1 L = 1000 mL'),
 lambda a,b,c,d:exercise(f'A:B:C = {a}:{b}:{c} · Σ = {d*100} g → B = ? g',F(b*d*100,a+b+c),'B/Σ = b/(a+b+c)')])
 lab('economy','daily','Экономика · прибыль|Economics · profit|Economía · beneficio|经济 · 利润|経済 · 利益|Wirtschaft · Gewinn|Économie · profit|Economia · lucro','P — цена, Q — объём, C — общие затраты. Найдите прибыль.|P price, Q quantity, C total cost. Find profit.|P precio, Q cantidad, C coste total. Beneficio?|P 单价，Q 数量，C 总成本。求利润。|P 単価、Q 数量、C 総費用。利益は？|P Preis, Q Menge, C Gesamtkosten. Gewinn?|P prix, Q quantité, C coût total. Bénéfice ?|P preço, Q quantidade, C custo total. Lucro?',[
 lambda a,b,c,d:exercise(f'P = {a}, Q = {b}, C = {c}',a*b-c,'PQ − C'),
 lambda a,b,c,d:exercise(f'P = {a}, Q = {b}, C = {c}+{d}Q',a*b-c-d*b,'(P − v)Q − F'),
 lambda a,b,c,d:exercise(f'P = {a}, Q = {b}, C = {c} + Q²/{d}',a*b-c-F(b*b,d),'PQ − C(Q)')])
 lab('percent','daily','Финансовая грамотность · проценты|Financial literacy · percentages|Finanzas · porcentajes|财务 · 百分比|金融 · パーセント|Finanzen · Prozentrechnung|Finances · pourcentages|Finanças · porcentagens',fill,[
 lambda a,b,c,d:exercise(f'{a}% × {b*100} = ?',a*b,'r/100 × P'),
 lambda a,b,c,d:exercise(f'{a*100} → {a*(100+b)} · Δ = ? %',b,'100 × ΔP/P₀'),
 lambda a,b,c,d:exercise(f'{a*100} → +{b}% → −{c}% · Δ = ? %',F((100+b)*(100-c),100)-100,'100 × [(1+r)(1−s)−1]')])
 lab('running','games','Спорт · беговой темп|Running pace|Ritmo de carrera|跑步配速|ランニングペース|Lauftempo|Allure de course|Ritmo de corrida',fill,[
 lambda a,b,c,d:exercise(f'{a} km × {b} min/km → ? min',a*b,'t = d × pace'),
 lambda a,b,c,d:exercise(f'{a*2} km · {b*10} min → ? s/km',F(b*300,a),'pace = t/d'),
 lambda a,b,c,d:exercise(f'{a} km × {b} min/km + {c} km × {d} min/km → ? min/km',F(a*b+c*d,a+c),'Σt / Σd')])
 lab('photo','daily','Фотография · экспозиция|Photography · exposure|Fotografía · exposición|摄影 · 曝光|写真 · 露出|Fotografie · Belichtung|Photographie · exposition|Fotografia · exposição','Сохраните яркость при неизменной диафрагме.|Keep brightness constant at fixed aperture.|Mantén el brillo a apertura fija.|保持光圈和亮度不变。|絞りと明るさを一定に。|Gleiche Helligkeit bei fester Blende.|Même luminosité à ouverture fixe.|Mesmo brilho com abertura fixa.',[
 lambda a,b,c,d:exercise(f'ISO {a*100} · 1/{b*10} s → ISO ? · 1/{b*20} s',a*200,'ISO₁t₁ = ISO₂t₂'),
 lambda a,b,c,d:exercise(f'ISO {a*100} · 1/{b*25} s → ISO {c*100} · ? s',F(a,c*b*25),'t₂ = t₁ISO₁/ISO₂'),
 lambda a,b,c,d:exercise(f'ISO {a*100} · 1/{b*25} s → ISO ? · 1/{c*50} s',F(a*c*200,b),'ISO₂ = ISO₁t₁/t₂')])
 lab('audio','music','Цифровой звук · PCM|Digital audio · PCM|Audio digital · PCM|数字音频 · PCM|デジタル音声 · PCM|Digitalaudio · PCM|Audio numérique · PCM|Áudio digital · PCM','Размер PCM без заголовка в байтах?|Raw PCM size in bytes?|Tamaño PCM sin cabecera en bytes|裸 PCM 的字节数？|ヘッダーなし PCM のバイト数は？|PCM ohne Header in Bytes?|Taille du PCM brut en octets ?|Tamanho PCM sem cabeçalho em bytes?',[
 lambda a,b,c,d:exercise(f'{a} kHz · 8 bit · mono · {b} s',1000*a*b,'1 sample = 1 B'),
 lambda a,b,c,d:exercise(f'{a} kHz · 16 bit · stereo · {b} s',4000*a*b,'2 × 2 B'),
 lambda a,b,c,d:exercise(f'{a} kHz · 24 bit · stereo · {b} min {c} s',6000*a*(b*60+c),'3 × 2 B')])
 lab('maptime','geography','Часовые пояса|Time zones|Husos horarios|时区|時差|Zeitzonen|Fuseaux horaires|Fusos horários','Выберите местное время в пункте назначения.|Local time at destination?|Hora local de destino|目的地的当地时间？|到着地の現地時刻は？|Ortszeit am Ziel?|Heure locale à destination ?|Hora local no destino?',[
 lambda a,b,c,d:clock(a,b,0,c-6),
 lambda a,b,c,d:clock(a,b,c%21-10,d%21-10),
 lambda a,b,c,d:clock(a,b,c%21-10,d%10,30)])
 lab('scale','daily','Единицы измерения|Unit conversion|Conversión de unidades|单位换算|単位換算|Einheiten|Conversions|Conversão de unidades',fill,[
 lambda a,b,c,d:exercise(f'{a} m {b} cm → ? cm',a*100+b,'1 m = 100 cm'),
 lambda a,b,c,d:exercise(f'{a} m² {b} cm² → ? cm²',a*10000+b,'1 m² = 10000 cm²'),
 lambda a,b,c,d:exercise(f'{a} m³ {b} L {c} mL → ? mL',a*1000000+b*1000+c,'1 m³ = 1000 L')])
 lab('pixels','tech','Графика · размер растра|Graphics · bitmap size|Gráficos · mapa de bits|图形 · 位图大小|画像 · ラスター容量|Grafik · Rastergröße|Images · taille brute|Gráficos · tamanho do bitmap','Число байтов без заголовка, сжатия и отступов?|Bytes without headers, compression or padding?|Bytes sin cabecera, compresión ni relleno|无文件头、压缩或填充时的字节数？|ヘッダー・圧縮・余白なしのバイト数は？|Bytes ohne Header, Kompression oder Padding?|Octets sans en-tête, compression ni remplissage ?|Bytes sem cabeçalho, compressão ou preenchimento?',[
 lambda a,b,c,d:exercise(f'{a*10} × {b*10} px · 8 bit/px',a*b*100,'1 B/px'),
 lambda a,b,c,d:exercise(f'{a*20} × {b*10} px · RGB 24 bit/px',a*b*600,'3 B/px'),
 lambda a,b,c,d:exercise(f'{a*100} × {b*100} px · RGBA 16 bit/channel',a*b*80000,'4 × 16 / 8 = 8 B/px')])

def clock(a,b,x,y,extra=0):
 def fmt(n):return f'{n//60%24:02d}:{n%60:02d}'
 t=a*60+b
 v=t+(y-x)*60+extra
 suffix=':30' if extra else ''
 return f'{fmt(t)} UTC{x:+d} → UTC{y:+d}{suffix}',fmt(v),[fmt(v+i*60) for i in [-2,-1,1,2]],f'UTC {fmt(t-x*60)}'

