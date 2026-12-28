import json, random, re
from collections import Counter
languages='ru en es zh ja de fr pt'.split()
geo='Выберите страну|Choose the country|Elige el país|请选择国家|国を選択|Land auswählen|Choisissez le pays|Escolha o país'
author='Кто автор произведения?|Who is the author?|¿Quién es el autor?|作者是谁？|作者は誰ですか？|Wer hat das Werk geschrieben?|Qui a écrit cette œuvre ?|Quem escreveu esta obra?'
dev='Кто участвовал в разработке?|Who developed it?|¿Quién lo desarrolló?|谁参与了开发？|開発元は？|Wer war an der Entwicklung beteiligt?|Qui a participé au développement ?|Quem participou do desenvolvimento?'
specs={
'programs':('tech','Разработчики ПО|Software developers|Desarrolladores de software|软件开发者|ソフトウェア開発元|Softwareentwickler|Éditeurs de logiciels|Desenvolvedores de software',dev),
'books':('culture','Литература|Literature|Literatura|文学|文学|Literatur|Littérature|Literatura',author),
'games':('games','Разработчики видеоигр|Game developers|Desarrolladores de videojuegos|游戏开发商|ゲーム開発元|Spieleentwickler|Développeurs de jeux|Desenvolvedores de jogos',dev),
'battles':('history','Сражения и войны|Battles and wars|Batallas y guerras|战役与战争|戦いと戦争|Schlachten und Kriege|Batailles et guerres|Batalhas e guerras','Частью какого конфликта была эта битва или операция?|Which conflict included this battle or operation?|¿A qué conflicto pertenece la batalla u operación?|该战役属于哪场冲突？|この戦いはどの紛争の一部ですか？|Zu welchem Konflikt gehörte diese Schlacht oder Operation?|De quel conflit cet affrontement fait-il partie ?|De qual conflito fez parte esta batalha ou operação?'),
'species':('nature','Классификация организмов|Biological classification|Clasificación biológica|生物分类|生物の分類|Biologische Systematik|Classification du vivant|Classificação biológica','Укажите ближайший вышестоящий таксон|Select the immediate parent taxon|Elige el taxón superior inmediato|选择直接上级分类单元|直上の分類群は？|Direkt übergeordnetes Taxon wählen|Choisissez le taxon parent direct|Escolha o táxon superior imediato'),
'plays':('culture','Драматургия|Drama|Teatro|戏剧|戯曲|Dramatik|Théâtre|Teatro',author),
'poetry':('culture','Поэзия|Poetry|Poesía|诗歌|詩|Lyrik|Poésie|Poesia',author),
'constellations':('science','Звёзды и созвездия|Stars and constellations|Estrellas y constelaciones|恒星与星座|星と星座|Sterne und Sternbilder|Étoiles et constellations|Estrelas e constelações','В каком созвездии находится звезда?|Which constellation contains this star?|¿En qué constelación está la estrella?|这颗星属于哪个星座？|この星の星座は？|In welchem Sternbild liegt der Stern?|Dans quelle constellation se trouve cette étoile ?|A qual constelação pertence esta estrela?'),
'architecture':('culture','Архитектура|Architecture|Arquitectura|建筑|建築|Architektur|Architecture|Arquitetura','Кто из архитекторов работал над проектом?|Who designed this structure?|¿Quién diseñó esta estructura?|谁设计了这座建筑？|この建物の建築家は？|Wer entwarf das Bauwerk?|Qui a conçu cet édifice ?|Quem projetou esta estrutura?'),
'albums':('music','Музыкальные альбомы|Music albums|Álbumes|音乐专辑|アルバム|Musikalben|Albums|Álbuns','Кто записал альбом?|Who recorded the album?|¿Quién grabó el álbum?|谁录制了这张专辑？|アーティストは？|Wer nahm dieses Album auf?|Qui a enregistré cet album ?|Quem gravou o álbum?'),
}
places={
'islands':'Острова|Islands|Islas|岛屿|島|Inseln|Îles|Ilhas',
'lakes':'Озёра|Lakes|Lagos|湖泊|湖|Seen|Lacs|Lagos',
'mountains':'Горы|Mountains|Montañas|山脉|山岳|Berge|Montagnes|Montanhas',
'cities':'Города|Cities|Ciudades|城市|都市|Städte|Villes|Cidades',
'cities2':'Крупные города|Major cities|Grandes ciudades|主要城市|主要都市|Großstädte|Grandes villes|Grandes cidades',
'parks':'Национальные парки|National parks|Parques nacionales|国家公园|国立公園|Nationalparks|Parcs nationaux|Parques nacionais',
'rivers':'Реки|Rivers|Ríos|河流|河川|Flüsse|Fleuves|Rios',
'volcanoes':'Вулканы|Volcanoes|Volcanes|火山|火山|Vulkane|Volcans|Vulcões',
'museums':'Музеи|Museums|Museos|博物馆|博物館|Museen|Musées|Museus',
'football':'Футбольные клубы|Football clubs|Clubes de fútbol|足球俱乐部|サッカークラブ|Fußballvereine|Clubs de football|Clubes de futebol',
'bridges':'Мосты|Bridges|Puentes|桥梁|橋|Brücken|Ponts|Pontes',
'palaces':'Дворцы|Palaces|Palacios|宫殿|宮殿|Paläste|Palais|Palácios',
'cathedrals':'Соборы|Cathedrals|Catedrales|大教堂|大聖堂|Kathedralen|Cathédrales|Catedrais',
'train':'Вокзалы и станции|Railway stations|Estaciones|火车站|鉄道駅|Bahnhöfe|Gares|Estações ferroviárias',
'airports':'Аэропорты|Airports|Aeropuertos|机场|空港|Flughäfen|Aéroports|Aeroportos',
'airlines':'Авиакомпании|Airlines|Aerolíneas|航空公司|航空会社|Fluggesellschaften|Compagnies aériennes|Companhias aéreas',
'buildings':'Небоскрёбы|Skyscrapers|Rascacielos|摩天大楼|超高層ビル|Wolkenkratzer|Gratte-ciel|Arranha-céus',
'wonders':'Всемирное наследие|World Heritage|Patrimonio mundial|世界遗产|世界遺産|Welterbe|Patrimoine mondial|Patrimônio mundial',
}
places.update({
'landmarks':'Достопримечательности мира|World landmarks|Monumentos del mundo|世界名胜|世界の名所|Sehenswürdigkeiten|Sites remarquables|Monumentos do mundo',
'organizations':'Компании мира|World companies|Empresas del mundo|世界企业|世界の企業|Unternehmen der Welt|Entreprises du monde|Empresas do mundo',
'cinema':'Сериалы · страна производства|TV series · country of origin|Series · país de origen|电视剧 · 制作国|テレビ番組 · 制作国|Fernsehserien · Herkunft|Séries · pays de production|Séries · país de origem',
'musicbands':'Музыкальные группы · страны|Bands · countries|Grupos musicales · países|乐队 · 国家|バンド · 出身国|Bands · Länder|Groupes · pays|Bandas · países',
'universities':'Университеты мира|World universities|Universidades|大学|大学|Universitäten|Universités|Universidades'
})
places['mountains']='Горы и хребты|Mountains and ranges|Montañas y cordilleras|山与山脉|山と山脈|Berge und Gebirge|Montagnes et massifs|Montanhas e cordilheiras'
places['buildings']='Знаменитые здания|Notable buildings|Edificios|建筑物|建造物|Bauwerke|Bâtiments|Edifícios'
for key,title in places.items():
 specs[key]=('games' if key=='football' else 'geography',title,geo)
