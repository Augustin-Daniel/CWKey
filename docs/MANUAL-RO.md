# CWKey — Manual de utilizare

**Decodor, skimmer și keyer CW pentru SunSDR (TCI), SunSDR MB1, FlexRadio (SmartSDR), Icom IC-7610 / IC-7760 (USB) și Hermes Lite 2 / ANAN / Red Pitaya (Thetis, TCI)**

Versiunea 1.1.2 · Dezvoltat de IZ0JNY cu IC8TEM · Decodare DeepCW de e04 · Versiunea în limba română și suportul Hermes Lite 2 / Thetis: YO7SY cu Claude (Anthropic) · Licență GNU GPL 3.0 · <https://www.iz0jny.it/cwkey/> · <https://github.com/IZ0JNY/CWKey>

![CWKey în modul Decodare](manual/en/v07-decode.png)

*Capturile de ecran din acest manual sunt din interfața în limba engleză: butoanele și setările se află în aceleași locuri și în versiunea în română.*

<div class="toc" markdown="1">

**Cuprins**

**Partea 1 — Primii pași**

1. Ce este CWKey și ce e nou în 1.1.2
2. Instalare
3. Prima pornire: bun venit, limbă, contribuție
4. Conectarea unui SunSDR cu ExpertSDR3 (TCI)
5. Conectarea unui SunSDR MB1 (TCI + CAT pentru amplificatorul SPE)
6. Conectarea unui FlexRadio (SmartSDR)
7. Conectarea unui Icom IC-7610 sau IC-7760 (USB)
8. Conectarea unui Hermes Lite 2, ANAN sau Red Pitaya cu Thetis (TCI)
9. Fereastra CWKey dintr-o privire

**Partea 2 — Moduri de lucru**

10. Modul Decodare: asculți și decodezi o stație
11. Modul Skimmer: toată banda dintr-o privire
12. Modul Pile Up: lucrezi un DX în split
13. Modul Contest: Enter, macro-uri de concurs și numere de ordine
14. DX Alert: afli când apare un DX
15. Emisie și macro-uri
16. Log QSO, Log4OM și DX cluster

**Partea 3 — Setările, stație cu stație**

17. Setări pentru SunSDR cu ExpertSDR3 (TCI)
18. Setări pentru SunSDR MB1
19. Setări pentru FlexRadio (SmartSDR)
20. Setări pentru Icom IC-7610 / IC-7760

**Partea 4 — Mai mult**

21. Fereastra transparentă, culoarea fundalului și zoom-ul
22. Scurtături și mouse
23. Probleme frecvente
24. Raportarea unei probleme și trimiterea fișierului jurnal
25. Contribuție voluntară

</div>

<div class="pb"></div>

# Partea 1 — Primii pași

## 1. Ce este CWKey și ce e nou în 1.1.2

CWKey este un program CW ușor. De la versiunea 0.8 este **un singur program pentru mai multe tipuri de stații**:

- stațiile **SunSDR** (SunSDR2 DX, PRO, QRP) cu **ExpertSDR3**, legate prin **TCI**;
- **SunSDR MB1**, legat prin TCI ca celelalte SunSDR, plus un **port CAT Kenwood** pe un port serial pentru amplificator (de exemplu **SPE Expert 1K / 1.5K**);
- **FlexRadio seriile 6000 și 8000** (FLEX-6400, 6500, 6600, 6700, FLEX-8400, 8600 și Aurora) cu **SmartSDR v3 sau v4**, legate prin rețea cu **API-ul SmartSDR**;
- **Icom IC-7610** și **IC-7760**, legate cu **două cabluri USB**: **CI-V** pentru frecvență, mod și macro-uri și mufa **IQ** (USB 3.0) pentru decodare și skimmer;
- de la 1.0.1, **Hermes Lite 2**, **ANAN** și **Red Pitaya** cu **Thetis**, legate prin **TCI** (capitolul 8), precum și alte programe cu server TCI (deskHPSDR, piHPSDR, Quisk…).

Până la 0.6.5, MB1 avea un program separat (CWKeyMB1). Acum alegi doar stația în fereastra de bun venit sau în **⚙ › Conexiune**.

Fără cabluri audio, plăci de sunet virtuale sau programe intermediare. Într-o singură fereastră, care poate sta transparentă peste panorama stației, ai:

- **decodarea** semnalului pe care îl asculți, cu rețeaua neurală **DeepCW** sau cu decodorul clasic;
- o **cascadă orizontală** cu literele sub semne și indicativele lângă semnale;
- **skimmer-ul**, care decodează împreună toate semnalele CW din banda vizibilă (48, 96 sau 192 kHz);
- **keyer-ul** cu 16 macro-uri normale și 16 macro-uri de concurs;
- trei moduri de lucru care se pornesc cu un singur buton: **Pile Up**, **Contest** și **DX Alert**;
- **spoturi** cu indicativele și cu „599”-urile direct pe panorama ExpertSDR3, SmartSDR sau Thetis (cu stațiile Icom spoturile rămân doar în CWKey);
- **Log QSO** către Log4OM și într-un fișier ADIF.

CWKey **nu îți schimbă niciodată singur frecvența de recepție**: stația se mută doar când îi ceri (clic pe cascadă sau în skimmer, XIT, AFC).

### Ce e nou în 1.1.2

- **Limba română**, a șaptea limbă a interfeței, cu acest manual în română (CWKey-Manual-Romana.pdf) și româna în installerul Windows. Româna vine acum dintr-un **fișier de limbă** separat (`Lang/ro.txt`): la o versiune nouă a programului, textele noi apar în engleză până sunt traduse în fișier, iar restul rămâne în română.
- **Hermes Lite 2, ANAN și Red Pitaya** prin serverul TCI din **Thetis** (Thetis 2.10.3.13 sau mai nou), plus **alte programe cu server TCI** (deskHPSDR, piHPSDR, Quisk…): capitolul 8.
- Legătură TCI mai tolerantă: pornește și fără „ready”, citește audio int16/stereo, folosește VFO A drept centru IQ dacă serverul nu trimite DDS și scrie în jurnal dacă sosesc audio și IQ.
- Probat pe un Hermes Lite 2 cu Thetis: conectare, decodare, skimmer și emisie.
- Realizat de YO7SY cu Claude (Anthropic), pornind de la CWKey 1.1 al lui IZ0JNY.

### Ce e nou în 1.1

- **Mac**: CWKey nu se mai închide la pornire pe Mac-urile Apple Silicon cu macOS 27. Ferestrele (⚙ Setări, ©, DX Alert, QSO) se deschid în față chiar și cu 📌 pornit, iar bara de meniu arată din nou numele „CWKey”.
- **SunSDR**: receptorul din ⚙ e numerotat 1 sau 2, ca în ExpertSDR3 (înainte era 0 sau 1). Receptorul ales deja rămâne același.
- **SunSDR MB1**: cu „Trimitere automată”, portul CAT trimite continuu frecvența de emisie (VFO B cu split sau XIT), la fiecare jumătate de secundă și imediat la fiecare schimbare, cum așteaptă amplificatorul.
- **Licențe**: THIRD-PARTY-NOTICES.txt conține acum textele complete ale licențelor componentelor incluse, printre care licența MIT a DeepCW (e04).

### Ce e nou în 1.0

| Noutate | Unde | Capitol |
|---|---|---|
| **Șase limbi**: italiană, engleză, spaniolă, franceză, rusă și germană, alese singure după limba sistemului (de la 1.0.1 și româna) | ⚙ › Stația › Limba | 3, 17–20 |
| **LED-ul „Conectat”** și **modelul stației** (SunSDR2 DX, SunSDR MB1, FLEX-8600, IC-7610, IC-7760…) sub Conectează / Deconectează | stânga sus | 9 |
| **SunSDR**: căsuța „Permite CWKey să mute centrul panoramei”: tragerea benzii skimmer-ului mută centrul ExpertSDR3, VFO-ul nu se schimbă | ⚙ › Skimmer și spoturi | 17–20 |
| **IC-7610**: portul COM e găsit imediat, și la stațiile care pierdeau răspunsuri | ⚙ › Conexiune | 7 |
| **Susținătorii** și în fereastra de bun venit; lista se actualizează singură de pe GitHub, fără versiune nouă | fereastra de bun venit, © | 3, 25 |

### Ce e nou în 0.9 și 0.9.1

| Noutate | Unde | Capitol |
|---|---|---|
| **Butonul 599**: pornește sau oprește săgețile ultimului și penultimului 599, spoturile 599 și analiza 599 | rândul de sub cascadă, lângă Contest | 12 |
| **Icom**: cu banda **Sub** selectată pe stație, linia verde rămâne pe Main, iar cea roșie urmărește Sub | banda de deasupra cascadei | 7 |
| **Icom**: skimmer-ul nu se mai golește când muți VFO-ul; panorama stă pe loc cât VFO-ul rămâne în ea | Skimmer | 7 |
| **Icom**: în split, linia roșie **B TX** stă pe frecvența de emisie citită de la stație | banda de deasupra cascadei | 7 |
| **IC-7760**: găsit chiar dacă pe același port COM răspunde altă adresă CI-V | ⚙ › Conexiune | 7 |
| **Skimmer**: ascunde rândurile de zgomot citite ca litere la întâmplare (multe `*`, doar E I T S H) | Skimmer | 17–20 |
| **Jurnal**: câte un fișier la fiecare pornire, cu indicativul, stația, data și ora în nume | ⚙ › Log și actualizări | 24 |
| **Susținători**: lista celor care au contribuit, în credite și în fereastra de contribuție | © | 25 |

### Ce e nou în 0.8

| Noutate | Unde | Capitol |
|---|---|---|
| **Icom IC-7610** și **IC-7760**: decodare, skimmer și macro-uri cu două cabluri USB, fără HDSDR și fără cabluri audio | ⚙ › Conexiune › Tipul stației | 7 |
| CWKey găsește singur portul COM și recunoaște modelul după adresa CI-V (98h IC-7610, B2h IC-7760) | ⚙ › Conexiune › Port USB: Automat | 7 |
| **Flex: doi operatori pe aceeași stație**, fiecare cu propriul CWKey și canal DAX IQ, fără să se deranjeze | ⚙ › Conexiune › Canal DAX | 6 |
| **Flex: Pile Up deschide VFO B** în SmartSDR (slice de emisie cu 1 kHz mai sus) și îl închide când îl oprești | butonul Pile Up | 6, 12 |
| **Flex: XIT și split cu un slice B de emisie adevărat**, ca butonul SPLIT din SmartSDR | butonul XIT, Pile Up | 6, 10 |

### Ce era nou în 0.7

| Noutate | Unde | Capitol |
|---|---|---|
| Un singur program pentru SunSDR, MB1 și Flex | ⚙ › Conexiune › Tipul stației | 4, 5, 6 |
| Fereastra de bun venit cu indicativul și stația | la prima pornire sau ⚙ › Log și actualizări | 3 |
| Limbă automată, italiană sau engleză | ⚙ › Stația | 17–20 |
| Butoanele **DX Alert**, **Pile Up** și **Contest** în rândul de sub cascadă | rândul de sub cascadă | 12, 13, 14 |
| **Pile Up** se pornește doar de mână și e roșu | butonul Pile Up | 12 |
| **DX Alert**: indicativul DX-ului clipește când e decodat | butonul DX Alert | 14 |
| **Macro-uri de concurs** separate, în fila ⚙ › Contest | ⚙ › Contest | 13, 17–20 |
| Butoanele **Salvează** și **Anulează** în fila Macro | fila Macro | 15 |
| Butoanele **48 / 96 / 192 kHz** direct în skimmer | bara skimmer-ului | 11 |
| Săgețile **⌃ ⌄** la XIT și WPM | sus (XIT) și jos (WPM) | 10, 15 |
| Eticheta XIT nu se mai mișcă | sus | 10 |
| Alegerea **culorii fundalului**, implicit negru | ⚙ › Afișare | 17–20, 21 |
| Culorile alese în ⚙ se văd imediat | ⚙ › Afișare | 17–20 |
| Liniile de zgomot și balizele ascunse în skimmer | automat | 11 |
| Cascadă și panoramă mai curate (doar grafică) | automat | 10, 11 |
| Fereastra de contribuție voluntară | după o vreme de folosire sau ⚙ › Log și actualizări | 25 |

### Cum decodează DeepCW

![Cum lucrează DeepCW](manual/en/ill-deepcw.png)

DeepCW (de e04) nu măsoară lungimea punctelor și liniilor ca decodoarele clasice: transformă audio-ul într-o imagine (spectrogramă), iar o rețea neurală o „citește”. De aceea greșește mult mai rar la zgomot, QSB, manipulare manuală neregulată și stații apropiate. Prețul este o întârziere de circa **2 secunde**: ultimele litere apar întâi gri și devin albe când sunt sigure. Dacă preferi un răspuns imediat, treci pe motorul **clasic** în ⚙ › Decodare.

## 2. Instalare

Versiunea în limba română (cu Hermes Lite 2 / Thetis) se descarcă de pe pagina **Releases** a proiectului YO7SY: <https://github.com/Augustin-Daniel/CWKey/releases>. Versiunea originală a lui IZ0JNY (fără română) e la <https://github.com/IZ0JNY/CWKey/releases/latest>.

| Sistem | Fișierul de descărcat |
|---|---|
| Windows 10 și 11 (64 de biți) | **CWKey-…-Setup.exe** |
| Linux (x86_64) | **CWKey-…-x86_64.AppImage** |
| Mac cu cip Apple (M1, M2, M3, M4) | **CWKey-…-macOS-AppleSilicon.zip** |
| Mac cu procesor Intel | **CWKey-…-macOS-Intel.zip** |
| Manual | **CWKey-Manual-Romana.pdf** (română), **CWKey-Manual.pdf** (engleză), **CWKey-Manuale.pdf** (italiană), **CWKey-Manual-ES.pdf** (spaniolă), **CWKey-Manual-FR.pdf** (franceză), **CWKey-Manual-DE.pdf** (germană), **CWKey-Manual-RU.pdf** (rusă) |

Baza de indicative (**MASTER.SCP**) și lista de prefixe (**cty.dat**) sunt deja în program: nu mai trebuie descărcat nimic.

### Windows 10 și 11

1. Descarcă **CWKey-…-Setup.exe** și dă dublu-clic pe el.
2. Installerul întreabă limba (italiană, engleză sau **română**). Cu limba „Automat”, CWKey o folosește pe cea aleasă aici.
3. Urmează pașii: installerul creează iconița din meniul Start și, dacă vrei, una pe desktop, și instalează și acest manual.
4. Programul nu are semnătură digitală, așa că Windows SmartScreen poate spune „Windows a protejat computerul”. Apasă **Mai multe informații** și apoi **Executare oricum**.

**Dacă aveai CWKey 0.6 sau SunKey**: installerul îl înlocuiește. Setările, macro-urile și logul ADIF rămân cum erau și le regăsești la prima pornire.

**Dacă aveai CWKeyMB1** (programul separat pentru MB1, până la 0.6.5): la prima pornire CWKey preia singur setările și macro-urile lui, cu stația deja setată pe **SunSDR MB1** și portul CAT pornit. După ce verifici că totul merge, poți dezinstala CWKeyMB1.

### Linux

1. Descarcă **CWKey-…-x86_64.AppImage**.
2. Fă-l executabil: clic dreapta › Proprietăți › Permisiuni › „Permite executarea”, sau într-un terminal `chmod +x CWKey-*-x86_64.AppImage`.
3. Dă dublu-clic pe el.

### macOS

1. Descarcă arhiva potrivită pentru Mac-ul tău. Dacă nu ești sigur: meniul Apple › **Despre acest Mac**, la „Cip” (Apple M…) sau „Procesor” (Intel).
2. Dezarhiveaz-o și trage **CWKey** în folderul **Aplicații**.
3. Aplicația nu e semnată de Apple, așa că prima dată macOS poate spune că e „deteriorată”. Nu este: e carantina macOS. Deschide **Terminal** (Aplicații › Utilitare › Terminal), scrie această comandă și apasă Return:
    `xattr -cr /Applications/CWKey.app`
4. Pornește CWKey. Dacă tot apare un avertisment, mergi în **Setări sistem › Confidențialitate și securitate** și apasă jos **Deschide oricum**.

ExpertSDR3, SmartSDR și Thetis rulează pe Windows. Pe Linux și macOS, CWKey se conectează prin rețea: la PC-ul cu Windows pe care rulează ExpertSDR3 (capitolul 4) sau Thetis (capitolul 8), ori direct la FlexRadio (capitolul 6).

## 3. Prima pornire: bun venit, limbă, contribuție

### Fereastra de bun venit

![Fereastra de bun venit](manual/en/v07-firstrun.png)

Prima dată când deschizi CWKey apare fereastra **Bun venit în CWKey**. Cere doar două lucruri:

