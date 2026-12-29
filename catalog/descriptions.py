"""Localized short descriptions with an example from the selected level."""
import json,gzip,re
from pathlib import Path
def describe(item,rows):
    key=item['Id']
    def build(i,q):
        def t(s):return s.split('|')[i]
        if key.startswith('vocab-'):
            return t('Подберите слово к картинке. В наборе|Match pictures to words including|Relaciona dibujos con palabras como|看图选词，例如|絵に合う単語を選択。例|Wörter zu Bildern finden, etwa|Associez images et mots, par exemple|Associe imagens e palavras como')+' · '+', '.join(x['Options'][x['CorrectIndex']] for x in rows[i][:3])
        if key=='flags':
            return t('Узнайте страну по цветам и символам её флага.|Identify countries by flag colors and symbols.|Identifica países por los colores y símbolos de sus banderas.|根据国旗的颜色和图案辨认国家。|国旗の色や模様から国名を当てます。|Erkenne Länder an Farben und Symbolen der Flagge.|Reconnaissez les pays aux couleurs et symboles de leur drapeau.|Identifique países pelas cores e símbolos da bandeira.')
        text=' '.join(q['Text'].split())
        if key.split('-')[0] in ('worldhistory','historicalevents','booksdates','historicart','chemicals','discovery','missions'):
            return text+' · '+' / '.join(q['Options'][:2])
        if key in 'islands lakes mountains cities cities2 parks rivers volcanoes museums football palaces airports airlines buildings landmarks organizations cinema musicbands'.split():
            return t('Определите страну по названию|Match each name to its country|Relaciona cada nombre con su país|根据名称选择国家|名前から国を選択|Namen den Ländern zuordnen|Associez chaque nom à son pays|Associe cada nome ao país')+' · '+', '.join(x['Text'].splitlines()[-1] for x in rows[i][:2])
        if key.startswith(('python-','csharp-','js-','sql-')):
            head=t('Предскажите результат выполнения кода|Predict the output of the code|Predice el resultado del código|预测代码的输出|コードの出力を予測|Bestimme die Ausgabe des Codes|Prévoyez le résultat du code|Preveja o resultado do código')
            text=' '.join(q['Text'].splitlines()[1:]) or text
        elif key.startswith(('linux-terminal-','permissions-','paths-')):
            head=t('Практика в терминале|Terminal practice|Práctica de terminal|终端练习|ターミナル演習|Terminalübungen|Exercices de terminal|Prática no terminal')
        elif key.startswith(('fractions-','algebra-','geometry-','statistics-','probability-','motion-','electricity-','thermal-','chemistry-','half-life-','optics-','calculus-','number-theory-','math-','trig-')):
            head=t('Расчёты по формулам|Formula practice|Cálculos con fórmulas|公式计算|式を使った計算|Rechnen mit Formeln|Calculs avec des formules|Cálculos com fórmulas')
        else:
            head=t('Пример задания|Sample task|Ejemplo de ejercicio|例题|出題例|Beispielaufgabe|Exemple de question|Exemplo de questão')
        groups=[
          ('composers paintings books films albums games programming-languages','Свяжите работы с их создателями|Match works to their creators|Relaciona obras y creadores|将作品与创作者配对|作品と作者の組み合わせ|Werke und ihre Urheber|Associez les œuvres à leurs créateurs|Associe obras e criadores'),
          ('borders capitals currencies','Проверьте знание стран мира|Test your knowledge of countries|Repasa los países del mundo|世界各国知识|世界の国々の知識|Länderwissen testen|Testez vos connaissances sur les pays|Teste seus conhecimentos sobre países'),
          ('solfege chords rhythm tempo','Разберите ноты и длительности|Practice pitch and timing|Practica notas y duraciones|音高与时值练习|音高と長さの練習|Tonhöhe und Dauer üben|Travaillez les notes et les durées|Pratique notas e durações'),
          ('nuclear waves photons space maps density economy percent running audio scale pixels','Найдите неизвестную величину по данным задачи|Calculate the missing quantity|Calcula la magnitud desconocida|根据已知条件求未知量|条件から未知の値を求める|Berechne die fehlende Größe|Calculez la grandeur inconnue|Calcule a grandeza desconhecida'),
          ('logic stack sorting','Проследите порядок операций|Trace the steps in order|Sigue el orden de las operaciones|按顺序跟踪操作|操作を順に追う|Verfolge die einzelnen Schritte|Suivez les opérations dans l’ordre|Siga a sequência de operações'),
          ('systems rgb','Сопоставьте разные записи одного значения|Match equivalent representations|Relaciona representaciones equivalentes|匹配等价表示|同じ値の異なる表記を選択|Gleiche Werte anders darstellen|Associez les écritures équivalentes|Associe representações equivalentes')]
        for ids,desc in groups:
            if key in ids.split() or key.split('-')[0] in ids.split():head=t(desc)
        return head+' · '+(text if len(text)<108 else text[:104]+'…')
    return [build(i,qs[0]) for i,qs in enumerate(rows)]
if __name__=='__main__':
    a=Path(__file__).resolve().parents[1]/'src/Assets'
    p=a/'catalog-index.json.gz'
    obj=json.loads(gzip.decompress(p.read_bytes()))
    for item in obj['Sets']:
        item['Descriptions']=describe(item,json.loads(gzip.decompress((a/'catalog-sets'/(item['Id']+'.gz')).read_bytes())))
    p.write_bytes(gzip.compress(json.dumps(obj,ensure_ascii=False,separators=(',',':')).encode(),mtime=0))