def facts(data,register,question):
 for key,(cat,title,prompt) in specs.items():
    p=data/(key+'.json')
    if key in ['wonders','castles','cathedrals']:continue
    files={'mountains':['mountains','mountainrange'],'landmarks':['wonders','castles','cathedrals'],'programs':['programs','computers','software','linux']}.get(key,[key])
    items=[x for f in files if (data/(f+'.json')).exists() for x in json.loads((data/(f+'.json')).read_text(encoding='utf8'))]
    if not items:continue
    if key=='musicbands':cat='music'
    if key=='cinema':cat='culture'
    counts=[Counter(x[l][0].casefold() for x in items) for l in languages]
    items=[x for x in items if all(counts[j][x[l][0].casefold()]==1 and x[l][0]!=x[l][1] and not re.search(r'^Q\d+$',x[l][1]) for j,l in enumerate(languages)) and x['en'][0] not in ('Torah','Bible','Quran')]
    rng=random.Random(key)
    rng.shuffle(items)
    rows=[[] for _ in languages]
    for j,l in enumerate(languages):
        pool=list(dict.fromkeys(x[l][1] for x in items))
        if len(pool)<5:break
        for item in items[:300]:
            name,answer=item[l]
            rows[j].append(question(prompt.split('|')[j]+'\n'+name,answer,pool,rng))
    if len(rows[-1])>=100 or (key=='programs' and len(rows[-1])):register(key,title,cat,'general',rows)