1. **Indicativul tău**. În timp ce scrii, dedesubt apar țara și **zonele CQ și ITU**, recunoscute după prefix: nu trebuie să le scrii tu.
2. **Stația ta**: alege **SunSDR cu ExpertSDR3 (TCI)**, **SunSDR MB1**, **FlexRadio (SmartSDR)**, **Icom IC-7610 / IC-7760 (USB)**, **Hermes Lite 2 / ANAN / Red Pitaya (Thetis, TCI)** sau **Alt program cu server TCI**. Două rânduri dedesubt spun ce ai de făcut pe stație și apare câmpul de care ai nevoie:
    - SunSDR și MB1: **portul TCI** (implicit **40001**, trebuie să fie același ca în ExpertSDR3);
    - MB1: portul TCI ca mai sus; în plus, CWKey pornește portul CAT pentru amplificator pe **COM1 la 4800 baud** (portul și viteza se schimbă în ⚙ › Conexiune);
    - Flex: nimic de scris, CWKey găsește singur stația în rețea (portul 4992);
    - Icom: nimic de scris, CWKey găsește singur portul COM al cablului USB (capitolul 7);
    - Hermes Lite 2 / Thetis și alte programe TCI: **portul TCI**, care trece singur pe **50001** (capitolul 8).
3. Apasă **Începe**.

Jos în fereastră găsești numele **susținătorilor** care sprijină CWKey.

Tot ce alegi aici poți schimba mai târziu cu butonul **⚙**. Ca să revezi fereastra: **⚙ › Log și actualizări › Configurarea de la prima pornire…**

### Limba

CWKey vorbește **italiană, engleză, spaniolă, franceză, rusă, germană și română**. În **⚙ › Stația › Limba** alegi:

- **Automat**: limba aleasă în installer; dacă nu există, limba Windows-ului sau a sistemului (engleză, dacă nu e una dintre cele șapte).
- **Italiano**, **English**, **Español**, **Français**, **Русский**, **Deutsch** sau **Română**: mereu acea limbă.

Manualul există în aceleași șapte limbi.

Noua limbă se aplică **de la următoarea pornire** a CWKey.

### Fereastra de contribuție

![Fereastra de contribuție](manual/en/v07-support.png)

CWKey este gratuit. După ce l-ai folosit o vreme (de peste 5 ori butonul Contest sau o lună), fereastra de **contribuție voluntară** apare o dată: dacă îți place CWKey, poți trimite o mică contribuție cu butonul **Contribuie cu PayPal (cât dorești)** sau doar o închizi. Cu **Nu mai arăta** nu mai revine. Nu blochează nimic și tot programul merge oricum. Se poate redeschide din **⚙ › Log și actualizări › Fereastra de contribuție…** (capitolul 25). Contribuția ajunge la autorul original, IZ0JNY.

## 4. Conectarea unui SunSDR cu ExpertSDR3 (TCI)

![Conexiunile cu un SunSDR](manual/en/ill-schema.png)

- **ExpertSDR3 ↔ CWKey (TCI, portul 40001)**: singura legătură de care ai cu adevărat nevoie. Aduce audio-ul de recepție, fluxul IQ pentru skimmer, frecvența, modul și pitch-ul. În sens invers, CWKey trimite CW-ul de transmis, split-ul (XIT) și spoturile de desenat pe panoramă.
- **CWKey → Log4OM (UDP 2237)**: opțional. Indicativul cu care lucrezi și QSO-urile înregistrate.
- **Log4OM → CWKey (telnet 7373)**: opțional. Spoturile din DX cluster pe cascadă.
- **CWKey → alte programe (telnet localhost:7300)**: opțional. CWKey funcționează ca un mic DX cluster cu stațiile din skimmer.

### Pasul 1 — Pornește TCI în ExpertSDR3

1. În ExpertSDR3 deschide **Options › TCI**.
2. Bifează **Enable**. Portul implicit este **40001**: lasă-l așa sau notează-l pe cel afișat.
3. Dacă CWKey rulează pe alt calculator, notează adresa IP a PC-ului cu ExpertSDR3 (de exemplu `192.168.1.20`).

### Pasul 2 — Pune stația pe CW

Alege modul **CW** (CWU sau CWL) și un filtru CW obișnuit. CWKey citește singur frecvența, modul și **pitch-ul**; pitch-ul vine din centrul filtrului de recepție.

### Pasul 3 — Alege stația în CWKey

În fereastra de bun venit (sau în **⚙ › Conexiune**) alege **SunSDR cu ExpertSDR3 (TCI)**. Dacă ExpertSDR3 rulează pe același PC, lasă adresa `127.0.0.1`; altfel scrie IP-ul de la pasul 1. Portul trebuie să fie același ca în ExpertSDR3. Apasă **Salvează**.

### Pasul 4 — Verifică bulina

**Bulina** din stânga sus arată starea conexiunii:

| Bulina | Ce înseamnă | Ce faci |
|---|---|---|
| **verde** | stația e conectată și pe CW | nimic, totul e în regulă |
| **portocalie** | conectată, dar nu e pe CW (sau încă așteaptă) | pune stația pe CW |
| **roșie** | emiți | — |
| **gri** | neconectată | verifică TCI, adresa și portul; cu două PC-uri și firewall-ul |

Când nu e conectată, o frază lângă bulină spune ce să verifici. **Ține mouse-ul pe ea** pentru ajutorul complet.

### Pasul 5 — Încearcă decodarea și emisia

1. Acordează o stație CW și adu-o pe **linia albastră** a cascadei (cu butonul din ExpertSDR3 sau cu un clic pe urma ei în cascada CWKey). După câteva secunde apare textul.
2. Pune putere mică sau o sarcină artificială. Scrie `TEST` în linia de jos și apasă **Enter**: stația emite, iar textul curge cu portocaliu. **Esc** sau **Stop** opresc imediat.
3. Dacă amplificatorul sau releul antenei comută târziu, mărește **Întârziere PTT → CW** în ⚙ › Conexiune (implicit 30 ms).

## 5. Conectarea unui SunSDR MB1 (TCI + CAT pentru amplificatorul SPE)

**MB1** se conectează la CWKey exact ca celelalte SunSDR, prin **TCI**-ul din ExpertSDR3 (capitolul 4, pașii 1–5). În plus, CWKey are un **port CAT** care emulează o stație **Kenwood** pe un port serial **COM** din spatele MB1. E pentru aparatele care citesc frecvența și modul pe un cablu serial, mai ales **amplificatoare** ca **SPE Expert 1K sau 1.5K**, care schimbă apoi singure banda când schimbi banda în ExpertSDR3. Frecvența vine de la ExpertSDR3 prin TCI, iar CWKey o trimite mai departe pe portul COM: nu e nevoie de alt program.

![Conexiunea cu MB1](manual/en/v07-set-mb1.png)

### Pasul 1 — Cablul

Leagă un port COM din spatele MB1 la mufa **CAT** a amplificatorului cu un **cablu serial**. Ca să afli numărul portului în Windows: clic dreapta pe **Start › Manager dispozitive › Porturi (COM și LPT)**.

### Pasul 2 — Setările în CWKey

1. Deschide **⚙ › Conexiune** și la **Tipul stației** alege **SunSDR MB1**.
2. Sub conexiunea TCI apare secțiunea **CAT Kenwood pe port COM (amplificator, doar MB1)**:

| Setare | Ce face | Implicit |
|---|---|---|
| **Port CAT** | bifează **pornit (emulează o stație Kenwood)** ca să deschizi portul | pornit dacă ai ales MB1 în fereastra de bun venit |
| **Port COM** | portul cablului: COM1…COM4 și celelalte găsite pe PC | COM1 |
| **Viteză (baud)** | de la 1200 la 115200; mereu 8 biți, fără paritate, 1 bit de stop (8N1), fără control al fluxului | 4800 |
| **Stație emulată** | TS-2000 (ID019), TS-480 (ID020), TS-590S (ID021) sau TS-590SG (ID023): alege-o pe cea așteptată de aparat | TS-2000 |
| **Trimitere automată** | trimite continuu frecvența de emisie (comanda `IF;`; cu split sau XIT pe cea a VFO B): la fiecare jumătate de secundă și imediat la fiecare schimbare de frecvență, mod sau bandă, pentru aparatele care ascultă fără să întrebe | pornit |

3. Apasă **Salvează**: portul se deschide imediat.

### Pasul 3 — Amplificatorul

În meniul amplificatorului, pentru portul CAT la care l-ai legat, alege **KENWOOD** și **aceeași viteză** ca în CWKey (de exemplu 4800). Apoi schimbă banda în ExpertSDR3: amplificatorul trebuie s-o urmeze.

### Ce înțelege portul CAT

CWKey răspunde la cele mai folosite comenzi Kenwood: **FA** și **FB** (frecvența VFO A și B), **IF** (starea completă), **MD** (modul), **ID** (modelul), **TX**/**RX**, **FT**/**FR** (VFO de emisie și de recepție), **AI** (informare automată), **KS** (viteza CW), **KY** (text CW), **SM** (S-metrul) și **PS** (alimentarea).

### Dacă nu merge

- **Amplificatorul nu schimbă banda**: verifică dacă portul CAT e pornit și dacă portul COM și viteza se potrivesc cu ale amplificatorului, setat pe KENWOOD. Bulina de sus trebuie să fie verde: fără TCI nu sosește nicio frecvență.
- **Portul nu se deschide**: îl folosește alt program: închide-l sau alege alt COM.
- **Numărul COM nu e în listă**: verifică în Manager dispozitive dacă Windows îl vede; un adaptor USB-serial apare cu numărul lui după ce îl conectezi.
- **ExpertSDR3 arată SDR/PC/SPK gri** (fără audio pe MB1): e o problemă de driver audio al PC-ului, nu de CWKey. Pe plăcile Realtek instalează driverul clasic Realtek HD și dezactivează audio-ul Intel al monitorului (Intel Display Audio).

## 6. Conectarea unui FlexRadio (SmartSDR)

CWKey se conectează la stațiile **FlexRadio seriile 6000 și 8000** cu **SmartSDR v3 sau v4**, prin rețea, cu **API-ul SmartSDR** (portul 4992). Restul manualului se aplică și la Flex; aici sunt configurarea și diferențele. Procedurile au fost probate pe un **FLEX-8600** cu **SmartSDR v4.2**.

![Cum se conectează CWKey la un FlexRadio](manual/en/ill-schema-flex.png)

### Pasul 1 — Pregătește SmartSDR

1. Pornește stația și deschide **SmartSDR** (sau folosește **Maestro**). Trebuie să rămână deschis: CWKey lucrează pe slice-urile lui.
2. Pune pe **CW** slice-ul pe care vrei să-l folosești, de obicei cel cu **TX** (eticheta TX roșie).
3. Pornește **break-in** (QSK sau semi break-in) în panoul CW: CWKey emite cu **CWX**-ul stației, iar fără break-in CWX nu emite.
4. Setează în SmartSDR **pitch-ul CW** preferat: CWKey îl citește de acolo.

Programul **SmartSDR DAX** nu e necesar: CWKey cere audio și IQ direct de la stație, prin rețea. Dacă SmartSDR DAX e deschis, poate ține ocupat **canalul DAX 1**: închide-l sau alege canalul **2** în ⚙.

### Pasul 2 — Permite CWKey în firewall-ul Windows (obligatoriu)

Audio-ul și IQ-ul de la Flex vin prin **UDP**. Cu rețeaua Windows setată ca **Publică**, firewall-ul le blochează: bulina devine verde, dar cascada și skimmer-ul rămân goale.

![Permiterea CWKey în firewall-ul Windows (simulat)](manual/en/ill-firewall.png)

1. Găsește **CWKey.exe**: clic dreapta pe iconița CWKey › **Deschide locația fișierului**.
2. Apasă **Start**, scrie **Permiteți o aplicație prin Paravanul de protecție Windows** și deschide-l.
3. Apasă **Modificare setări**.
4. Apasă **Permiteți altă aplicație…** › **Răsfoire…**, alege **CWKey.exe** și apasă **Adăugare**.
5. În listă bifează **ambele** căsuțe pentru **CWKey**: **Privată** și **Publică**.
6. Apasă **OK** și **repornește CWKey**.

Dacă Windows afișează singur „Paravanul de protecție Windows Defender a blocat unele caracteristici”, bifează rețelele private **și** publice și apasă **Se permite accesul**.

### Pasul 3 — Alege stația în CWKey

![Conexiunea cu un FlexRadio](manual/en/v07-set-flex.png)

Deschide **⚙ › Conexiune** și la **Tipul stației** alege **FlexRadio (SmartSDR)**:

| Setare | La ce folosește |
|---|---|
| **Adresa stației** | Las-o **goală**: CWKey găsește stația în rețeaua de acasă. Scrie IP-ul doar dacă stația e în altă rețea sau nu e găsită. |
| **Port** | **4992**, portul API-ului SmartSDR. Nu-l schimba. |
| **Slice** | **Automat (slice-ul cu TX)** urmărește slice-ul cu TX. Sau alege un slice fix, de la A la H. |
| **Canal DAX** | Canalul pentru audio. Skimmer-ul folosește DAX IQ cu același număr (1–4). Dacă canalul 1 e ocupat, folosește **2**. Cu **doi operatori** pe aceeași stație, fiecare își alege **propriul** număr (vezi mai jos). |

Apasă **Salvează**.

### Pasul 4 — Verifică bulina și încearcă

| Bulina | La Flex | Ce faci |
|---|---|---|
| **gri** | stația nu e găsită sau SmartSDR nu răspunde | SmartSDR e deschis? adresa din ⚙? firewall-ul (pasul 2)? |
| **portocalie** | conectat, dar slice-ul nu e pe CW | pune slice-ul pe CW |
| **verde** | conectat și slice-ul pe CW | totul e în regulă |
| **roșie** | emiți | — |

1. Acordează o stație CW: apare în cascadă, cu textul dedesubt.
2. Deschide **Skimmer**-ul: folosește **DAX IQ** și e centrat pe **centrul panoramei SmartSDR**, nu pe frecvența slice-ului.
3. Încearcă emisia cu putere mică: dacă nu emite, verifică **break-in**, slice-ul cu **TX roșu**, în **Settings › Radio Setup › TX** că **TX Inhibit** e oprit și că interblocarea (**TX REQ**) nu blochează, și că puterea RF nu e zero. Întârzierea dintre PTT și primul element se setează în SmartSDR: **Settings › Radio Setup › TX › TX Delay**.

### Doi operatori pe aceeași stație (multi-operator)

De la 0.8, doi operatori pot folosi **același Flex**, fiecare cu PC-ul, SmartSDR-ul și CWKey-ul lui (de exemplu o stație multi-operator cu două poziții, stânga și dreapta), fără ca un CWKey să-i ia celuilalt IQ-ul.

1. Pe fiecare PC deschide **SmartSDR** și conectează-l la stație: fiecare poziție are panadapter-ul și slice-ul ei.
2. În SmartSDR dă fiecărui panadapter alt **DAX IQ**: de exemplu **1** poziției din stânga și **2** celei din dreapta.
3. În CWKey, pe fiecare PC, deschide **⚙ › Conexiune** și pune la **Canal DAX** **același număr** ca DAX IQ-ul poziției tale (stânga **1**, dreapta **2**). Lasă **Slice: Automat**.
4. Apasă **Salvează**.

Ce face CWKey:

- se leagă de stația SmartSDR **de pe propriul PC** (o recunoaște după numele calculatorului), nu de a celuilalt operator;
- cu **Slice: Automat** urmărește slice-ul panadapter-ului care are deja DAX IQ-ul **tău**;
- **nu mută niciodată** un panadapter pe care îl primește deja alt program: skimmer-ul celuilalt operator decodează mai departe.

Dacă un CWKey ia canalul greșit, verifică dacă cele două numere DAX din ⚙ sunt diferite și se potrivesc cu cele ale panadapter-elor din SmartSDR.

### Pile Up și split cu Flex

La Flex, split-ul este un **slice B de emisie adevărat** pe același panadapter, ca atunci când apeși **SPLIT** în SmartSDR:

- **Pile Up pornit**: CWKey deschide **VFO B** (slice-ul B, pe CW, cu TX) **cu 1 kHz deasupra** slice-ului A. Apoi îl muți cu un clic pe linia Pile Up sau cu clic dreapta pe panoramă (capitolul 12).
- **Pile Up oprit**: CWKey închide slice-ul B, iar emisia revine pe slice-ul A, în afară de cazul în care **XIT** e pornit.
- **XIT**: folosește același slice B, la câțiva Hz de A. Dacă oprești XIT cu Pile Up pornit, slice-ul B rămâne și revine cu 1 kHz mai sus.

Cu SunSDR și MB1, Pile Up lucrează ca înainte (VFO B și SPLIT din ExpertSDR3 când dai clic pe linie).

### Ce e diferit la Flex

