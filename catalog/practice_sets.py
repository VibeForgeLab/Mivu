import random
from fractions import Fraction
from science_formulas import formulas as science_formulas

langs=['ru','en','es','zh','ja','de','fr','pt']
calculate=['Вычислите {0} при {1}.','Calculate {0} for {1}.','Calcula {0} para {1}.',
           '当 {1} 时，计算 {0}。','{1} のとき、{0} を計算してください。',
           'Berechne {0} für {1}.','Calcule {0} pour {1}.','Calcule {0} para {1}.']
si=['Используйте единицы СИ. ','Use SI units. ','Usa unidades SI. ','使用国际单位制。','SI 単位を使います。','Verwende SI-Einheiten. ','Utilisez les unités SI. ','Use unidades SI. ']
topics=[
 ('fractions',['Дроби','Fractions','Fracciones','分数','分数','Brüche','Fractions','Frações'],
  [['a+b','a-b','a*b'],['a/b+c/b','a/b-c/d','a/b*c/d'],['(a/b+c/d)/(e/f)','(a/b)/(c/d)','a/b+c/d+e/f']]),
 ('algebra',['Алгебра','Algebra','Álgebra','代数','代数','Algebra','Algèbre','Álgebra'],
  [['a*x+b','a*x-b','a+b*x'],['a*x*x+b*x+c','(a*x+b)*(x+c)','a*x*x-b*x+c'],['a*x*x*x+b*x*x+c*x+d','(a*x+b)*(c*x+d)','a*x*x*x-b*x+c']]),
 ('geometry',['Геометрия','Geometry','Geometría','几何','幾何','Geometrie','Géométrie','Geometria'],
  [['a*b','a*b/2','2*(a+b)'],['a*a+b*b','a*b*c','(a+b)*c/2'],['a*b*c/3','a*b*c/2','(a*a-b*b)*c']]),
 ('statistics',['Статистика','Statistics','Estadística','统计学','統計','Statistik','Statistiques','Estatística'],
  [['(a+b+c)/3','(a+b+c+d)/4','(a+b)/2'],['(a*b+c*d)/(b+d)','(a+b+c+d+e)/5','(a-b)*(a-b)'],['(a*a+b*b+c*c)/3-((a+b+c)/3)**2','(a*b+c*d+e*f)/(b+d+f)','(a+b+c+d)/4']]),
 ('probability',['Вероятность','Probability','Probabilidad','概率','確率','Wahrscheinlichkeit','Probabilités','Probabilidade'],
  [['a/b','1-a/b','(a+b)/c'],['a/b*c/d','1-(1-a/b)*(1-c/d)','a/b+c/d-a*c/(b*d)'],['a/b*c/d*e/f','1-(1-a/b)**2','(a/b)**2*(1-a/b)']]),
 ('motion',['Механика','Mechanics','Mecánica','力学','力学','Mechanik','Mécanique','Mecânica'],
  [['a*b','a/b','a*b*c'],['a*b*b/2','a*b+c*d','a*b/(c*d)'],['a*b*b/2+c*d','a*a/(2*b)','a*b*c/(2*d)']]),
 ('electricity',['Электричество','Electricity','Electricidad','电学','電気','Elektrizität','Électricité','Eletricidade'],
  [['a*b','a/b','a*b*c'],['a*a*b','a*a/b','a*b/c'],['a*b*c/d','a*a*b/c','a*b*c+a*b*d']]),
 ('thermal',['Теплота','Heat','Calor','热学','熱','Wärmelehre','Chaleur','Calor'],
  [['a+b','a-b','a*b'],['a*b*c','a*b*(c-d)','a*b/c'],['a*b*(c-d)+e','a*b/(c-d)','a*b*c/d']]),
 ('chemistry',['Химические расчёты','Chemical calculations','Cálculos químicos','化学计算','化学計算','Chemische Berechnungen','Calculs chimiques','Cálculos químicos'],
  [['a/b','a*b','a/b*100'],['a/b*c','a*b/(c+d)','a*b/c'],['a*b/(c*d)*100','a/b*c/d','a*b+c*d']]),
 ('half-life',['Период полураспада','Half-life','Semivida','半衰期','半減期','Halbwertszeit','Demi-vie','Meia-vida'],
  [['a/2','a/4','a/8'],['a/2**b','a/2**(b+1)','a/2**(b+2)'],['a*2**b','a/2**(b*c)','a*2**(b-c)']]),
 ('optics',['Геометрическая оптика','Geometrical optics','Óptica geométrica','几何光学','幾何光学','Geometrische Optik','Optique géométrique','Óptica geométrica'],
  [['a/b','a*b','a/b*c'],['a*b/(a+b)','a/b*c','a*b/(c*d)'],['1/(1/a-1/b)','a*b/(b-a)','a*b/(a+b)']]),
 ('calculus',['Математический анализ','Calculus','Cálculo','微积分','微積分','Analysis','Analyse','Cálculo'],
  [['a+b*x','2*a*x+b','3*a*x*x'],['4*a*x**3+2*b*x','3*a*x*x+b','5*a*x**4'],['a*(x**3-y**3)/3','b*(x*x-y*y)/2','a*(x**4-y**4)/4']]),
 ('number-theory',['Теория чисел','Number theory','Teoría de números','数论','整数論','Zahlentheorie','Théorie des nombres','Teoria dos números'],
  [['a%b','a//b','a+b'],['(a*b)%c','(a+b)%c','(a*a+b)%c'],['(a**3+b**3)%c','(a*b+c*d)%e','(a**4+b**2)%c']]),
 ('rhythm',['Музыкальные длительности','Note durations','Duraciones musicales','音符时值','音符の長さ','Notenwerte','Durées des notes','Durações musicais'],
  [['a/2','a/4','a/8'],['a*3/4','a*3/8','a/2+a/4'],['a*7/8','a*15/16','a*(3/8+1/16)']])
]
def extend(sets):
    for key,titles,levels in topics:
        if key=="rhythm":continue
        for lev,formulas in zip(['easy','medium','hard'],levels):
            if key in science_formulas:
                formulas=science_formulas[key][['easy','medium','hard'].index(lev)]
            tasks=[];seen=set();rng=random.Random(key+lev)
            for attempt in range(5000):
                formula=formulas[attempt%len(formulas)]
                result=''
                if isinstance(formula,tuple):result,formula=formula
                if result:
                    import re
                    variables=sorted(set(re.findall(r'[A-Za-z][A-Za-z0-9]*',formula)))
                else:
                    variables=sorted(set(c for c in formula if c in 'abcdefx y'.replace(' ','')))
                vals={v:Fraction(rng.randint(1,90 if len(variables)==1 else 20)) for v in variables}
                if result and 'k' in vals:vals['k']=Fraction(rng.randint(1,8))
                if result and 'N0' in vals:vals['N0']=Fraction(rng.randint(2,90)*256)
                if key=='half-life' and 'T' in vals and 't' in vals:vals['t']=vals['T']*rng.randint(1,8)
                if result and 'f' in vals and ('a' in vals or 'b' in vals):
                    vals['a' if 'a' in vals else 'b']+=vals['f']
                if result and 'G' in vals:vals['G']=Fraction(6674,10**14)
                if result and 'R' in vals and key in ('thermal','chemistry'):
                    vals['R']=Fraction(8314,1000)
                if result and 'c' in vals and key=='optics':vals['c']=Fraction(300000000)
                if key=='optics' and lev=='easy' and 'n' in vals:vals['n']=1+Fraction(rng.randrange(1,151),100)
                if result and 'c' in vals and key=='thermal':vals['c']=Fraction(4200)
                
                if key=='probability':
                    if 'a' in vals and 'b' in vals: vals['b']+=vals['a']
                    if 'c' in vals and 'd' in vals: vals['d']+=vals['c']
                if key=='optics' and 'a' in vals and 'b' in vals:
                    vals['b']+=vals['a']+1
                try:
                    value=eval(formula,{'__builtins__':{}},vals)
                    value=Fraction(str(value))
                except (ZeroDivisionError,ValueError,TypeError):continue
                if key=='probability' and not 0<=value<=1:continue
                if key=='chemistry' and result=='w' and value>100:continue
                given=', '.join(f'{v}={vals[v]}' for v in variables)
                if (formula,given) in seen:continue
                seen.add((formula,given))
                answer=str(value)
                unit=Fraction(1,value.denominator)
                wrong=[str(value+unit*j) for j in rng.sample([k for k in range(-6,7) if k and (key!='probability' or 0<=value+k*unit<=1)],3)] if key!='probability' else [str(value+(1-value)*k/5) if value!=1 else str(Fraction(k,5)) for k in (1,2,3)]
                choices=[answer]+wrong;rng.shuffle(choices)
                display=formula.replace('**','^').replace('*','·')
                if key=='number-theory':display=display.replace('//',' div ').replace('%',' mod ')
                if result: display=result+' = '+display
                tasks.append((display,given,choices,choices.index(answer)))
                if len(tasks)==100:break
            rows=[[] for _ in langs]
            for formula,given,choices,correct in tasks:
                for l in range(8):
                    rows[l].append(dict(Text=(si[l] if key in science_formulas else '')+calculate[l].format(formula,given),Options=choices,CorrectIndex=correct))
            sets.append(dict(Id=key+'-'+lev,Titles=titles,Category='music' if key=='rhythm' else 'science',Level=lev,Questions=rows))