| Funcție | SunSDR / MB1 (ExpertSDR3) | FlexRadio (SmartSDR) |
|---|---|---|
| Conexiune | TCI, portul 40001 | API SmartSDR, portul 4992, stația găsită automat |
| Audio pentru decodor | fluxul audio TCI | flux DAX prin rețea |
| Skimmer | fluxul IQ TCI | DAX IQ al panoramei (48, 96 sau 192 kHz) |
| Emisie | keyer-ul ExpertSDR3 | **CWX**-ul stației, cu break-in pornit |
| Pitch | din filtrul de recepție | din pitch-ul CW al SmartSDR |
| XIT / split | VFO B = VFO A + decalaj, SPLIT pornit | **slice B de emisie** pe același panadapter |
| Pile Up pornit | VFO B doar când dai clic pe linie | deschide imediat **slice-ul B** cu 1 kHz mai sus |
| Doi operatori | — | fiecare cu DAX IQ-ul lui |
| Întârziere PTT → CW | în ⚙ CWKey | în SmartSDR: TX Delay |
| Prosemne legate | toate (`\|SK\|`, `\|KN\|`, `\|AR\|`, `\|BT\|`) | doar `\|AR\|` și `\|BT\|` |
| Spoturi și 599 | pe panorama ExpertSDR3 | pe panadapter-ul SmartSDR |
| Port CAT pentru amplificator | doar MB1 | nu |

## 7. Conectarea unui Icom IC-7610 sau IC-7760 (USB)

CWKey se conectează la **IC-7610** și **IC-7760** cu **două cabluri USB**, fără cabluri audio, plăci de sunet virtuale sau HDSDR:

- **cablul CI-V** aduce frecvența, modul, split-ul, viteza CW și pitch-ul și transmite **macro-urile**, pe care stația le emite cu propriul keyer;
- **cablul IQ (USB 3.0)** aduce semnalul IQ al stației (1,92 MHz): din el CWKey face **audio-ul decodorului** și **skimmer-ul** la 48, 96 sau 192 kHz.

![Cum se conectează CWKey la un Icom IC-7610 sau IC-7760](manual/en/ill-schema-icom.png)

### Mufe și cabluri

| | IC-7610 | IC-7760 |
|---|---|---|
| **Cablul CI-V** (frecvență, mod, macro-uri) | mufa **[USB 1]** din spate, cablu USB A-B | mufa **[USB B]** din spatele **controller-ului**, cablu USB A-B |
| **Cablul IQ** (decodare și skimmer) | mufa **[USB 2]** din spate, **cablu USB 3.0** | mufa **[USB]** din spatele **modulului RF**, **cablu USB 3.0** |
| **Portul PC pentru IQ** | **USB 3.0** (de obicei albastru), fără hub | **USB 3.0**, fără hub |
| **Adresa CI-V din fabrică** | 98h | B2h |
| **Drivere Icom** | „USB Driver” + „IC-7610 USB I/Q Package for HDSDR” | „USB Driver” + „IC-7760 USB I/Q Package for HDSDR” |

Cablul IQ trebuie să fie **USB 3.0** și să intre într-un **port USB 3.0** al PC-ului: pe USB 2.0 IQ-ul de 1,92 MHz nu trece. Icom nu recomandă **hub-urile USB**: folosește un port al PC-ului și un cablu scurt.

### Pasul 1 — Instalează driverele Icom (înainte de a lega cablurile)

1. De pe site-ul Icom (Support › Downloads, caută stația ta) descarcă și instalează **USB Driver**: creează portul COM CI-V.
2. Descarcă și instalează **USB I/Q Package for HDSDR** pentru stația ta (**IC-7610** sau **IC-7760**): conține driverul **FTDI D3XX** pentru mufa IQ. CWKey **nu folosește HDSDR**: pachetul e necesar doar pentru driver. Dacă installerul cere HDSDR, instalează-l întâi (e gratuit).
3. Leagă cablurile **doar după ce s-a terminat instalarea**, cum cere Icom. La IC-7760 **oprește controller-ul** înainte de a lega sau dezlega cablul USB.
4. În **Manager dispozitive**, la **Porturi (COM și LPT)**, apare portul COM al stației (la IC-7760 e „IC-7760 Serial Port A (CI-V)”).

### Pasul 2 — Pregătește stația

1. **MENU › SET › Connectors › CI-V**:
    - **CI-V USB Baud Rate** (IC-7760: **CI-V Baud Rate**): **Auto**;
    - **CI-V Address**: las-o pe cea din fabrică (**98h** IC-7610, **B2h** IC-7760). Dacă ai schimbat-o, CWKey o găsește oricum;
    - **CI-V Transceive**: **ON**;
    - **CI-V USB Echo Back** (IC-7760: **CI-V USB (A) Echo Back**): **OFF**.
2. Pune stația pe **CW**.
3. Pornește **break-in**: butonul **BK-IN** pe **SEMI** sau **FULL**. Fără break-in, stația nu trece singură pe emisie cu macro-urile.
4. Întârzierea dintre PTT și primul element și pitch-ul se setează **în stație** (BK-IN Delay, CW Pitch): CWKey citește pitch-ul și viteza keyer-ului de la stație.

### Pasul 3 — Alege stația în CWKey

![⚙ › Conexiune cu un Icom](manual/en/v08-set-icom.png)

În fereastra de bun venit sau în **⚙ › Conexiune › Tipul stației** alege **Icom IC-7610 / IC-7760 (USB)**:

| Setare | La ce folosește |
|---|---|
| **Port USB** | Lasă **Automat (îl găsesc eu)**: CWKey încearcă porturile COM și vitezele și îl folosește pe cel la care răspunde stația. După adresa CI-V recunoaște și modelul (98h IC-7610, B2h IC-7760). Alege un port COM de mână doar dacă vrei să-l fixezi. |

Apasă **Salvează**.

### Pasul 4 — Verifică și încearcă

| Bulina | La Icom | Ce faci |
|---|---|---|
| **gri** | stația nu e găsită pe porturile COM | cablul CI-V e în mufa bună? „USB Driver” e instalat? portul e folosit de alt program? |
| **portocalie** | conectat, dar stația nu e pe CW | pune stația pe CW |
| **verde** | conectat și pe CW | totul e în regulă |
| **roșie** | emiți | — |

Ține mouse-ul pe frecvența de sus: arată modelul găsit și portul, de exemplu „IC-7610 via CI-V COM5 115200”.

1. Acordează o stație CW: apare în cascadă, cu textul dedesubt. **Audio-ul decodorului vine din cablul IQ**: fără cablul USB 3.0, CWKey comandă stația și trimite macro-urile, dar nu decodează.
2. Deschide **Skimmer**-ul: se centrează pe **frecvența receptorului Main** și acoperă 48, 96 sau 192 kHz. Când muți VFO-ul, panorama **stă pe loc** și stațiile decodate rămân în listă; se recentrează doar când VFO-ul iese din panoramă. Ultimii câțiva kHz de la ambele margini nu se folosesc, pentru că acolo semnalul redus de la 1,92 MHz scade.
3. Încearcă emisia cu putere mică: macro-urile pleacă cu keyer-ul stației. Dacă nu emite, verifică **BK-IN** (SEMI sau FULL) și modul CW.
4. **Închide HDSDR** dacă e deschis: mufa IQ poate fi folosită de **un singur program odată**.

### Ce e diferit la Icom

| Funcție | SunSDR / MB1 (ExpertSDR3) | Icom IC-7610 / IC-7760 |
|---|---|---|
| Conexiune | TCI, portul 40001 | CI-V pe portul COM al cablului USB, găsit automat |
| Audio pentru decodor | fluxul audio TCI | făcut din **IQ** la frecvența VFO |
| Skimmer | fluxul IQ TCI | IQ de 1,92 MHz din mufa USB 3.0, redus la 48/96/192 kHz |
| Emisie | keyer-ul ExpertSDR3 | **keyer-ul stației** (text CI-V, câte 30 de caractere), cu BK-IN pornit |
| Pitch și viteză | de la ExpertSDR3 | citite de la stație |
| XIT / split | VFO B = VFO A + decalaj, SPLIT pornit | **SPLIT**-ul stației; linia roșie **B TX** stă pe frecvența de emisie anunțată de stație |
| Întârziere PTT → CW | în ⚙ CWKey | în stație (BK-IN Delay) |
| Prosemne legate | toate | toate (`\|SK\|`, `\|KN\|`, `\|AR\|`, `\|BT\|`) |
| Spoturi și 599 | pe panorama ExpertSDR3 | doar în CWKey (stația nu primește spoturi) |

### Windows, Linux și macOS

Pachetele IQ Icom sunt **pentru Windows**. Pe Linux și macOS, CI-V merge prin portul serial al cablului USB, iar IQ-ul are nevoie de biblioteca **libftd3xx** a FTDI (ftdichip.com) instalată în sistem. Pe Windows biblioteca FTDI e deja în CWKey și se folosește dacă sistemul nu are una.

**IC-7760**: folosește aceeași mufă IQ și aceleași comenzi ca IC-7610 (Icom „IC-7760 I/Q Output Reference Guide”); adresa CI-V (B2h) și mufele sunt diferite. CWKey a fost probat pe stații IC-7610 și IC-7760 reale.

## 8. Conectarea unui Hermes Lite 2, ANAN sau Red Pitaya cu Thetis (TCI)

De la versiunea 1.0.1, CWKey lucrează și cu stațiile **OpenHPSDR**: **Hermes Lite 2** (HL2 și HL2+), **ANAN** (Apache Labs) și **Red Pitaya** (cu firmware compatibil HPSDR). CWKey nu comandă stația direct: o comandă **Thetis**, iar CWKey se leagă la **serverul TCI din Thetis**, la fel ca la ExpertSDR3. Thetis rămâne cu tot ce are; CWKey adaugă decodarea, skimmer-ul, Pile Up, Contest și macro-urile.

> Probat pe un **Hermes Lite 2 cu Thetis**: conectare, decodare, skimmer și emisie. Cu ANAN, Red Pitaya și alte programe TCI nu a fost încă probat: dacă ceva nu merge, trimite fișierul jurnal (capitolul 24).

### Ce îți trebuie

- **Thetis 2.10.3.13 sau mai nou**. Abia de la această versiune Thetis trimite prin TCI **audio-ul** (pentru decodor) și **fluxul IQ** (pentru skimmer) și acceptă **macro-urile CW** (pentru emisie). Versiunile mai vechi fac prin TCI doar comanda stației.
- Pentru Hermes Lite 2 se folosește de obicei versiunea de Thetis pentru HL2 (de exemplu cea întreținută de MI0BOT): verifică în notele ei de versiune că are audio și IQ prin TCI.
- **Un singur program comandă stația**: protocolul OpenHPSDR permite un singur „stăpân” pe HL2, iar acela e Thetis. CWKey vorbește doar cu Thetis, așa că cele două nu se încurcă.

### Pasul 1 — Pornește serverul TCI în Thetis

1. În Thetis deschide **Setup** și caută secțiunea **TCI Server** (în versiunile recente la **Serial/Network/Midi CAT › Network**; numele poate diferi puțin de la o versiune la alta).
2. Pornește serverul. Portul Thetis e de obicei **50001**. Dacă pe același PC alt server TCI folosește 50001 (de exemplu un ExpertSDR3 nou), alege alt port, de exemplu 50051.
3. Bifează **TCI emulate ExpertSDR3** (deja bifată în instalările noi de la Thetis 2.10.3.14): așa Thetis se poartă ca ExpertSDR3, iar CWKey primește tot ce așteaptă.
4. Dacă CWKey rulează pe alt PC, serverul trebuie să asculte pe adresa de rețea a PC-ului, nu doar pe `127.0.0.1`.

### Pasul 2 — Pune stația pe CW

În Thetis alege **CWU** sau **CWL** și un filtru CW obișnuit. CWKey ia pitch-ul din centrul filtrului de recepție anunțat de Thetis: lasă bifat **Pitch de la stație**.

### Pasul 3 — Alege stația în CWKey

În fereastra de bun venit (sau în **⚙ › Conexiune**) alege **Hermes Lite 2 / ANAN / Red Pitaya (Thetis, TCI)**. Portul trece singur pe **50001**; adresa e `127.0.0.1` dacă Thetis e pe același PC. **Receptor** 1 e RX1 din Thetis, 2 e RX2. Apasă **Salvează**. Bulina are aceleași culori ca la SunSDR (capitolul 4); când nu e conectată, ține mouse-ul pe fraza de lângă ea și vezi pașii de verificat în Thetis.

Toate celelalte setări sunt la fel ca la SunSDR (capitolul 17), în afară de **Permite CWKey să mute centrul panoramei**, care merge doar cu ExpertSDR3.

### Pasul 4 — Încearcă recepția, skimmer-ul și emisia

1. Acordează o stație CW în Thetis: urma și textul apar în CWKey.
2. Pornește skimmer-ul: CWKey îi cere lui Thetis fluxul IQ cu lățimea aleasă în ⚙ (48, 96 sau 192 kHz). Dacă indicativele apar **în oglindă** (o stație de deasupra apare dedesubt), bifează **Spectru inversat (inversează I și Q)** în ⚙ › Skimmer și spoturi.
3. Cu putere mică sau o sarcină artificială scrie `TEST` și apasă **Enter**: CWKey emite cu macro-urile CW ale TCI, pe care Thetis le acceptă de la 2.10.3.13. Dacă nu pleacă nimic, verifică CW-ul (break-in, keyer) în Thetis.

### Mesaje în jurnal

| Mesaj | Ce înseamnă |
|---|---|
| „TCI: sosește audio (…)” / „TCI: sosește fluxul IQ (…)” | Thetis trimite audio / IQ: totul e în regulă |
| „Thetis nu a trimis „ready”: pornesc cu starea primită” | normal la unele versiuni; CWKey merge mai departe singur |
| „Thetis nu anunță centrul IQ (DDS): folosesc frecvența VFO” | skimmer-ul ia VFO A drept centru. Cu CTUN pornit în Thetis (panorama mutată față de VFO), frecvențele din skimmer pot fi decalate: adu panorama înapoi pe VFO |
| „TCI: niciun audio de la Thetis…” / „niciun flux IQ…” | Thetis e prea vechi sau „emulate ExpertSDR3” nu e bifat |

### Alte programe cu server TCI

Pentru **deskHPSDR**, **piHPSDR**, **Quisk**, **AetherSDR** sau alt program cu server TCI, alege **Alt program cu server TCI** și scrie portul lui (adesea 50001). CWKey folosește doar comenzile TCI standard; cât merge depinde de ce trimite fiecare program. Mesajele din jurnal de mai sus arată ce sosește.

## 9. Fereastra CWKey dintr-o privire

![Fereastra, cu numere](manual/en/v07-ann-decode.png)

| Nr. | Buton sau zonă | La ce folosește |
|---|---|---|
| 1 | **Deconectează / Conectează** | Închide sau redeschide legătura cu stația fără să închidă CWKey. Dedesubt, **LED-ul „Conectat”** (aprins verde cu stația conectată, gri altfel) și **modelul stației** găsit de CWKey. |
| 2 | **Bulina, frecvența și modul** | Starea conexiunii (capitolul 4) și frecvența VFO A. **SPLIT** apare când split-ul e pornit, **TX** cât emiți. |
| 3 | **XIT** cu săgețile **⌃ ⌄** | Mic split de emisie pentru pile-up, până la ±50 Hz. Clic pe etichetă: pornit/oprit. Săgețile sau rotița: ±10 Hz. Shift + rotiță: ±1 Hz. Clic dreapta: schimbă semnul. Capitolul 13. |
| 4 | **WPM, raport, S/Z** | Viteza stației recepționate, raportul linie/punct și semnal/zgomot în dB. Fără semnal arată pitch-ul. |
| 5 | **Decodare / Skimmer / Macro** | Cele trei file ale programului. |
| 6 | **◐ 📌 © ⚙** | ◐ transparența fundalului; 📌 mereu deasupra (albastru = pornit); © credite și actualizări; ⚙ setări. Când apare o versiune nouă, apare și butonul verde **⬆**. |
| 7 | **Cascada** | Semnalul în timp, de la stânga (trecut) la dreapta (acum). Scala din stânga în Hz audio. |
| 8 | **Linia albastră (pitch)** | Unde ascultă decodorul. Clic pe altă urmă: stația o aduce aici. |
| 9 | **Literele de sub semne** | Fiecare literă sub semnele care au produs-o: albă când e sigură, gri cât DeepCW lucrează la ea. |
| 10 | **Indicativele din dreapta** | Verzi cele decodate, albastru deschis cu ◆ cele din DX cluster. |
| 11 | **DX Alert · Pile Up · Contest** | Butoanele celor trei moduri (capitolele 12, 13, 14). În skimmer stau lângă 48/96/192 kHz. |
| 12 | **☀ (cursor)** | Cât de albe devin semnalele puternice în cascadă. |
| 13 | **Cluster · AFC · ● Rec · ✕ Șterge** | Cluster: spoturile din cluster pornite/oprite. AFC: centrarea automată a VFO-ului. ● Rec: salvează ultimul minut de audio. ✕ Șterge (Ctrl + Del): golește ecranul. |
| 14 | **Textul decodat** | Indicativele din baza de date sunt **portocalii**: un clic le copiază în caseta Indicativ. Dublu-clic pe un cuvânt: verificare cu cty.dat. |
| 15 | **F1 … F8** | Macro-urile. Cu Shift apăsat arată a doua bancă. Cu Contest pornit devin macro-urile de concurs. |
| 16 | **Linia de text** | Scrie și apasă **Enter** ca să emiți. |
| 17 | **Indicativ** | Stația cu care lucrezi. În stânga arată dacă e **deja lucrată** („altă bandă”, „DUBLURĂ”), iar culoarea spune același lucru. |
| 18 | **WPM** cu săgețile **⌃ ⌄** | Viteza ta de emisie: săgețile sau rotița, ±1 WPM. |
| 19 | **Log QSO · Stop** | Log QSO (Ctrl + Enter): înregistrează QSO-ul. Stop (sau Esc): oprește emisia imediat. |

**Marginea gri** dintre cascadă și text se poate trage cu mouse-ul, ca să faci cascada mai înaltă sau mai joasă.

<div class="pb"></div>

# Partea 2 — Moduri de lucru

CWKey are două ecrane principale, **Decodare** și **Skimmer**, și trei moduri care se pornesc cu un buton și se pot folosi împreună:

| Mod | Buton | Când îl folosești | Culoarea când e pornit |
|---|---|---|---|
| **Decodare** | fila **Decodare** | QSO-uri obișnuite: asculți o stație și o decodezi | filă albastră |
| **Skimmer** | fila **Skimmer** | vezi cine e pe toată banda | filă albastră |
| **Pile Up** | **Pile Up** | lucrezi un DX care ascultă în split („UP”) | **roșu** |
| **Contest** | **Contest** | concursuri: Enter face totul, macro-uri de concurs și numere de ordine | **albastru** |
| **DX Alert** | **DX Alert** | aștepți un anumit DX și vrei să fii anunțat | **galben**, clipește când apare |

## 10. Modul Decodare: asculți și decodezi o stație

Acesta e ecranul de zi cu zi: asculți o stație, o citești și îi răspunzi.

![Modul Decodare](manual/en/v07-decode.png)

### Pas cu pas

1. Apasă fila **Decodare** de sus.
2. **Adu stația pe linia albastră**: rotește butonul stației sau **dă clic pe urma ei** în cascadă. Stația se mută și pune semnalul pe pitch.
3. După circa 2 secunde, textul apare sub cascadă și în zona de text. Literele gri devin albe când DeepCW e sigur.
4. Sus citești **viteza** stației (WPM), raportul linie/punct și semnal/zgomot.
5. **Indicativul** stației e portocaliu când e în baza de date: **un clic** și intră în caseta Indicativ de jos.
6. Răspunde cu macro-urile (capitolul 15) și înregistrează cu **Log QSO** (capitolul 16).

### Cascada

![Cascada explicată](manual/en/ill-cascata.png)

Cascada este **orizontală**: timpul curge de la stânga la dreapta, iar frecvența audio e pe verticală. Așa literele stau exact sub punctele și liniile care le-au produs. De la 0.7 fundalul e mai curat și semnalele mai clare; e doar grafică și nu schimbă decodarea.

| Ce faci | Ce se întâmplă |
|---|---|
| **Clic pe o urmă** | stația merge pe acel semnal și îl aduce pe linia albastră |
| **Rotița** | viteza de derulare (dreapta sus: câte secunde cuprinde) |
| **Ctrl + rotiță** | intensitatea |
| **Shift + rotiță** | cât de albe devin semnalele puternice (ca cursorul ☀) |
| **Tragi marginea gri de jos** | cascadă mai înaltă sau mai joasă |

### Indicativul: trei moduri de a-l lua

Caseta **Indicativ** de jos e inima QSO-ului: macro-urile o folosesc pentru `{CALL}`, Log QSO o înregistrează, iar Log4OM o primește imediat.

1. **Un clic pe un indicativ portocaliu** din text: acel indicativ, și doar el, intră în casetă.

![Un clic pe un indicativ portocaliu](manual/en/scp-click.png)

2. **Dublu-clic pe orice cuvânt**: CWKey îl verifică cu **cty.dat**. Dacă e un indicativ valid, intră în casetă, iar sus apare țara cu ✓; dacă nu (de exemplu „CQ”, „TEST”, „5NN”), un mesaj roșu spune de ce.

![Indicativ valid](manual/en/dclick-ok.png)

3. **De mână**: îl scrii în casetă. Textul e centrat și îngroșat.

Lângă casetă, CWKey îți spune dacă stația e **deja în logul tău** (fișierul cwkey.adi): nimic dacă e nouă, „**altă bandă**” dacă ai lucrat-o pe altă bandă, „**DUBLURĂ**” dacă ai lucrat-o deja pe banda asta. Se schimbă și culoarea indicativului (implicit verde nouă, galben altă bandă, gri dublură; le schimbi în ⚙ › Afișare).

### XIT: micul split pentru pile-up

![XIT oprit (sus) și pornit (jos)](manual/en/v07-xit.png)

1. **Clic pe eticheta XIT**: se pornește (albastru), iar stația trece pe **SPLIT**. Încă un clic o oprește (gri). Eticheta stă mereu în același loc.
2. **Săgeata ⌃** sau **rotița în sus** pe etichetă: +10 Hz. **Săgeata ⌄** sau **rotița în jos**: −10 Hz. Rotița merge pe toată eticheta, fără clic.
3. **Shift + rotiță**: ±1 Hz, pentru reglaj fin.
4. **Clic dreapta** pe etichetă: schimbă semnul (+20 ↔ −20).
5. Maximul e ±50 Hz.

Cu un SunSDR sau un MB1 (și cu Thetis), XIT-ul e un **split adevărat**: CWKey pune **VFO B** la câțiva Hz de VFO A și pornește SPLIT-ul programului stației. Asculți pe A, chemarea ta pleacă pe B, iar când rotești butonul, B urmează A. Cu un **Flex**, CWKey folosește **XIT-ul slice-ului**.

### Celelalte butoane din rândul de sub cascadă

- **Cluster**: arată sau ascunde indicativele din DX cluster (albastru deschis cu ◆).
- **AFC**: centrare automată. Când e pornit, CWKey mută VFO-ul ca semnalul să rămână pe pitch. Implicit oprit: decodorul urmărește singur stația.
- **● Rec**: salvează **ultimul minut de audio** într-un fișier WAV în Documente › CWKey. Util ca să-i trimiți dezvoltatorului un semnal care nu se decodează bine.
- **✕ Șterge** (Ctrl + Del): golește textul și literele de sub cascadă.

### Schimbarea frecvenței

Când rotești butonul sau schimbi banda (cel puțin 300 Hz, după ce butonul se oprește), ecranul se golește singur. Dacă mergi pe un semnal pe care skimmer-ul îl urmărea deja, ecranul pornește cu textul decodat de skimmer. Clicurile pe cascadă nu golesc ecranul. Se poate opri în ⚙ › Decodare › Schimbare de frecvență.

## 11. Modul Skimmer: toată banda dintr-o privire

Skimmer-ul decodează **toate** semnalele CW din banda recepționată în timp ce tu lucrezi mai departe. Folosește fluxul IQ al stației (48, 96 sau 192 kHz).

![Skimmer-ul, cu numere](manual/en/v07-ann-skimmer.png)

| Nr. | Buton sau zonă | La ce folosește |
|---|---|---|
| 1 | **48 kHz · 96 kHz · 192 kHz** | Lățimea benzii urmărite de skimmer. Un clic și repornește cu noua lățime. Mai multă bandă = mai mult procesor. |
| 2 | **DX Alert** | DX-ul pe care îl aștepți (capitolul 14). Galben cu indicativul; clipește când e decodat. |
| 3 | **Pile Up** | Modul Pile Up, roșu când e pornit (capitolul 12). |
| 4 | **Contest** | Modul Contest, albastru când e pornit (capitolul 13). |
| 5 | **Linia de stare** | Câte stații a găsit, lățimea și câte semnale decodează cu DeepCW. |
| 6 | **Doar CQ · Doar noi** | Doar CQ: doar stațiile care cheamă CQ sau TEST. Doar noi: doar indicativele nelucrate niciodată sau lucrate pe altă bandă (fără dubluri). |
| 7 | **Skimmer ON** | Pornește și oprește skimmer-ul. Rămâne pornit și în Decodare și Macro. |
| 8 | **Panorama benzii** | Spectrul cu frecvențe și semnale. Clic: ascultă pe VFO A. Clic dreapta: emisie în split pe VFO B. Rotiță: zoom. |
| 9 | **Săgețile roșie (1) și portocalie (2)** | Ultimul și penultimul „599/5NN” decodat (cu Pile Up pornit). |
| 10 | **Săgeata albastru deschis goală „următorul?”** | Unde va asculta probabil DX-ul data viitoare. |
| 11 | **Linia Pile Up** | Cu Pile Up pornit: DX, penultimul, ultimul, direcția și următorul (capitolul 12). |
| 12 | **Frecvența** | Frecvența fiecărui semnal. |
| 13 | **Indicativul** | Indicativul recunoscut, colorat după logul tău (verde nou, galben altă bandă, gri dublură). |
| 14 | **Țara** | Prefixul țării; ține mouse-ul pe el pentru nume. |
| 15 | **CQ** | Eticheta albastru deschis când stația cheamă CQ sau TEST. |
| 16 | **WPM** | Viteza acelei stații. |
| 17 | **Textul** | Ce transmite stația, actualizat continuu. |
| 18 | **F1 … F8** | Macro-urile, și din skimmer (aici cele de concurs, pentru că Contest e pornit). |

### Pas cu pas

1. Apasă fila **Skimmer**. Skimmer-ul pornește singur, iar după câteva secunde apar rândurile.
2. Alege lățimea cu **48 / 96 / 192 kHz**. Cu un SunSDR (sau cu Thetis) e centrat pe frecvența stației; cu un Flex pe centrul panoramei SmartSDR.
3. Dacă vrei mai puține rânduri, pornește **Doar CQ** (doar stațiile care cheamă) și/sau **Doar noi** (doar stațiile noi pentru tine).
4. **Dublu-clic pe un rând**: stația merge pe acea stație, iar CWKey trece pe Decodare, cu textul deja citit de skimmer sus.

![Din skimmer la Decodare](manual/en/from-skimmer.png)

5. Skimmer-ul continuă să lucreze în fundal când revii la Decodare. Ca să-l oprești, apasă **Skimmer ON**.

### Rânduri ascunse: zgomot și balize

Skimmer-ul **nu arată** rândurile care sunt aproape sigur zgomot: litere singure împrăștiate, doar elemente foarte scurte (E, I, T, S…), aceeași bucată repetată la nesfârșit (o purtătoare: „ESIESIESI”) și, de la 0.7, și **același bloc repetat identic, fără niciun indicativ în el**. Asta fac **balizele automate**: repetă mereu același mesaj, iar la balizele FSK celălalt ton iese ca litere la întâmplare, dar mereu aceleași. Un CQ adevărat, care conține indicativul, rămâne.

### Panorama benzii

Panorama are fundal umbrit, o urmă cu o ușoară strălucire și o grilă pe diviziunile scalei. **Rotița** pe panoramă: zoom înainte și înapoi (punctul de sub mouse stă pe loc). **Clic**: stația ascultă acolo (VFO A). **Clic dreapta**: emiți acolo în split (VFO B; la Flex în XIT-ul slice-ului, până la ±99 kHz).

### Spoturi pe panorama ExpertSDR3, SmartSDR sau Thetis

![Spoturile CWKey pe ExpertSDR3 (simulat)](manual/en/ill-panorama.png)

CWKey își poate desena rezultatele **direct pe panorama stației**:

- **indicativele decodate** de skimmer, ca spoturi (implicit verzi);
- **ultimul 599** ca „599-INDICATIV” (implicit roșu) și **penultimul** (portocaliu).

Un clic pe spot în programul stației duce stația pe acea stație. Unde le arăți și culorile se aleg în ⚙ › Skimmer și spoturi (capitolele 17–20).

## 12. Modul Pile Up: lucrezi un DX în split

În pile-up-urile DX, DX-ul emite pe o frecvență și ascultă stațiile care cheamă puțin mai sus („UP”), de fiecare dată pe altă frecvență. CWKey te ajută în două feluri: cu **XIT** pentru un split strâns (câțiva Hz, capitolul 10) și cu modul **Pile Up** pentru un split larg.

![Modul Pile Up în skimmer](manual/en/v07-skimmer-pileup.png)

### Cum funcționează

Skimmer-ul decodează și stațiile care cheamă. Stația care transmite „599” sau „5NN” e cea pe care DX-ul **tocmai a lucrat-o**: deci acolo asculta DX-ul. Cu ultimele două frecvențe, CWKey calculează încotro merge DX-ul.

De la 0.7, Pile Up se pornește **doar de mână**: CWKey lucrează pentru tine când îi ceri, fără alarme false.

### Pas cu pas

1. Acordează pe DX și deschide fila **Skimmer**. Alege o lățime care acoperă și split-ul (48 kHz ajunge aproape mereu).
2. Apasă **Pile Up**: devine **roșu** și rămâne pornit până îl apeși din nou.
3. Sub panoramă apare **un singur rând**, de exemplu:
    `PILE UP · penultimul 7027.40 · ultimul 7028.50 · ↑ SUS +1.10 kHz · următorul ≈ 7029.60`
    - **penultimul** și **ultimul**: frecvențele ultimelor două 599;
    - **↑ SUS** sau **↓ JOS** cu decalajul: în ce direcție se mută DX-ul și cu cât;
    - **următorul ≈**: unde va asculta probabil data viitoare.
    Până nu aude niciun 599, rândul spune „ascult: niciun 599 decodat încă”. Dacă ai pus DX-ul în **DX Alert**, indicativul și frecvența lui apar și la începutul rândului.
4. Pe panoramă: **săgeata roșie (1)** e ultimul 599, **cea portocalie (2)** penultimul, **săgeata albastru deschis goală „următorul?”** următorul probabil. Butonul **599**, lângă Contest, pornește sau oprește această funcție: oprit, fără săgeți, fără spoturi 599 pe stație și fără analiza 599.
5. **Clic pe rândul Pile Up**: emisia ta (VFO B, split) merge pe frecvența „următorul”. Sau **clic dreapta pe panoramă** unde preferi.
6. Cheamă cu **F2** (indicativul tău) și urmărește decodorul: dacă DX-ul îți răspunde, îți vezi indicativul în text.
7. La sfârșitul pile-up-ului apasă din nou **Pile Up** ca să-l oprești și oprește split-ul.

**Cu un Flex**, pornirea Pile Up deschide imediat **VFO B** în SmartSDR (un slice de emisie cu 1 kHz mai sus), iar oprirea închide singură slice-ul B (capitolul 6). **Cu un Icom**, split-ul folosește VFO-ul neselectat și SPLIT-ul stației, ca la SunSDR.

![Cum citești săgețile 599](manual/en/ill-pileup.png)

CWKey recunoaște și cele mai obișnuite tipare ale DX-ului: **fix**, **în sus**, **în jos**, **înainte și înapoi** (ca în acest exemplu).

![DX-ul merge înainte și înapoi](manual/en/v07-599-pattern.png)

## 13. Modul Contest: Enter, macro-uri de concurs și numere de ordine

În concurs contează viteza. Cu butonul **Contest** pornit, tasta **Enter** în caseta indicativului face aproape totul.

![Modul Contest](manual/en/v07-decode-contest.png)

### Ce se schimbă cu Contest pornit

- Butonul **Contest** e albastru.
- **F1–F8** și **Shift + F1–F8** devin **macro-urile de concurs**, pe care le scrii în **⚙ › Contest** (capitolele 17–20). Macro-urile normale rămân salvate și revin când oprești Contest.
- **Enter** în caseta indicativului trimite macro-ul potrivit.
- `{NR}`, **numărul de ordine**, se trimite din trei cifre (001, 002…) și crește **doar după înregistrare**.
- Dacă vrei, **cifre scurte**: 0 → T și 9 → N (007 → TT7).

### Fluxul cu Enter

| Situația | Apeși Enter și CWKey trimite | Macro de concurs |
|---|---|---|
| Caseta indicativului e **goală** | **CQ**-ul | F1 (implicit `CQ TEST {MYCALL} {MYCALL}`) |
| Ai scris **indicativul** | **schimbul** | F2 (implicit `{CALL} 5NN {NR}`) |
| Ți-a răspuns, apeși din nou Enter | **TU**, QSO-ul se **înregistrează singur** și numărul crește | F3 (implicit `TU {MYCALL}`) |

### Pas cu pas pentru un concurs

1. În **⚙ › Contest** apasă **Înapoi la 001** ca să o iei de la 001 și alege dacă folosești **cifre scurte**.
2. Verifică **macro-urile de concurs** (se pot schimba, capitolele 17–20). Apasă **Salvează**.
3. Apasă **Contest** sub cascadă: devine albastru.
4. Dă clic în caseta **Indicativ** și apasă **Enter**: pleacă CQ-ul.
5. Când îți răspunde cineva, scrie-i indicativul. În timp ce scrii, lângă casetă apare o **sugestie** din logul tău și din baza de date (cu gri) și un mesaj roșu **DUBLURĂ** dacă l-ai lucrat deja pe banda asta.

![Indicativ scris pe jumătate: sugestia](manual/en/v07-contest-partial.png)

![Stație deja lucrată: DUBLURĂ](manual/en/v07-contest-dupe.png)

6. Apasă **Enter**: pleacă schimbul (`{CALL} 5NN 007`).
7. După ce ți-a trimis raportul, apasă din nou **Enter**: pleacă **TU**, QSO-ul ajunge în log (Log4OM și cwkey.adi), iar numărul crește la 008. Caseta se golește, gata pentru următorul.
8. Pentru repetări folosește tastele: de exemplu **F6 AGN?**, **F7 NR?**, **F8 CALL?**, **Shift + F1 NR** (`{NR} {NR}`).
9. La sfârșitul concursului oprește **Contest**: revin macro-urile normale.

### Macro-urile de concurs implicite

| Tastă | Nume | Text |
|---|---|---|
| F1 | CQ | `CQ TEST {MYCALL} {MYCALL}` |
| F2 | Schimb | `{CALL} 5NN {NR}` |
| F3 | TU | `TU {MYCALL}` |
| F4 | (indicativul tău) | `{MYCALL}` |
| F5 | Indicativul lui | `{CALL}` |
| F6 | AGN? | `AGN?` |
| F7 | NR? | `NR?` |
| F8 | CALL? | `CL?` |
| Shift + F1 | NR | `{NR} {NR}` |
| Shift + F2 | 5NN | `5NN {NR}` |
| Shift + F3 | QRZ? | `QRZ? {MYCALL}` |
| Shift + F4 | R | `R` |
| Shift + F5 … F8 | (libere) | completează-le cum vrei |

## 14. DX Alert: afli când apare un DX

Aștepți o DXpediție sau o stație rară? Scrie-i indicativul în **DX Alert**, iar CWKey te anunță imediat ce o decodează, **oriunde în panorama skimmer-ului**.

![DX Alert: indicativul căutat](manual/en/v07-dxalert.png)

### Pas cu pas

1. Apasă **DX Alert** (sub cascadă sau în skimmer, lângă 48/96/192 kHz).
2. Se deschide o fereastră mică: scrie indicativul DX-ului (de exemplu `9A44A`) și apasă **OK**.
3. Butonul devine **galben** și arată **DX Alert 9A44A**.
4. Asigură-te că skimmer-ul e pornit (**Skimmer ON**): skimmer-ul e cel care caută DX-ul în bandă.
5. **Când CWKey decodează DX-ul** prima dată, oriunde în panoramă:
    - **butonul DX Alert clipește** galben;
    - în skimmer, **indicativul lui clipește** roșu și alb în **coloana indicativelor** (textul decodat nu clipește).
6. **Dublu-clic pe rândul lui**: stația merge pe DX și trece pe Decodare.
7. Dacă pornești și **Pile Up**, rândul Pile Up arată DX-ul și frecvența lui, iar 599-urile DX-ului însuși nu sunt numărate ca stații care cheamă.
8. Ca să schimbi DX-ul, apasă din nou **DX Alert** și scrie alt indicativ. Ca să-l oprești, șterge indicativul și apasă **OK**: butonul redevine gri.

Clipirea continuă cât DX-ul e auzit; dacă nu e decodat timp de două minute, se oprește, iar butonul rămâne galben fix.

![Indicativul DX-ului clipește în coloană](manual/en/v07-skimmer-pileup-b.png)

## 15. Emisie și macro-uri

Jos sunt tastele **F1–F8**, linia de text, caseta **Indicativ**, viteza **WPM**, **Log QSO** și **Stop**.

- **Linia de text**: scrie și apasă **Enter** ca să emiți.
- **Viteza**: săgețile **⌃ ⌄** de deasupra și de sub număr sau **rotița** pe caseta WPM: ±1 WPM la fiecare clic sau treaptă.
- **Esc** sau **Stop**: oprește emisia imediat.
- **F1…F8**: prima bancă. **Shift + F1…F8**: a doua bancă. Cu Shift apăsat, tastele arată numele din a doua bancă.
- Textul transmis curge cu **portocaliu** sub cel recepționat, sincron cu ce pleacă în eter. Clic dreapta pe linia portocalie o golește.

### Macro-urile normale implicite

| Tastă | Nume | Text |
|---|---|---|
| F1 | CQ | `CQ CQ DE {MYCALL} {MYCALL} K` |
| F2 | (indicativul tău) | `{MYCALL}` |
| F3 | 599 | `599 TU` |
| F4 | 73 | `TU 73 \|SK\|` |
| F5 | Răspuns | `{CALL} DE {MYCALL} {MYCALL} K` |
| F6 | Raport | `{CALL} DE {MYCALL} TNX FER CALL UR RST {RST} {RST} = OP {NAME} = HW? {CALL} DE {MYCALL} K` |
| F7 | AGN? | `AGN?` |
| F8 | QRZ? | `QRZ? DE {MYCALL} K` |
| Shift + F1 | TEST | `TEST {MYCALL} {MYCALL}` |
| Shift + F2 | Schimb | `{CALL} 5NN {NR}` |
| Shift + F3 | TU | `TU` |
| Shift + F4 | R | `R` |
| Shift + F5 | NR? | `NR?` |
| Shift + F6 | CALL? | `CL?` |
| Shift + F7 | QRL? | `QRL?` |
| Shift + F8 | Nume/QTH | `{CALL} DE {MYCALL} = NAME {NAME} = HW? {CALL} DE {MYCALL} KN` |

### Modificarea macro-urilor normale

![Fila Macro](manual/en/v07-macro.png)

1. Apasă fila **Macro**.
2. Fiecare rând are **numele** (ce citești pe tastă) și **textul** de trimis. În text vezi cuvintele reale: indicativul tău în loc de `{MYCALL}`, „«INDICATIV»” în loc de `{CALL}`, „«NUMĂR»” în loc de `{NR}`.
3. Ține apăsat **Shift** ca să vezi și să modifici a doua bancă.

![Fila Macro, a doua bancă](manual/en/v07-macro-shift.png)

4. Apasă **Salvează** ca să păstrezi modificările sau **Anulează** ca să lași totul cum era. În ambele cazuri revii la ecranul anterior.

Macro-urile de concurs se modifică în schimb în **⚙ › Contest** (capitolele 17–20).

### Ce poți scrie în macro-uri

| Scrii | Devine |
|---|---|
| `{MYCALL}` | indicativul tău |
| `{CALL}` | indicativul din caseta de jos |
| `{RST}` | raportul (de obicei 599) |
| `{NR}` | numărul de ordine din trei cifre (cu cifre scurte dacă sunt pornite, doar cu Contest pornit) |
| `{NAME}` | numele tău |
| `\|SK\|` `\|KN\|` `\|AR\|` `\|BT\|` | prosemne cu literele legate (la Flex doar AR și BT) |
| `>` | din acel punct **+2 WPM** |
| `<` | din acel punct **−2 WPM** |

![Viteza cu > și <](manual/en/ill-speed.png)

Cu `>` și `<` accelerezi sau încetinești o parte dintr-un macro; la sfârșit viteza revine la cea de bază. Exemplu: `5NN >TU<` trimite „5NN” cu viteza normală și „TU” cu 2 WPM mai repede.

### Un QSO obișnuit, pas cu pas

1. **Ascultă stația**: adu-o pe linia albastră (clic pe urmă sau dublu-clic în skimmer).
2. **Ia indicativul**: un clic pe indicativul portocaliu (sau dublu-clic pe cuvânt).
3. **Răspunde** cu **F5** (Răspuns). Dacă e pile-up, pornește întâi **XIT**.
4. **Trimite raportul** cu **F6** (Raport) sau, într-un QSO rapid, cu **F3** (599 TU).
5. **Înregistrează** cu **Ctrl + Enter** (Log QSO) și apasă **Log**.
6. **Încheie** cu **F4** (TU 73 SK).

## 16. Log QSO, Log4OM și DX cluster

### Log QSO

**Log QSO** (sau **Ctrl + Enter**) deschide fereastra QSO-ului, cu indicativul, frecvența, rapoartele, numele și orele. Verifică și apasă **Log**: QSO-ul ajunge în Log4OM (dacă e pornit) și se adaugă mereu în fișierul **Documente › CWKey › cwkey.adi**, pe care îl poate importa orice program de log. În modul Contest, QSO-ul se înregistrează singur la al treilea Enter.

![Log QSO](manual/en/logqso.png)

### Log4OM

CWKey vorbește cu Log4OM prin același protocol UDP ca **WSJT-X și JTDX**.

1. În Log4OM deschide **Settings › Program Configuration › Software Integration › Connections**.
2. Adaugă (dacă nu există deja) o conexiune **UDP inbound** de tip **JT_MESSAGE** pe portul **2237**, activeaz-o și salvează.
3. În CWKey › ⚙ › Log și actualizări lasă pornită **Trimitere UDP**, formatul „ca WSJT-X/JTDX”, adresa `127.0.0.1`, portul `2237`.

Indicativul pe care îl scrii sau pe care dai clic apare și în Log4OM, care caută stația. Cu alt program de log, alege formatul „text ADIF simplu” sau importă fișierul .adi.

### DX cluster pe cascadă

CWKey arată indicativele din **DX cluster** pe cascadă și pe panorama skimmer-ului, cu albastru deschis și ◆:

- **Cu Log4OM**: în setările de cluster din Log4OM activează **Cluster server**-ul intern și scrie portul lui în ⚙ › Skimmer și spoturi › DX cluster (implicit 7373, adresa `127.0.0.1`).
- **Cu un cluster din rețea**: scrie adresa nodului și portul telnet; autentificarea se face cu indicativul tău.

Butonul **Cluster** de sub cascadă pornește și oprește spoturile; ele rămân valabile 20 de minute. În sens invers, CWKey e și el un mic cluster: Log4OM și alte programe se pot conecta la `telnet://localhost:7300` și primesc stațiile din skimmer.

<div class="pb"></div>

# Partea 3 — Setările, stație cu stație

Butonul **⚙** din dreapta sus deschide setările. Sunt împărțite în **șapte file**, în această ordine: Stația, Conexiune, Afișare, Decodare, Skimmer și spoturi, Contest, Log și actualizări. Fereastra e dimensionată după fila cea mai mare și nu se derulează. Jos sunt **Salvează** (păstrează modificările) și **Anulează** (lasă totul cum era). Culorile se văd imediat în timp ce le alegi; Anulează le pune la loc.

**Fiecare capitol din această parte e pentru o stație** și enumeră toate setările, filă cu filă, așa cum se aplică la acea stație: citește doar capitolul stației tale. Pentru **Hermes Lite 2 / Thetis** și alte programe TCI, setările sunt cele de la SunSDR (capitolul 17), cu diferențele din capitolul 8.

## 17. Setări pentru SunSDR cu ExpertSDR3 (TCI)

Toate setările din ⚙ cu un SunSDR (SunSDR2 DX, PRO, QRP) legat prin TCI-ul din ExpertSDR3 (capitolul 4). Aceleași setări se aplică și la **Hermes Lite 2 / ANAN / Red Pitaya cu Thetis** și la **alte programe cu server TCI** (capitolul 8): acolo portul implicit e 50001, iar „Centrul ExpertSDR3” nu apare.

### Stația

![⚙ › Stația](manual/en/v07-set-station.png)

| Setare | Ce face | Implicit |
|---|---|---|
| **Lingua / Language / Idioma** | Automat (limba din installer sau a sistemului), Italiano, English, Español, Français, Русский, Deutsch sau Română. Se aplică de la următoarea pornire. | Automat |
| **Indicativul meu** | Indicativul tău: folosit în macro-uri pentru `{MYCALL}`, în log și la autentificarea în cluster. | — |
| **Zonele mele (CQ, ITU)** | Găsite din indicativ; schimbă-le doar dacă ești în altă zonă decât prefixul tău. | din indicativ |
| **Numele meu** | Folosit în macro-uri pentru `{NAME}`. | — |
| **Raport** | Folosit în macro-uri pentru `{RST}`. | 599 |

### Conexiune

![⚙ › Conexiune (SunSDR)](manual/en/v07-set-radio.png)

| Setare | Ce face | Implicit |
|---|---|---|
| **Tipul stației** | SunSDR cu ExpertSDR3 (TCI), SunSDR MB1, FlexRadio (SmartSDR), Icom IC-7610 / IC-7760 (USB), Hermes Lite 2 / ANAN / Red Pitaya (Thetis, TCI) sau Alt program cu server TCI. Rândurile de dedesubt se schimbă după stație. | SunSDR |
| **Adresă** | Unde rulează ExpertSDR3: `127.0.0.1` pe același PC, altfel IP-ul lui. | 127.0.0.1 |
| **Port** | Portul TCI, același ca în ExpertSDR3 › Options › TCI. | 40001 |
| **Receptor (TRX)** | Ce receptor ExpertSDR3 se folosește, numerotat ca în ExpertSDR3 (1 = primul, 2 = al doilea). | 1 |
| **Întârziere PTT → CW (ms)** | Așteptarea dintre trecerea pe emisie și primul element, pentru releele amplificatorului și ale antenei. | 30 |

### Afișare

![⚙ › Afișare](manual/en/v07-set-look.png)

| Setare | Ce face | Implicit |
|---|---|---|
| **Intensitatea cascadei** | Cât de luminoasă e cascada. Și cu Ctrl + rotiță pe cascadă. | 50 |
| **Albul semnalelor puternice** | Spre stânga, semnalele foarte puternice rămân verzi și nu orbesc. Și cu Shift + rotiță sau cursorul ☀. | 40 |
| **Zoom interfață** | Mărește toată fereastra: Automat, 100 %…250 %. Și cu Ctrl + „+”, Ctrl + „−”, Ctrl + 0. | Automat |
| **Font** | Fontul textului decodat, al listei skimmer-ului, al tastelor macro și al liniei de emisie. Unul monospațiat păstrează coloanele aliniate. | monospațiat |
| **Mărime decodare** | Mărimea textului decodat (8–48). | 15 |
| **Mărime skimmer** | Mărimea listei skimmer-ului (8–36). | 12 |
| **Mărime taste macro** | Mărimea etichetelor de pe F1–F8 (8–28). | 11 |
| **Culoarea textului** | Textul decodat și lista skimmer-ului: alb, verde, galben, chihlimbar și altele. Indicativele portocalii rămân portocalii. | alb |
| **Culoarea fundalului** | Fundalul ferestrei: negru, cărbune, gri închis, gri ardezie, gri mediu, albastru miez de noapte, albastru închis, bleumarin, verde-albăstrui, verde închis, verde de pădure, mov închis, vișiniu închis, maro închis. Transparența ◐ se aplică acestei culori. | negru |
| **Text mare** | O singură bifă pentru cine vede mai greu: litere și indicative mai mari și îngroșate, cascadă mai înaltă, textul de cel puțin 22 și skimmer-ul de cel puțin 16. | oprit |
| **Culori din logul meu** | Colorează indicativele după fișierul tău cwkey.adi (citit o dată la pornire; fiecare QSO înregistrat se adaugă imediat). | pornit |
| **Nelucrat niciodată** | Culoarea indicativelor noi. | verde |
| **Lucrat pe altă bandă** | Culoarea indicativelor deja lucrate pe altă bandă. | galben |
| **Dublură (banda asta)** | Culoarea indicativelor deja lucrate pe banda asta. | gri |

**Culorile se văd imediat**: când alegi o culoare, fereastra principală o ia pe loc, ca să vezi dacă îți place. **Salvează** o păstrează, **Anulează** (sau închiderea ferestrei) o pune la loc pe cea veche.

![Text mare](manual/en/v07-bigtext.png)

### Decodare

![⚙ › Decodare](manual/en/v07-set-decode.png)

| Setare | Ce face | Implicit |
|---|---|---|
| **Motor** | Bifat = **DeepCW** (rețea neurală, mult mai puține greșeli, circa 2 s întârziere). Nebifat = **clasic** (imediat, mai puțin robust). | DeepCW |
| **Pitch de la stație** | Citește pitch-ul din filtrul de recepție al ExpertSDR3 (sau Thetis) ori din pitch-ul CW al SmartSDR. Lasă-l pornit. | pornit |
| **Pitch CW (Hz)** | Pitch-ul folosit când „Pitch de la stație” e oprit (200–1500). | 600 |
| **Agățare automată** | Decodorul urmărește stația chiar decalată cu câteva zeci de Hz. Lasă-l pornit. | pornit |
| **Prag (clasic)** | Doar motorul clasic: sensibilitatea (0,25–0,75). | 0,45 |
| **Centrare automată (AFC)** | Mută VFO-ul ca semnalul să rămână pe pitch. Oprit: decodorul urmărește singur. Și cu butonul AFC. | oprit |
| **Viteză RX fixă (clasic)** | Doar clasic; 0 = automat. | 0 |
| **Schimbare de frecvență** | Golește ecranul când rotești butonul sau schimbi banda (cel puțin 300 Hz). | pornit |
| **Baza de date de indicative** | Fișierul MASTER.SCP, MASTER.DTA sau SCP.DB de folosit. Gol = cel din CWKey. Cu baza de date, indicativele cunoscute devin portocalii, iar skimmer-ul corectează indicativele greșite cu un punct sau o linie. | gol |

### Skimmer și spoturi

![⚙ › Skimmer și spoturi](manual/en/v07-set-skim.png)

| Setare | Ce face | Implicit |
|---|---|---|
| **Lățime de bandă** | 48, 96 sau 192 kHz. La fel ca butoanele din skimmer. | 48 kHz |
| **Prag de detecție (dB)** | Cât trebuie să iasă un semnal din zgomot ca să fie decodat (4–20). Mai mare = mai puține semnale slabe, mai puțin procesor. | 5 |
| **Semnale cu DeepCW** | Câte dintre cele mai puternice semnale se decodează cu rețeaua neurală (fiecare circa 0,6 % dintr-un nucleu). | 48 |
| **Spectru inversat** | Inversează I și Q, dacă spectrul sosește întors. | oprit |
| **Centrul ExpertSDR3** | „Permite CWKey să mute centrul panoramei”: pe banda skimmer-ului apare o mână, iar tragerea mută centrul ExpertSDR3, de exemplu ca skimmer-ul de 48 kHz să înceapă de la 14.000. VFO-ul nu se schimbă; un clic fără tragere acordează ca întotdeauna. Doar cu ExpertSDR3. | oprit |
| **Indicative decodate** | Unde se arată indicativele: doar în CWKey, doar în programul stației sau în ambele. | ambele |
| **Ultimul și penultimul 599** | Unde se arată săgețile 599: doar în CWKey, doar pe stație sau în ambele. | ambele |
| **Culoarea spoturilor** | Culoarea indicativelor pe panorama stației. Fontul și mărimea le stabilește programul stației. | verde |
| **Culoare ultimul 599** / **Culoare penultimul 599** | Culorile celor doi 599 pe panorama stației. | roșu / portocaliu |
| **Spoturi către programele de log** | Micul DX cluster al CWKey, server Telnet pe localhost. | pornit |
| **Port Telnet** | Portul acelui server. | 7300 |
| **Cluster** | Arată spoturile din DX cluster pe cascadă (și cu butonul Cluster). | oprit |
| **Adresă** (cluster) | `127.0.0.1` = Log4OM pe acest PC, sau adresa unui nod DX cluster. | 127.0.0.1 |
| **Port Telnet** (cluster) | Portul cluster-ului (Log4OM: portul Cluster server-ului lui). | 7373 |

Skimmer-ul **ascunde singur rândurile de zgomot**: când QRM-ul e citit ca litere la întâmplare (multe `*` și `<HH>` sau aproape doar E, I, T, S, H, N, 5), rândul nu se arată, ca lista să conțină doar stații reale.

### Contest

![⚙ › Contest](manual/en/v07-set-contest.png)

| Setare | Ce face | Implicit |
|---|---|---|
| **Număr de ordine** | Următorul număr trimis cu `{NR}`, din trei cifre (001…; după 999 devine 1000). Crește cu unu la fiecare QSO înregistrat cu Contest pornit. | 1 |
| **Concurs nou** | Butonul **Înapoi la 001** readuce numărul la 001. | — |
| **Cifre scurte** | În numărul de ordine 0 → T și 9 → N (007 → TT7). Doar pentru `{NR}` cu Contest pornit. 599 devine 5NN doar dacă îl scrii așa în macro. | pornit |
| **Macro-uri de concurs** | Două coloane: în stânga **F1–F8**, în dreapta **Shift + F1–F8** (⇧). Pentru fiecare tastă, numele și textul. Cu butonul Contest pornit, înlocuiesc macro-urile normale. | vezi capitolul 13 |
| **Adaugă în mesaj** | Butoanele **+ indicativul corespondentului** și **+ numărul de ordine** inserează „«INDICATIV»” sau „«NUMĂR»” unde scrii. | — |

Sub macro-uri e o amintire a fluxului: **Enter cu Contest pornit: F1 CQ, apoi F2 schimbul, apoi F3 TU și QSO-ul se înregistrează.** Apasă **Salvează** ca să păstrezi macro-urile.

### Log și actualizări

![⚙ › Log și actualizări](manual/en/v07-set-log.png)

| Setare | Ce face | Implicit |
|---|---|---|
| **Trimitere UDP** | Trimite QSO-ul programului de log (Log4OM). | pornit |
| **Format** | Ca WSJT-X/JTDX (Logged ADIF), ca WSJT-X (QSO Logged) sau text ADIF simplu. | WSJT-X/JTDX |
| **Adresă** | Unde rulează programul de log. | 127.0.0.1 |
| **Port UDP** | Portul conexiunii Log4OM. | 2237 |
| **Fișier ADIF** | Fișierul la care se adaugă fiecare QSO. Gol = Documente › CWKey › cwkey.adi. | gol |
| **Actualizări** | Caută pe GitHub o versiune nouă la pornire și la fiecare 2 ore. | pornit |
| **Jurnal pentru dezvoltator** | **Deschide folderul jurnalului** deschide folderul cu fișierele jurnal; **Copiază raportul** copiază în clipboard versiunea, sistemul, stația și ultimele rânduri din jurnal (capitolul 24). | — |
| **Arată din nou** | **Configurarea de la prima pornire…** redeschide fereastra de bun venit; **Fereastra de contribuție…** redeschide fereastra de contribuție. | — |

<div class="pb"></div>

## 18. Setări pentru SunSDR MB1

Toate setările din ⚙ cu SunSDR MB1: TCI-ul din ExpertSDR3 ca la celelalte SunSDR, plus portul CAT pentru amplificator (capitolul 5).

### Stația

![⚙ › Stația](manual/en/v07-set-station.png)

| Setare | Ce face | Implicit |
|---|---|---|
| **Lingua / Language / Idioma** | Automat (limba din installer sau a sistemului), Italiano, English, Español, Français, Русский, Deutsch sau Română. Se aplică de la următoarea pornire. | Automat |
| **Indicativul meu** | Indicativul tău: folosit în macro-uri pentru `{MYCALL}`, în log și la autentificarea în cluster. | — |
| **Zonele mele (CQ, ITU)** | Găsite din indicativ; schimbă-le doar dacă ești în altă zonă decât prefixul tău. | din indicativ |
| **Numele meu** | Folosit în macro-uri pentru `{NAME}`. | — |
| **Raport** | Folosit în macro-uri pentru `{RST}`. | 599 |

### Conexiune

![⚙ › Conexiune (SunSDR MB1)](manual/en/v07-set-mb1.png)

| Setare | Ce face | Implicit |
|---|---|---|
| **Tipul stației** | SunSDR cu ExpertSDR3 (TCI), SunSDR MB1, FlexRadio (SmartSDR), Icom IC-7610 / IC-7760 (USB), Hermes Lite 2 / ANAN / Red Pitaya (Thetis, TCI) sau Alt program cu server TCI. Rândurile de dedesubt se schimbă după stație. | SunSDR |
| **Adresă** | Unde rulează ExpertSDR3: `127.0.0.1` pe același PC, altfel IP-ul lui. | 127.0.0.1 |
| **Port** | Portul TCI, același ca în ExpertSDR3 › Options › TCI. | 40001 |
| **Receptor (TRX)** | Ce receptor ExpertSDR3 se folosește, numerotat ca în ExpertSDR3 (1 = primul, 2 = al doilea). | 1 |
| **Port CAT** | Pornește portul CAT Kenwood pentru amplificator. | pornit dacă ai ales MB1 la bun venit |
| **Port COM** | Portul serial al cablului spre amplificator. | COM1 |
| **Viteză (baud)** | 1200…115200, 8N1, fără control al fluxului. La fel ca amplificatorul. | 4800 |
| **Stație emulată** | TS-2000, TS-480, TS-590S sau TS-590SG. | TS-2000 |
| **Trimitere automată** | Trimite continuu frecvența de emisie (la fiecare jumătate de secundă și imediat la fiecare schimbare), fără să aștepte să fie întrebat. | pornit |
| **Întârziere PTT → CW (ms)** | Așteptarea dintre trecerea pe emisie și primul element, pentru releele amplificatorului și ale antenei. | 30 |

### Afișare

![⚙ › Afișare](manual/en/v07-set-look.png)

| Setare | Ce face | Implicit |
|---|---|---|
| **Intensitatea cascadei** | Cât de luminoasă e cascada. Și cu Ctrl + rotiță pe cascadă. | 50 |
| **Albul semnalelor puternice** | Spre stânga, semnalele foarte puternice rămân verzi și nu orbesc. Și cu Shift + rotiță sau cursorul ☀. | 40 |
| **Zoom interfață** | Mărește toată fereastra: Automat, 100 %…250 %. Și cu Ctrl + „+”, Ctrl + „−”, Ctrl + 0. | Automat |
| **Font** | Fontul textului decodat, al listei skimmer-ului, al tastelor macro și al liniei de emisie. Unul monospațiat păstrează coloanele aliniate. | monospațiat |
| **Mărime decodare** | Mărimea textului decodat (8–48). | 15 |
| **Mărime skimmer** | Mărimea listei skimmer-ului (8–36). | 12 |
| **Mărime taste macro** | Mărimea etichetelor de pe F1–F8 (8–28). | 11 |
| **Culoarea textului** | Textul decodat și lista skimmer-ului: alb, verde, galben, chihlimbar și altele. Indicativele portocalii rămân portocalii. | alb |
| **Culoarea fundalului** | Fundalul ferestrei: negru, cărbune, gri închis, gri ardezie, gri mediu, albastru miez de noapte, albastru închis, bleumarin, verde-albăstrui, verde închis, verde de pădure, mov închis, vișiniu închis, maro închis. Transparența ◐ se aplică acestei culori. | negru |
| **Text mare** | O singură bifă pentru cine vede mai greu: litere și indicative mai mari și îngroșate, cascadă mai înaltă, textul de cel puțin 22 și skimmer-ul de cel puțin 16. | oprit |
| **Culori din logul meu** | Colorează indicativele după fișierul tău cwkey.adi (citit o dată la pornire; fiecare QSO înregistrat se adaugă imediat). | pornit |
| **Nelucrat niciodată** | Culoarea indicativelor noi. | verde |
| **Lucrat pe altă bandă** | Culoarea indicativelor deja lucrate pe altă bandă. | galben |
| **Dublură (banda asta)** | Culoarea indicativelor deja lucrate pe banda asta. | gri |

**Culorile se văd imediat**: când alegi o culoare, fereastra principală o ia pe loc, ca să vezi dacă îți place. **Salvează** o păstrează, **Anulează** (sau închiderea ferestrei) o pune la loc pe cea veche.

![Text mare](manual/en/v07-bigtext.png)

### Decodare

![⚙ › Decodare](manual/en/v07-set-decode.png)

| Setare | Ce face | Implicit |
|---|---|---|
| **Motor** | Bifat = **DeepCW** (rețea neurală, mult mai puține greșeli, circa 2 s întârziere). Nebifat = **clasic** (imediat, mai puțin robust). | DeepCW |
| **Pitch de la stație** | Citește pitch-ul din filtrul de recepție al ExpertSDR3 (sau Thetis) ori din pitch-ul CW al SmartSDR. Lasă-l pornit. | pornit |
| **Pitch CW (Hz)** | Pitch-ul folosit când „Pitch de la stație” e oprit (200–1500). | 600 |
| **Agățare automată** | Decodorul urmărește stația chiar decalată cu câteva zeci de Hz. Lasă-l pornit. | pornit |
| **Prag (clasic)** | Doar motorul clasic: sensibilitatea (0,25–0,75). | 0,45 |
| **Centrare automată (AFC)** | Mută VFO-ul ca semnalul să rămână pe pitch. Oprit: decodorul urmărește singur. Și cu butonul AFC. | oprit |
| **Viteză RX fixă (clasic)** | Doar clasic; 0 = automat. | 0 |
| **Schimbare de frecvență** | Golește ecranul când rotești butonul sau schimbi banda (cel puțin 300 Hz). | pornit |
| **Baza de date de indicative** | Fișierul MASTER.SCP, MASTER.DTA sau SCP.DB de folosit. Gol = cel din CWKey. Cu baza de date, indicativele cunoscute devin portocalii, iar skimmer-ul corectează indicativele greșite cu un punct sau o linie. | gol |

### Skimmer și spoturi

![⚙ › Skimmer și spoturi](manual/en/v07-set-skim.png)

| Setare | Ce face | Implicit |
|---|---|---|
| **Lățime de bandă** | 48, 96 sau 192 kHz. La fel ca butoanele din skimmer. | 48 kHz |
| **Prag de detecție (dB)** | Cât trebuie să iasă un semnal din zgomot ca să fie decodat (4–20). Mai mare = mai puține semnale slabe, mai puțin procesor. | 5 |
| **Semnale cu DeepCW** | Câte dintre cele mai puternice semnale se decodează cu rețeaua neurală (fiecare circa 0,6 % dintr-un nucleu). | 48 |
| **Spectru inversat** | Inversează I și Q, dacă spectrul sosește întors. | oprit |
| **Centrul ExpertSDR3** | „Permite CWKey să mute centrul panoramei”: pe banda skimmer-ului apare o mână, iar tragerea mută centrul ExpertSDR3, de exemplu ca skimmer-ul de 48 kHz să înceapă de la 14.000. VFO-ul nu se schimbă; un clic fără tragere acordează ca întotdeauna. Doar cu ExpertSDR3. | oprit |
| **Indicative decodate** | Unde se arată indicativele: doar în CWKey, doar în programul stației sau în ambele. | ambele |
| **Ultimul și penultimul 599** | Unde se arată săgețile 599: doar în CWKey, doar pe stație sau în ambele. | ambele |
| **Culoarea spoturilor** | Culoarea indicativelor pe panorama stației. Fontul și mărimea le stabilește programul stației. | verde |
| **Culoare ultimul 599** / **Culoare penultimul 599** | Culorile celor doi 599 pe panorama stației. | roșu / portocaliu |
| **Spoturi către programele de log** | Micul DX cluster al CWKey, server Telnet pe localhost. | pornit |
| **Port Telnet** | Portul acelui server. | 7300 |
| **Cluster** | Arată spoturile din DX cluster pe cascadă (și cu butonul Cluster). | oprit |
| **Adresă** (cluster) | `127.0.0.1` = Log4OM pe acest PC, sau adresa unui nod DX cluster. | 127.0.0.1 |
| **Port Telnet** (cluster) | Portul cluster-ului (Log4OM: portul Cluster server-ului lui). | 7373 |

Skimmer-ul **ascunde singur rândurile de zgomot**: când QRM-ul e citit ca litere la întâmplare (multe `*` și `<HH>` sau aproape doar E, I, T, S, H, N, 5), rândul nu se arată, ca lista să conțină doar stații reale.

### Contest

![⚙ › Contest](manual/en/v07-set-contest.png)

| Setare | Ce face | Implicit |
|---|---|---|
| **Număr de ordine** | Următorul număr trimis cu `{NR}`, din trei cifre (001…; după 999 devine 1000). Crește cu unu la fiecare QSO înregistrat cu Contest pornit. | 1 |
| **Concurs nou** | Butonul **Înapoi la 001** readuce numărul la 001. | — |
| **Cifre scurte** | În numărul de ordine 0 → T și 9 → N (007 → TT7). Doar pentru `{NR}` cu Contest pornit. 599 devine 5NN doar dacă îl scrii așa în macro. | pornit |
| **Macro-uri de concurs** | Două coloane: în stânga **F1–F8**, în dreapta **Shift + F1–F8** (⇧). Pentru fiecare tastă, numele și textul. Cu butonul Contest pornit, înlocuiesc macro-urile normale. | vezi capitolul 13 |
| **Adaugă în mesaj** | Butoanele **+ indicativul corespondentului** și **+ numărul de ordine** inserează „«INDICATIV»” sau „«NUMĂR»” unde scrii. | — |

Sub macro-uri e o amintire a fluxului: **Enter cu Contest pornit: F1 CQ, apoi F2 schimbul, apoi F3 TU și QSO-ul se înregistrează.** Apasă **Salvează** ca să păstrezi macro-urile.

### Log și actualizări

![⚙ › Log și actualizări](manual/en/v07-set-log.png)

| Setare | Ce face | Implicit |
|---|---|---|
| **Trimitere UDP** | Trimite QSO-ul programului de log (Log4OM). | pornit |
| **Format** | Ca WSJT-X/JTDX (Logged ADIF), ca WSJT-X (QSO Logged) sau text ADIF simplu. | WSJT-X/JTDX |
| **Adresă** | Unde rulează programul de log. | 127.0.0.1 |
| **Port UDP** | Portul conexiunii Log4OM. | 2237 |
| **Fișier ADIF** | Fișierul la care se adaugă fiecare QSO. Gol = Documente › CWKey › cwkey.adi. | gol |
| **Actualizări** | Caută pe GitHub o versiune nouă la pornire și la fiecare 2 ore. | pornit |
| **Jurnal pentru dezvoltator** | **Deschide folderul jurnalului** deschide folderul cu fișierele jurnal; **Copiază raportul** copiază în clipboard versiunea, sistemul, stația și ultimele rânduri din jurnal (capitolul 24). | — |
| **Arată din nou** | **Configurarea de la prima pornire…** redeschide fereastra de bun venit; **Fereastra de contribuție…** redeschide fereastra de contribuție. | — |

<div class="pb"></div>

## 19. Setări pentru FlexRadio (SmartSDR)

Toate setările din ⚙ cu un FlexRadio seria 6000 sau 8000 și SmartSDR (capitolul 6).

### Stația

![⚙ › Stația](manual/en/v07-set-station.png)

| Setare | Ce face | Implicit |
|---|---|---|
| **Lingua / Language / Idioma** | Automat (limba din installer sau a sistemului), Italiano, English, Español, Français, Русский, Deutsch sau Română. Se aplică de la următoarea pornire. | Automat |
| **Indicativul meu** | Indicativul tău: folosit în macro-uri pentru `{MYCALL}`, în log și la autentificarea în cluster. | — |
| **Zonele mele (CQ, ITU)** | Găsite din indicativ; schimbă-le doar dacă ești în altă zonă decât prefixul tău. | din indicativ |
| **Numele meu** | Folosit în macro-uri pentru `{NAME}`. | — |
| **Raport** | Folosit în macro-uri pentru `{RST}`. | 599 |

### Conexiune

![⚙ › Conexiune (FlexRadio)](manual/en/v07-set-flex.png)

| Setare | Ce face | Implicit |
|---|---|---|
| **Tipul stației** | SunSDR cu ExpertSDR3 (TCI), SunSDR MB1, FlexRadio (SmartSDR), Icom IC-7610 / IC-7760 (USB), Hermes Lite 2 / ANAN / Red Pitaya (Thetis, TCI) sau Alt program cu server TCI. Rândurile de dedesubt se schimbă după stație. | SunSDR |
| **Adresa stației** | Gol = CWKey găsește stația în rețea. Scrie IP-ul doar dacă nu e găsită. | gol |
| **Port** | Portul API-ului SmartSDR. | 4992 |
| **Slice** | Automat (cel cu TX) sau un slice fix, de la A la H. | Automat |
| **Canal DAX** | Canalul DAX pentru audio; skimmer-ul folosește DAX IQ cu același număr (1–4). Cu doi operatori pe aceeași stație, fiecare pe al lui. | 1 |
| **Întârziere PTT → CW (ms)** | La Flex întârzierea se setează în SmartSDR: Settings › Radio Setup › TX › TX Delay. | în SmartSDR |

### Afișare

![⚙ › Afișare](manual/en/v07-set-look.png)

| Setare | Ce face | Implicit |
|---|---|---|
| **Intensitatea cascadei** | Cât de luminoasă e cascada. Și cu Ctrl + rotiță pe cascadă. | 50 |
| **Albul semnalelor puternice** | Spre stânga, semnalele foarte puternice rămân verzi și nu orbesc. Și cu Shift + rotiță sau cursorul ☀. | 40 |
| **Zoom interfață** | Mărește toată fereastra: Automat, 100 %…250 %. Și cu Ctrl + „+”, Ctrl + „−”, Ctrl + 0. | Automat |
| **Font** | Fontul textului decodat, al listei skimmer-ului, al tastelor macro și al liniei de emisie. Unul monospațiat păstrează coloanele aliniate. | monospațiat |
| **Mărime decodare** | Mărimea textului decodat (8–48). | 15 |
| **Mărime skimmer** | Mărimea listei skimmer-ului (8–36). | 12 |
| **Mărime taste macro** | Mărimea etichetelor de pe F1–F8 (8–28). | 11 |
| **Culoarea textului** | Textul decodat și lista skimmer-ului: alb, verde, galben, chihlimbar și altele. Indicativele portocalii rămân portocalii. | alb |
| **Culoarea fundalului** | Fundalul ferestrei: negru, cărbune, gri închis, gri ardezie, gri mediu, albastru miez de noapte, albastru închis, bleumarin, verde-albăstrui, verde închis, verde de pădure, mov închis, vișiniu închis, maro închis. Transparența ◐ se aplică acestei culori. | negru |
| **Text mare** | O singură bifă pentru cine vede mai greu: litere și indicative mai mari și îngroșate, cascadă mai înaltă, textul de cel puțin 22 și skimmer-ul de cel puțin 16. | oprit |
| **Culori din logul meu** | Colorează indicativele după fișierul tău cwkey.adi (citit o dată la pornire; fiecare QSO înregistrat se adaugă imediat). | pornit |
| **Nelucrat niciodată** | Culoarea indicativelor noi. | verde |
| **Lucrat pe altă bandă** | Culoarea indicativelor deja lucrate pe altă bandă. | galben |
| **Dublură (banda asta)** | Culoarea indicativelor deja lucrate pe banda asta. | gri |

**Culorile se văd imediat**: când alegi o culoare, fereastra principală o ia pe loc, ca să vezi dacă îți place. **Salvează** o păstrează, **Anulează** (sau închiderea ferestrei) o pune la loc pe cea veche.

![Text mare](manual/en/v07-bigtext.png)

### Decodare

![⚙ › Decodare](manual/en/v07-set-decode.png)

| Setare | Ce face | Implicit |
|---|---|---|
| **Motor** | Bifat = **DeepCW** (rețea neurală, mult mai puține greșeli, circa 2 s întârziere). Nebifat = **clasic** (imediat, mai puțin robust). | DeepCW |
| **Pitch de la stație** | Citește pitch-ul din filtrul de recepție al ExpertSDR3 (sau Thetis) ori din pitch-ul CW al SmartSDR. Lasă-l pornit. | pornit |
| **Pitch CW (Hz)** | Pitch-ul folosit când „Pitch de la stație” e oprit (200–1500). | 600 |
| **Agățare automată** | Decodorul urmărește stația chiar decalată cu câteva zeci de Hz. Lasă-l pornit. | pornit |
| **Prag (clasic)** | Doar motorul clasic: sensibilitatea (0,25–0,75). | 0,45 |
| **Centrare automată (AFC)** | Mută VFO-ul ca semnalul să rămână pe pitch. Oprit: decodorul urmărește singur. Și cu butonul AFC. | oprit |
| **Viteză RX fixă (clasic)** | Doar clasic; 0 = automat. | 0 |
| **Schimbare de frecvență** | Golește ecranul când rotești butonul sau schimbi banda (cel puțin 300 Hz). | pornit |
| **Baza de date de indicative** | Fișierul MASTER.SCP, MASTER.DTA sau SCP.DB de folosit. Gol = cel din CWKey. Cu baza de date, indicativele cunoscute devin portocalii, iar skimmer-ul corectează indicativele greșite cu un punct sau o linie. | gol |

### Skimmer și spoturi

![⚙ › Skimmer și spoturi](manual/en/v10-set-skim-flex.png)

| Setare | Ce face | Implicit |
|---|---|---|
| **Lățime de bandă** | 48, 96 sau 192 kHz. La fel ca butoanele din skimmer. | 48 kHz |
| **Prag de detecție (dB)** | Cât trebuie să iasă un semnal din zgomot ca să fie decodat (4–20). Mai mare = mai puține semnale slabe, mai puțin procesor. | 5 |
| **Semnale cu DeepCW** | Câte dintre cele mai puternice semnale se decodează cu rețeaua neurală (fiecare circa 0,6 % dintr-un nucleu). | 48 |
| **Spectru inversat** | Inversează I și Q, dacă spectrul sosește întors. | oprit |
| **Indicative decodate** | Unde se arată indicativele: doar în CWKey, doar în programul stației sau în ambele. | ambele |
| **Ultimul și penultimul 599** | Unde se arată săgețile 599: doar în CWKey, doar pe stație sau în ambele. | ambele |
| **Culoarea spoturilor** | Culoarea indicativelor pe panorama stației. Fontul și mărimea le stabilește programul stației. | verde |
| **Culoare ultimul 599** / **Culoare penultimul 599** | Culorile celor doi 599 pe panorama stației. | roșu / portocaliu |
| **Spoturi către programele de log** | Micul DX cluster al CWKey, server Telnet pe localhost. | pornit |
| **Port Telnet** | Portul acelui server. | 7300 |
| **Cluster** | Arată spoturile din DX cluster pe cascadă (și cu butonul Cluster). | oprit |
| **Adresă** (cluster) | `127.0.0.1` = Log4OM pe acest PC, sau adresa unui nod DX cluster. | 127.0.0.1 |
| **Port Telnet** (cluster) | Portul cluster-ului (Log4OM: portul Cluster server-ului lui). | 7373 |

Skimmer-ul **ascunde singur rândurile de zgomot**: când QRM-ul e citit ca litere la întâmplare (multe `*` și `<HH>` sau aproape doar E, I, T, S, H, N, 5), rândul nu se arată, ca lista să conțină doar stații reale.

### Contest

![⚙ › Contest](manual/en/v07-set-contest.png)

| Setare | Ce face | Implicit |
|---|---|---|
| **Număr de ordine** | Următorul număr trimis cu `{NR}`, din trei cifre (001…; după 999 devine 1000). Crește cu unu la fiecare QSO înregistrat cu Contest pornit. | 1 |
| **Concurs nou** | Butonul **Înapoi la 001** readuce numărul la 001. | — |
| **Cifre scurte** | În numărul de ordine 0 → T și 9 → N (007 → TT7). Doar pentru `{NR}` cu Contest pornit. 599 devine 5NN doar dacă îl scrii așa în macro. | pornit |
| **Macro-uri de concurs** | Două coloane: în stânga **F1–F8**, în dreapta **Shift + F1–F8** (⇧). Pentru fiecare tastă, numele și textul. Cu butonul Contest pornit, înlocuiesc macro-urile normale. | vezi capitolul 13 |
| **Adaugă în mesaj** | Butoanele **+ indicativul corespondentului** și **+ numărul de ordine** inserează „«INDICATIV»” sau „«NUMĂR»” unde scrii. | — |

Sub macro-uri e o amintire a fluxului: **Enter cu Contest pornit: F1 CQ, apoi F2 schimbul, apoi F3 TU și QSO-ul se înregistrează.** Apasă **Salvează** ca să păstrezi macro-urile.

### Log și actualizări

![⚙ › Log și actualizări](manual/en/v07-set-log.png)

| Setare | Ce face | Implicit |
|---|---|---|
| **Trimitere UDP** | Trimite QSO-ul programului de log (Log4OM). | pornit |
| **Format** | Ca WSJT-X/JTDX (Logged ADIF), ca WSJT-X (QSO Logged) sau text ADIF simplu. | WSJT-X/JTDX |
| **Adresă** | Unde rulează programul de log. | 127.0.0.1 |
| **Port UDP** | Portul conexiunii Log4OM. | 2237 |
| **Fișier ADIF** | Fișierul la care se adaugă fiecare QSO. Gol = Documente › CWKey › cwkey.adi. | gol |
| **Actualizări** | Caută pe GitHub o versiune nouă la pornire și la fiecare 2 ore. | pornit |
| **Jurnal pentru dezvoltator** | **Deschide folderul jurnalului** deschide folderul cu fișierele jurnal; **Copiază raportul** copiază în clipboard versiunea, sistemul, stația și ultimele rânduri din jurnal (capitolul 24). | — |
| **Arată din nou** | **Configurarea de la prima pornire…** redeschide fereastra de bun venit; **Fereastra de contribuție…** redeschide fereastra de contribuție. | — |

<div class="pb"></div>

## 20. Setări pentru Icom IC-7610 / IC-7760

Toate setările din ⚙ cu un Icom IC-7610 sau IC-7760 legat prin USB (capitolul 7).

### Stația

![⚙ › Stația](manual/en/v07-set-station.png)

| Setare | Ce face | Implicit |
|---|---|---|
| **Lingua / Language / Idioma** | Automat (limba din installer sau a sistemului), Italiano, English, Español, Français, Русский, Deutsch sau Română. Se aplică de la următoarea pornire. | Automat |
| **Indicativul meu** | Indicativul tău: folosit în macro-uri pentru `{MYCALL}`, în log și la autentificarea în cluster. | — |
| **Zonele mele (CQ, ITU)** | Găsite din indicativ; schimbă-le doar dacă ești în altă zonă decât prefixul tău. | din indicativ |
| **Numele meu** | Folosit în macro-uri pentru `{NAME}`. | — |
| **Raport** | Folosit în macro-uri pentru `{RST}`. | 599 |

### Conexiune

![⚙ › Conexiune (Icom)](manual/en/v08-set-icom.png)

| Setare | Ce face | Implicit |
|---|---|---|
| **Tipul stației** | SunSDR cu ExpertSDR3 (TCI), SunSDR MB1, FlexRadio (SmartSDR), Icom IC-7610 / IC-7760 (USB), Hermes Lite 2 / ANAN / Red Pitaya (Thetis, TCI) sau Alt program cu server TCI. Rândurile de dedesubt se schimbă după stație. | SunSDR |
| **Port USB** | **Automat**: CWKey încearcă porturile COM și îl folosește pe cel la care răspunde stația (găsește singur viteza și adresa CI-V). Sau alege portul COM al cablului CI-V. | Automat |
| **Întârziere PTT → CW (ms)** | La Icom întârzierea se setează în stație (BK-IN Delay). | în stație |

### Afișare

![⚙ › Afișare](manual/en/v07-set-look.png)

| Setare | Ce face | Implicit |
|---|---|---|
| **Intensitatea cascadei** | Cât de luminoasă e cascada. Și cu Ctrl + rotiță pe cascadă. | 50 |
| **Albul semnalelor puternice** | Spre stânga, semnalele foarte puternice rămân verzi și nu orbesc. Și cu Shift + rotiță sau cursorul ☀. | 40 |
| **Zoom interfață** | Mărește toată fereastra: Automat, 100 %…250 %. Și cu Ctrl + „+”, Ctrl + „−”, Ctrl + 0. | Automat |
| **Font** | Fontul textului decodat, al listei skimmer-ului, al tastelor macro și al liniei de emisie. Unul monospațiat păstrează coloanele aliniate. | monospațiat |
| **Mărime decodare** | Mărimea textului decodat (8–48). | 15 |
| **Mărime skimmer** | Mărimea listei skimmer-ului (8–36). | 12 |
| **Mărime taste macro** | Mărimea etichetelor de pe F1–F8 (8–28). | 11 |
| **Culoarea textului** | Textul decodat și lista skimmer-ului: alb, verde, galben, chihlimbar și altele. Indicativele portocalii rămân portocalii. | alb |
| **Culoarea fundalului** | Fundalul ferestrei: negru, cărbune, gri închis, gri ardezie, gri mediu, albastru miez de noapte, albastru închis, bleumarin, verde-albăstrui, verde închis, verde de pădure, mov închis, vișiniu închis, maro închis. Transparența ◐ se aplică acestei culori. | negru |
| **Text mare** | O singură bifă pentru cine vede mai greu: litere și indicative mai mari și îngroșate, cascadă mai înaltă, textul de cel puțin 22 și skimmer-ul de cel puțin 16. | oprit |
| **Culori din logul meu** | Colorează indicativele după fișierul tău cwkey.adi (citit o dată la pornire; fiecare QSO înregistrat se adaugă imediat). | pornit |
| **Nelucrat niciodată** | Culoarea indicativelor noi. | verde |
| **Lucrat pe altă bandă** | Culoarea indicativelor deja lucrate pe altă bandă. | galben |
| **Dublură (banda asta)** | Culoarea indicativelor deja lucrate pe banda asta. | gri |

**Culorile se văd imediat**: când alegi o culoare, fereastra principală o ia pe loc, ca să vezi dacă îți place. **Salvează** o păstrează, **Anulează** (sau închiderea ferestrei) o pune la loc pe cea veche.

![Text mare](manual/en/v07-bigtext.png)

### Decodare

![⚙ › Decodare](manual/en/v07-set-decode.png)

| Setare | Ce face | Implicit |
|---|---|---|
| **Motor** | Bifat = **DeepCW** (rețea neurală, mult mai puține greșeli, circa 2 s întârziere). Nebifat = **clasic** (imediat, mai puțin robust). | DeepCW |
| **Pitch de la stație** | Citește pitch-ul din filtrul de recepție al ExpertSDR3 (sau Thetis) ori din pitch-ul CW al SmartSDR. Lasă-l pornit. | pornit |
| **Pitch CW (Hz)** | Pitch-ul folosit când „Pitch de la stație” e oprit (200–1500). | 600 |
| **Agățare automată** | Decodorul urmărește stația chiar decalată cu câteva zeci de Hz. Lasă-l pornit. | pornit |
| **Prag (clasic)** | Doar motorul clasic: sensibilitatea (0,25–0,75). | 0,45 |
| **Centrare automată (AFC)** | Mută VFO-ul ca semnalul să rămână pe pitch. Oprit: decodorul urmărește singur. Și cu butonul AFC. | oprit |
| **Viteză RX fixă (clasic)** | Doar clasic; 0 = automat. | 0 |
| **Schimbare de frecvență** | Golește ecranul când rotești butonul sau schimbi banda (cel puțin 300 Hz). | pornit |
| **Baza de date de indicative** | Fișierul MASTER.SCP, MASTER.DTA sau SCP.DB de folosit. Gol = cel din CWKey. Cu baza de date, indicativele cunoscute devin portocalii, iar skimmer-ul corectează indicativele greșite cu un punct sau o linie. | gol |

### Skimmer și spoturi

![⚙ › Skimmer și spoturi](manual/en/v10-set-skim-icom.png)

| Setare | Ce face | Implicit |
|---|---|---|
| **Lățime de bandă** | 48, 96 sau 192 kHz. La fel ca butoanele din skimmer. | 48 kHz |
| **Prag de detecție (dB)** | Cât trebuie să iasă un semnal din zgomot ca să fie decodat (4–20). Mai mare = mai puține semnale slabe, mai puțin procesor. | 5 |
| **Semnale cu DeepCW** | Câte dintre cele mai puternice semnale se decodează cu rețeaua neurală (fiecare circa 0,6 % dintr-un nucleu). | 48 |
| **Spectru inversat** | Inversează I și Q, dacă spectrul sosește întors. | oprit |
| **Indicative decodate** | Unde se arată indicativele: doar în CWKey, doar în programul stației sau în ambele. | ambele |
| **Ultimul și penultimul 599** | Unde se arată săgețile 599: doar în CWKey, doar pe stație sau în ambele. | ambele |
| **Culoarea spoturilor** | Culoarea indicativelor pe panorama stației. Fontul și mărimea le stabilește programul stației. | verde |
| **Culoare ultimul 599** / **Culoare penultimul 599** | Culorile celor doi 599 pe panorama stației. | roșu / portocaliu |
| **Spoturi către programele de log** | Micul DX cluster al CWKey, server Telnet pe localhost. | pornit |
| **Port Telnet** | Portul acelui server. | 7300 |
| **Cluster** | Arată spoturile din DX cluster pe cascadă (și cu butonul Cluster). | oprit |
| **Adresă** (cluster) | `127.0.0.1` = Log4OM pe acest PC, sau adresa unui nod DX cluster. | 127.0.0.1 |
| **Port Telnet** (cluster) | Portul cluster-ului (Log4OM: portul Cluster server-ului lui). | 7373 |

Skimmer-ul **ascunde singur rândurile de zgomot**: când QRM-ul e citit ca litere la întâmplare (multe `*` și `<HH>` sau aproape doar E, I, T, S, H, N, 5), rândul nu se arată, ca lista să conțină doar stații reale.

La Icom spoturile rămân doar în CWKey: stația nu le afișează, așa că alegerile pentru panorama stației nu au efect.

### Contest

![⚙ › Contest](manual/en/v07-set-contest.png)

| Setare | Ce face | Implicit |
|---|---|---|
| **Număr de ordine** | Următorul număr trimis cu `{NR}`, din trei cifre (001…; după 999 devine 1000). Crește cu unu la fiecare QSO înregistrat cu Contest pornit. | 1 |
| **Concurs nou** | Butonul **Înapoi la 001** readuce numărul la 001. | — |
| **Cifre scurte** | În numărul de ordine 0 → T și 9 → N (007 → TT7). Doar pentru `{NR}` cu Contest pornit. 599 devine 5NN doar dacă îl scrii așa în macro. | pornit |
| **Macro-uri de concurs** | Două coloane: în stânga **F1–F8**, în dreapta **Shift + F1–F8** (⇧). Pentru fiecare tastă, numele și textul. Cu butonul Contest pornit, înlocuiesc macro-urile normale. | vezi capitolul 13 |
| **Adaugă în mesaj** | Butoanele **+ indicativul corespondentului** și **+ numărul de ordine** inserează „«INDICATIV»” sau „«NUMĂR»” unde scrii. | — |

Sub macro-uri e o amintire a fluxului: **Enter cu Contest pornit: F1 CQ, apoi F2 schimbul, apoi F3 TU și QSO-ul se înregistrează.** Apasă **Salvează** ca să păstrezi macro-urile.

### Log și actualizări

![⚙ › Log și actualizări](manual/en/v07-set-log.png)

| Setare | Ce face | Implicit |
|---|---|---|
| **Trimitere UDP** | Trimite QSO-ul programului de log (Log4OM). | pornit |
| **Format** | Ca WSJT-X/JTDX (Logged ADIF), ca WSJT-X (QSO Logged) sau text ADIF simplu. | WSJT-X/JTDX |
| **Adresă** | Unde rulează programul de log. | 127.0.0.1 |
| **Port UDP** | Portul conexiunii Log4OM. | 2237 |
| **Fișier ADIF** | Fișierul la care se adaugă fiecare QSO. Gol = Documente › CWKey › cwkey.adi. | gol |
| **Actualizări** | Caută pe GitHub o versiune nouă la pornire și la fiecare 2 ore. | pornit |
| **Jurnal pentru dezvoltator** | **Deschide folderul jurnalului** deschide folderul cu fișierele jurnal; **Copiază raportul** copiază în clipboard versiunea, sistemul, stația și ultimele rânduri din jurnal (capitolul 24). | — |
| **Arată din nou** | **Configurarea de la prima pornire…** redeschide fereastra de bun venit; **Fereastra de contribuție…** redeschide fereastra de contribuție. | — |

<div class="pb"></div>
# Partea 4 — Mai mult

## 21. Fereastra transparentă, culoarea fundalului și zoom-ul

![CWKey transparent peste panoramă (simulat)](manual/en/ill-trasparenza.png)

CWKey e făcut să stea **peste** ExpertSDR3, SmartSDR sau Thetis fără să le ascundă.

- **Culoarea fundalului**: implicit **negru**. Alegi dintre 14 culori închise în ⚙ › Afișare; o vezi imediat.
- **◐**: reglează **transparența** fundalului, pe culoarea aleasă. Clic: un pas (15 %) mai transparent; după minim revine la opac. Rotița pe ◐: mai mult sau mai puțin transparent. Textul, literele și butoanele rămân pline.
- **📌**: ține fereastra **mereu deasupra** (albastru = pornit).
- **Zoom**: ține **Ctrl** și apasă **+** ca să mărești totul, **−** ca să micșorezi, **0** ca să revii la normal (pe Mac și **Cmd**). Sau ⚙ › Afișare › Zoom interfață.

Poziția și mărimea ferestrei sunt reținute.

## 22. Scurtături și mouse

| Tastă sau gest | Ce face |
|---|---|
| F1…F8 | macro-urile din prima bancă (cu Contest pornit: macro-urile de concurs) |
| Shift + F1…F8 | macro-urile din a doua bancă |
| Enter în linia de text | trimite textul scris |
| Enter în caseta Indicativ (Contest pornit) | CQ, apoi schimbul, apoi TU și înregistrare |
| Esc | oprește emisia |
| Ctrl + Enter | Log QSO |
| Ctrl + Del | golește ecranul de decodare |
| Ctrl + „+” / „−” / 0 | mărește / micșorează / mărime normală |
| Clic pe cascadă | stația merge pe acel semnal |
| Rotița pe cascadă | viteza (Ctrl: intensitatea, Shift: albul) |
| Clic pe eticheta XIT | XIT pornit / oprit |
| Săgețile ⌃ ⌄ sau rotița pe XIT | ±10 Hz (Shift + rotiță: ±1 Hz) |
| Clic dreapta pe XIT | schimbă semnul split-ului |
| Săgețile ⌃ ⌄ sau rotița pe WPM | ±1 WPM |
| Clic pe panorama skimmer-ului | ascultă pe VFO A |
| Clic dreapta pe panoramă | emisie în split pe VFO B |
| Rotița pe panoramă | zoom |
| Clic pe rândul Pile Up | emisie pe frecvența „următorul” |
| Dublu-clic pe un rând din skimmer | merge pe acea stație și deschide Decodare |
| Clic pe un indicativ portocaliu | îl copiază în caseta Indicativ |
| Dublu-clic pe un cuvânt | îl verifică cu cty.dat și îl copiază dacă e indicativ |
| Clic dreapta pe linia TX portocalie | golește istoricul emisiei |
| Rotița sau clic pe ◐ | transparența fundalului |

## 23. Probleme frecvente

- **SunSDR sau MB1: bulina rămâne gri**: TCI-ul din ExpertSDR3 nu e activat sau adresa și portul din ⚙ › Conexiune sunt greșite (portul trebuie să fie același ca în ExpertSDR3, de obicei 40001). Cu două PC-uri verifică și firewall-ul.
- **Bulina e portocalie**: stația nu e pe CW sau ExpertSDR3 încă nu și-a trimis starea.
- **Nu se decodează nimic**: semnalul trebuie să fie aproape de linia albastră. Salvează audio-ul cu **● Rec** și trimite-l.
- **Literele vin cu întârziere**: normal cu DeepCW (circa 2 s). Pentru răspuns imediat alege motorul clasic.
- **Primul punct e tăiat la emisie**: mărește **Întârziere PTT → CW** (la Flex, TX Delay din SmartSDR).
- **Skimmer-ul încetinește PC-ul**: folosește 48 kHz, ridică pragul de detecție sau scade numărul de semnale cu DeepCW.
- **O stație pe care o aud lipsește din skimmer**: poate fi sub pragul de detecție sau e o baliză ori un rând repetat fără indicativ (capitolul 11). Oprește Doar CQ și Doar noi.
- **MB1: amplificatorul nu schimbă banda**: vezi capitolul 5, „Dacă nu merge”.
- **QSO-ul nu ajunge în Log4OM**: verifică în Log4OM conexiunea UDP 2237 JT_MESSAGE și în CWKey „Trimitere UDP”. QSO-ul e oricum în fișierul .adi.
- **Nu apar indicative din cluster**: Cluster server-ul din Log4OM pornit, portul din ⚙ și butonul **Cluster** pornit.
- **Nu apar spoturi în programul stației**: în ⚙ › Skimmer și spoturi alege stația sau „ambele” și ține skimmer-ul pornit.
- **Contest: numărul de ordine nu crește**: crește doar după înregistrare, cu Contest pornit (al treilea Enter sau Log QSO).
- **Contest: pleacă alte macro-uri**: cu Contest pornit se folosesc macro-urile din ⚙ › Contest; oprește Contest pentru cele normale.
- **DX Alert nu clipește**: skimmer-ul trebuie să fie pornit, iar DX-ul să fie în banda urmărită (48/96/192 kHz).
- **Programul e în engleză, dar vreau română**: alege Română în ⚙ › Stația și repornește.
- **Thetis: bulina rămâne gri**: serverul TCI din Thetis nu e pornit sau portul nu se potrivește (Thetis folosește implicit **50001**). Cu două PC-uri, serverul trebuie să asculte pe adresa de rețea, iar firewall-ul de pe PC-ul cu Thetis să permită portul.
- **Thetis: bulina e verde, dar cascada e goală**: Thetis nu trimite audio prin TCI. E nevoie de **Thetis 2.10.3.13** sau mai nou, cu **emulate ExpertSDR3** bifat (capitolul 8). Jurnalul spune „niciun audio de la Thetis”.
- **Thetis: skimmer-ul e gol**: Thetis nu trimite fluxul IQ prin TCI (aceeași versiune minimă). Jurnalul spune „niciun flux IQ”.
- **Thetis: indicativele din skimmer sunt pe frecvențe greșite**: dacă sunt în oglindă, bifează **Spectru inversat** în ⚙ › Skimmer și spoturi. Dacă sunt toate decalate cu aceeași valoare și folosești CTUN în Thetis, adu panorama înapoi pe VFO.
- **Flex: bulina gri**: SmartSDR e deschis și conectat? Încearcă să scrii IP-ul stației în ⚙. Verifică firewall-ul (capitolul 6).
- **Flex: bulina verde, dar cascada și skimmer-ul goale**: firewall-ul blochează UDP. Urmează pasul 2 din capitolul 6.
- **Flex: macro-urile nu emit**: pornește break-in și verifică slice-ul cu TX.
- **Flex: fără audio**: canalul DAX e ocupat; închide SmartSDR DAX sau folosește canalul 2.
- **Flex cu doi operatori: un CWKey oprește decodarea celuilalt**: cele două valori **Canal DAX** din ⚙ trebuie să fie diferite și să se potrivească cu DAX IQ-ul celor două panadapter-e din SmartSDR (capitolul 6).
- **Icom: bulina gri, „negăsit pe porturile COM”**: cablul în mufa bună ([USB 1] la IC-7610, [USB B] a controller-ului la IC-7760), „USB Driver” Icom instalat, niciun alt program (log, WSJT-X…) nu ține ocupat portul COM. Încearcă să alegi portul COM de mână în ⚙.
- **Icom: frecvența e corectă, dar nu decodează și skimmer-ul e gol**: lipsește IQ-ul. Cablul USB 3.0 în mufa [USB 2] (IC-7610) sau [USB] a modulului RF (IC-7760), un port USB 3.0 al PC-ului fără hub, „USB I/Q Package” instalat, **HDSDR închis** (capitolul 7).
- **Icom: macro-urile nu emit**: pune **BK-IN** pe SEMI sau FULL și verifică dacă stația e pe CW.
- **macOS spune că aplicația e deteriorată**: folosește `xattr -cr /Applications/CWKey.app` (capitolul 2).

## 24. Raportarea unei probleme și trimiterea fișierului jurnal

Cel mai rapid mod de a rezolva o problemă este să trimiți **fișierul jurnal** al CWKey, un fișier text în care CWKey scrie tot ce se întâmplă cu stația.

| Sistem | Folder | Fișier |
|---|---|---|
| Windows | `C:\Users\<nume>\Documents\CWKey` | **cwkey-log_…txt** |
| macOS | `~/Documents/CWKey` | **cwkey-log_…txt** |
| Linux | `~/Documents/CWKey` (sau folderul personal) | **cwkey-log_…txt** |

La fiecare pornire CWKey deschide un jurnal nou, cu **indicativul, stația, data și ora** în nume, de exemplu `cwkey-log_YO7SY_Thetis_2026-12-06_2030.txt`: cine îl primește știe imediat al cui e și de când. CWKey păstrează **ultimele 10** și le șterge pe cele mai vechi.

Nu trebuie să-l cauți: în **⚙ › Log și actualizări** apasă **Deschide folderul jurnalului**; cel mai nou e cel cu data și ora cea mai recentă.

1. **Reprodu problema**, ca să ajungă în jurnal.
2. Ține mouse-ul pe **bulină** și notează mesajul.
3. În ⚙ › Log și actualizări apasă **Copiază raportul**: versiunea, sistemul, stația și ultimele rânduri din jurnal ajung în clipboard. Lipește-le (Ctrl + V) într-un mesaj.
4. **Închide CWKey** și atașează **cel mai nou jurnal**. Pentru limba română și partea Hermes Lite 2 / Thetis: tichet la <https://github.com/Augustin-Daniel/CWKey/issues> sau mesaj către YO7SY. Pentru restul programului: tichet la <https://github.com/IZ0JNY/CWKey/issues> sau mesaj către IZ0JNY.
5. Scrie **stația** (SunSDR2 DX, MB1, FLEX-8600, IC-7610, IC-7760, Hermes Lite 2…), **programul stației și versiunea lui** (de exemplu Thetis 2.10.3.14), **sistemul** (Windows 11, macOS…), **versiunea CWKey** (la ©) și **ce ai făcut** înainte de problemă.

## 25. Contribuție voluntară

CWKey este **gratuit pentru toți** și s-a născut din pasiunea pentru CW. Dacă îți place și îl folosești des, te rog să te gândești la o mică contribuție pentru dezvoltatorul lui, IZ0JNY: chiar și un gest mic îl ajută să crească.

<div class="donate"><a class="pp free" href="https://paypal.me/IZ0JNY">Contribuie cu PayPal (cât dorești)</a></div>

În program, aceeași fereastră se deschide din **©** (credite) și din **⚙ › Log și actualizări › Fereastra de contribuție…**

Jos în fereastra de contribuție și în credite e lista **Susținătorilor**, cei care au contribuit deja: mulțumim! Lista e și în fereastra de bun venit, iar CWKey o actualizează singur de pe GitHub la fiecare pornire.

![Credite](manual/en/v09-credits.png)

Mulțumesc! 73 de IZ0JNY.

---

CWKey este software liber (GNU GPL 3.0) și vine fără nicio garanție. Dezvoltat de IZ0JNY cu IC8TEM (părți din IP-TRX-CTRL). Versiunea în limba română și suportul Hermes Lite 2 / Thetis: YO7SY cu Claude (Anthropic). DeepCW este de e04 (licență MIT, <https://github.com/e04/web-deep-cw-decoder>). cty.dat este de AD1C (<https://www.country-files.com>). Imaginile marcate „simulat” sunt reconstituiri ale interfeței: indicativele și versiunile sunt exemple.
