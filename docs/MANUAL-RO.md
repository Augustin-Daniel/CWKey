# CWKey — Manual de utilizare

**Decodor, skimmer și keyer CW pentru SunSDR (TCI), FlexRadio (SmartSDR) și Hermes Lite 2 / ANAN / Red Pitaya (Thetis, TCI)**

Versiunea 0.7.0 (fost SunKey) · Dezvoltat de IZ0JNY cu IC8TEM · Decodare DeepCW de e04 · Versiunea în limba română și suportul Hermes Lite 2: YO7SY cu Claude (Anthropic) · Licență GNU GPL 3.0 · <https://github.com/IZ0JNY/HF-Sun-SDR>

![CWKey decodând](manual/en/decode.png)

*Capturile de ecran din acest manual sunt din interfața în limba engleză: butoanele și setările se află în aceleași locuri și în versiunea în română.*

<div class="toc" markdown="1">

**Cuprins**

1. Ce este CWKey
2. Cum se conectează: schema
3. Instalare
4. Prima configurare cu un SunSDR
5. FlexRadio (SmartSDR): configurare și diferențe
6. **Hermes Lite 2, ANAN și Red Pitaya cu Thetis (TCI)**
7. Setările (⚙) una câte una
8. Ecranul Decodare: fiecare buton
9. **Cum mărești textul și schimbi culorile**
10. Cascada
11. Indicativul: dublu-clic, clic pe portocaliu, caseta
12. Skimmer-ul: fiecare buton
13. Pile-up și split: XIT și săgețile 599
14. Spoturi pe panorama ExpertSDR3, Thetis sau SmartSDR
15. Emisie și macro-uri
16. Un QSO complet, pas cu pas
17. Log4OM: indicativ și Log QSO
18. DX cluster pe cascadă
19. Baza de indicative (SCP) și cty.dat
20. Fereastra transparentă peste programul stației
21. Actualizări și credite
22. Scurtături de tastatură
23. Probleme și soluții
24. Raportarea unei probleme și trimiterea jurnalului
25. Fă-mi cinste cu o cafea

</div>

<div class="pb"></div>

## 1. Ce este CWKey

CWKey (numit **SunKey** până la versiunea 0.5) este un program CW ușor, care lucrează cu trei familii de stații:

- **SunSDR** și celelalte stații comandate de **ExpertSDR3** (de exemplu MB1), legate prin **TCI**;
- **FlexRadio seriile 6000 și 8000** (FLEX-6400, 6500, 6600, 6700, FLEX-8400, 8600 și Aurora) cu **SmartSDR v3 sau v4**, legate prin **API-ul SmartSDR** în rețea;
- **Hermes Lite 2**, **ANAN**, **Red Pitaya** și celelalte stații OpenHPSDR comandate de **Thetis**, legate prin serverul **TCI din Thetis** (de la versiunea 0.7.0). La fel merge și cu alte programe care au server TCI, ca deskHPSDR, piHPSDR sau Quisk.

Stația se alege în **⚙ › Stația**. În toate cazurile nu ai nevoie de cabluri audio, plăci de sunet virtuale, porturi seriale sau CAT. Într-o fereastră mică, ce poate sta transparentă peste panorama stației, ai:

- **decodarea** semnalului pe care îl asculți, cu rețeaua neurală **DeepCW** sau cu un decodor clasic;
- o **cascadă orizontală** cu literele sub semne și indicativele lângă semnale;
- **skimmer-ul**, care decodează în același timp toate semnalele CW din banda vizibilă;
- **keyer-ul** cu 16 macro-uri, o linie pentru scris de mână și **XIT** pentru pile-up;
- **spoturi** cu indicative și „599” direct pe panorama ExpertSDR3, Thetis sau SmartSDR;
- **Log QSO** către Log4OM (cum face JTDX) și într-un fișier ADIF.

CWKey **nu îți schimbă niciodată singur receptorul**: citește pitch-ul de la stație, iar decodorul urmărește singur stația. Stația se mută doar când îi ceri (clic pe cascadă sau în skimmer, XIT, AFC).

### Cum decodează DeepCW

![Cum lucrează DeepCW](manual/en/ill-deepcw.png)

DeepCW (de e04) nu cronometrează punctele și liniile ca decodoarele clasice: transformă audio-ul într-o imagine (spectrogramă), iar o rețea neurală o „citește”. De aceea greșește mult mai rar la zgomot, QSB, manipulare manuală neregulată și stații apropiate. Prețul este o întârziere de circa **2 secunde**: ultimele litere apar întâi gri și devin albe când sunt sigure. Dacă preferi un răspuns imediat, treci pe motorul **clasic** în ⚙.

## 2. Cum se conectează: schema

Aceasta este schema cu un **SunSDR**. Cu un **FlexRadio**, SmartSDR ia locul ExpertSDR3, iar API-ul de rețea ia locul TCI: schema e în capitolul 5. Cu un **Hermes Lite 2** sau altă stație OpenHPSDR, **Thetis** ia locul ExpertSDR3 și legătura rămâne TCI, doar pe portul **50001** (capitolul 6). Log4OM, cluster-ul și fișierul ADIF funcționează la fel cu toate stațiile.

![Conexiunile cu un SunSDR](manual/en/ill-schema.png)

- **ExpertSDR3 ↔ CWKey (TCI, portul 40001)**: singura legătură de care ai cu adevărat nevoie. Aduce audio-ul de recepție, fluxul IQ pentru skimmer, frecvența, modul și pitch-ul. În sens invers, CWKey trimite CW-ul de transmis, split-ul (XIT) și spoturile de desenat pe panoramă.
- **CWKey → Log4OM (UDP 2237)**: opțional. Trimite indicativul cu care lucrezi și QSO-urile înregistrate, cu același protocol ca WSJT-X și JTDX.
- **Log4OM → CWKey (telnet 7373)**: opțional. Spoturile din DX cluster apar pe cascadă.
- **CWKey → alte programe (telnet localhost:7300)**: opțional. CWKey funcționează ca un mic DX cluster cu stațiile găsite de skimmer.
- **cwkey.adi**: fiecare QSO înregistrat ajunge și în acest fișier, în Documente › CWKey.

## 3. Instalare

Descarcă totul de pe pagina **Releases** a proiectului.

### Windows 10 și 11 (64 de biți)

Pentru Windows există un singur fișier, **CWKey-Setup.exe**: installerul. Întâi întreabă limba (italiană, engleză sau română), care este și limba programului. Creează iconița din meniul Start și, dacă vrei, una pe desktop, și instalează și acest manual.

Programul nu are semnătură digitală, așa că Windows SmartScreen poate spune „Windows a protejat computerul”. Alege **Mai multe informații** și apoi **Executare oricum**.

Baza de indicative (SCP.DB) și lista de prefixe (cty.dat) sunt incluse: nu mai trebuie descărcat nimic.

**Dacă aveai SunKey**: installerul CWKey îl înlocuiește. Setările, macro-urile și logul ADIF rămân cum erau și le regăsești la prima pornire.

### Linux (x86_64)

1. Descarcă **CWKey-x86_64.AppImage**.
2. Fă-l executabil: clic dreapta › Proprietăți › Permisiuni › „Permite executarea”, sau într-un terminal `chmod +x CWKey-x86_64.AppImage`.
3. Dublu-clic pe el.

### macOS (Apple Silicon și Intel)

1. Descarcă **CWKey-macOS-AppleSilicon.zip** pentru Mac-urile cu cip Apple (M1, M2, M3 sau M4) sau **CWKey-macOS-Intel.zip** pentru Mac-urile Intel. Dacă nu ești sigur: meniul Apple › **Despre acest Mac**, uită-te la „Cip” (Apple M…) sau „Procesor” (Intel).
2. Dezarhivează și trage **CWKey** în Aplicații.
3. Aplicația nu e semnată de Apple, așa că prima dată macOS o blochează și poate spune că e „deteriorată”. Nu este: e carantina macOS. Deschide Terminal (Aplicații › Utilitare › Terminal), scrie această comandă și apasă Return:
    `xattr -cr /Applications/CWKey.app`
4. Pornește CWKey. Dacă tot apare un avertisment, mergi în **Setări sistem › Confidențialitate și securitate** și apasă jos **Deschide oricum**.

ExpertSDR3, Thetis și SmartSDR rulează pe Windows. Pe Linux și macOS, CWKey se conectează prin rețea: la PC-ul cu Windows pe care rulează ExpertSDR3 sau Thetis (pasul 3 din capitolul 4, respectiv capitolul 6) ori direct la FlexRadio (capitolul 5).

## 4. Prima configurare cu un SunSDR

Fă acești pași o singură dată, prima oară când folosești CWKey. Durează cam cinci minute. **Dacă ai un FlexRadio**, fă în locul pașilor 1–3 pașii din capitolul 5 (inclusiv firewall-ul Windows). **Dacă ai un Hermes Lite 2, ANAN sau Red Pitaya cu Thetis**, fă în locul lor pașii din capitolul 6. Apoi revino aici de la pasul 4: restul e la fel.

### Pasul 1 — Pornește TCI în ExpertSDR3

1. În ExpertSDR3 deschide **Options › TCI**.
2. Activează serverul TCI (**Enable**). Portul implicit este **40001** (în versiunile mai noi de ExpertSDR3 poate fi **50001**): scrie în CWKey portul pe care îl vezi acolo.
3. Dacă CWKey va rula pe alt calculator, TCI trebuie să accepte conexiuni din rețea: notează adresa IP a PC-ului cu ExpertSDR3 (de exemplu `192.168.1.20`).

### Pasul 2 — Pune stația pe CW

Alege modul **CW** (CWU sau CWL) și un filtru CW obișnuit. CWKey citește singur frecvența, modul și **pitch-ul**; pitch-ul vine din centrul filtrului de recepție al ExpertSDR3.

### Pasul 3 — Pornește CWKey și verifică bulina

La prima pornire, CWKey se conectează singur la `127.0.0.1:40001`, adică la ExpertSDR3 de pe același PC. Uită-te la **bulina** din stânga sus:

| Bulina | Ce înseamnă | Ce faci |
|---|---|---|
| **verde** | stația e conectată și pe CW | nimic, totul e în regulă |
| **portocalie** | conectată, dar nu e pe CW (sau încă aștept starea) | pune stația pe CW |
| **roșie** | emiți | — |
| **gri** | neconectată | verifică TCI și, cu două PC-uri, adresa IP și firewall-ul |

Dacă ExpertSDR3 e pe alt PC, deschide **⚙**, scrie la **Conexiune TCI** adresa IP de la pasul 1, apoi **Salvează**.

### Pasul 4 — Scrie datele tale

Deschide **⚙** (dreapta sus) și completează secțiunea **Operator**: **indicativul**, **numele**, **raportul** (de obicei 599) și **numărul de ordine** pentru concursuri. Macro-urile le folosesc în locul lui `{MYCALL}`, `{NAME}`, `{RST}` și `{NR}`. Apasă **Salvează**.

### Pasul 5 — Încearcă decodarea

Acordează pe o stație CW și pune-o pe **linia albastră** a cascadei: cu butonul din ExpertSDR3 sau cu **un clic pe urmă** în cascada CWKey. După câteva secunde textul apare dedesubt. Sus vezi viteza (WPM), raportul linie/punct și raportul semnal/zgomot.

### Pasul 6 — Încearcă emisia (cu grijă)

Folosește putere mică sau o sarcină artificială. Scrie `TEST` în linia de jos și apasă **Enter**: stația trece pe emisie, iar textul curge cu portocaliu pe măsură ce pleacă. **Esc** sau **Stop** o opresc imediat. Dacă amplificatorul sau releul antenei comută târziu, mărește **Întârziere PTT → CW** în ⚙ (implicit 30 ms).

### Pasul 7 — (opțional) Log4OM și DX cluster

Dacă folosești Log4OM, urmează capitolul 17 pentru indicativ și Log QSO și capitolul 18 pentru spoturile din cluster. Fără Log4OM, QSO-urile tale se salvează oricum în `Documente\CWKey\cwkey.adi`.

### Pasul 8 — Așază fereastra

Redimensionează fereastra și pune-o peste panorama ExpertSDR3. **◐** reglează transparența fundalului, iar **📌** o ține mereu deasupra (capitolul 20). Poziția și mărimea sunt reținute.

## 5. FlexRadio (SmartSDR): configurare și diferențe

De la versiunea 0.6, CWKey lucrează și cu **FlexRadio seriile 6000 și 8000** (FLEX-6400, 6500, 6600, 6700, FLEX-8400, 8600 și Aurora) cu **SmartSDR v3 sau v4**. Vorbește cu stația prin rețea, prin **API-ul SmartSDR** (portul 4992). Decodarea, skimmer-ul, macro-urile, spoturile, Log QSO și restul manualului se aplică și la Flex; mai jos sunt configurarea și puținele diferențe.

![Cum se conectează CWKey la un FlexRadio](manual/en/ill-schema-flex.png)

Procedurile de mai jos sunt cele testate pe un **FLEX-8600** cu **SmartSDR v4.2**.

### Pasul 1 — Pregătește SmartSDR

1. Pornește stația și deschide **SmartSDR** (sau folosește **Maestro**). Trebuie să rămână deschis: CWKey nu e o stație completă, se „leagă” de stația SmartSDR sau Maestro și lucrează pe slice-urile ei.
2. Pune pe **CW** slice-ul pe care vrei să-l folosești. De obicei e cel cu **TX**: în SmartSDR eticheta TX a acelui slice e **roșie**.
3. Pornește **break-in** (QSK sau semi break-in) în panoul CW din SmartSDR. CWKey emite cu **CWX**-ul stației, iar fără break-in CWX nu manipulează emițătorul.
4. Setează în SmartSDR **pitch-ul CW** preferat: CWKey îl citește de acolo.

Nu ai nevoie de programul **SmartSDR DAX** și nici de cabluri sau plăci de sunet: CWKey cere stației fluxurile audio și IQ direct prin rețea. De fapt, dacă SmartSDR DAX e deschis, poate ține ocupat **canalul DAX 1**: închide-l sau alege în ⚙ canalul DAX **2** (pasul 3).

### Pasul 2 — Permite CWKey în firewall-ul Windows (obligatoriu)

Acest pas e **obligatoriu** pe PC-ul cu Windows pe care rulează CWKey. Audio-ul și IQ-ul de la Flex vin prin **UDP**, iar când rețeaua Windows e setată ca **Publică**, firewall-ul le blochează: bulina se face verde, dar cascada și skimmer-ul rămân goale.

![Permiterea CWKey în firewall-ul Windows (simulat)](manual/en/ill-firewall.png)

1. Găsește unde e **CWKey.exe**: clic dreapta pe iconița CWKey (desktop sau meniul Start) › **Deschide locația fișierului**. Lasă folderul deschis.
2. Apasă **Start**, scrie **Permiteți o aplicație prin Paravanul de protecție Windows** și deschide-l.
3. Apasă **Modificare setări** (sunt necesare drepturi de administrator).
4. Apasă **Permiteți altă aplicație…** › **Răsfoire…**, alege **CWKey.exe** din folderul de la punctul 1 și apasă **Adăugare**.
5. Găsește **CWKey** în listă și bifează **ambele** căsuțe: **Privată** și **Publică**.
6. Apasă **OK** și **repornește CWKey**.

Dacă la prima pornire Windows afișează singur „Paravanul de protecție Windows Defender a blocat unele caracteristici”, bifează rețelele private **și** publice și apasă **Se permite accesul**: același rezultat.

### Pasul 3 — Alege stația în CWKey

Deschide **⚙** și la **Stația › Tipul stației** alege **FlexRadio (SmartSDR)**. Rândurile TCI dispar și apar cele SmartSDR:

![Setările cu un FlexRadio](manual/en/settings-flex.png)

| Setare | La ce folosește |
|---|---|
| **Adresa stației** | Las-o **goală**: CWKey găsește singur stația în rețeaua de acasă (descoperire automată). Scrie adresa IP (o vezi în fereastra de alegere a stației din SmartSDR) doar dacă stația e în altă rețea sau nu e găsită. |
| **Port** | **4992**, portul API-ului SmartSDR. Nu-l schimba. |
| **Slice** | **Automat** urmărește slice-ul cu TX: dacă muți TX pe alt slice în SmartSDR, CWKey îl urmează. Sau alege un slice fix, de la A la H. |
| **Canal DAX** | Canalul DAX pe care CWKey primește audio-ul slice-ului. Skimmer-ul folosește DAX IQ cu același număr (1–4). Dacă canalul 1 e ținut de programul SmartSDR DAX sau de alt program (de exemplu WSJT-X), folosește **2**. |

Derulează până jos în fereastra ⚙ și apasă **Salvează**: fără Salvează modificările nu se aplică.

### Pasul 4 — Verifică bulina

| Bulina | Ce înseamnă la Flex | Ce faci |
|---|---|---|
| **gri** | stația nu e găsită sau SmartSDR nu răspunde | verifică dacă SmartSDR e deschis, adresa din ⚙ și firewall-ul (pasul 2) |
| **portocalie** | conectat la SmartSDR, dar slice-ul nu e pe CW (sau CWKey încă așteaptă stația) | pune slice-ul pe CW |
| **verde** | conectat și slice-ul e pe CW | totul e în regulă |
| **roșie** | emiți | — |

**Ține mouse-ul pe bulină**: indicația îți spune motivul (de exemplu „stație găsită”, slice-ul urmărit sau ultima eroare).

### Pasul 5 — Încearcă recepția și skimmer-ul

1. Acordează în SmartSDR o stație CW: urma apare în cascada CWKey, cu textul decodat dedesubt.
2. Deschide fila **Skimmer**: skimmer-ul folosește **DAX IQ** al panadapter-ului din SmartSDR și e **centrat pe centrul panadapter-ului SmartSDR**, nu pe frecvența slice-ului. Dacă muți panadapter-ul, skimmer-ul se mută cu el.
3. Alege lățimea în **⚙ › Skimmer (flux IQ) › Lățime de bandă**: **48, 96 sau 192 kHz**. Noua lățime se aplică imediat ce apeși **Salvează**.

Dacă, cu bulina verde, cascada sau skimmer-ul rămân goale, întoarce-te la pasul 2 (firewall) și verifică canalul DAX (pasul 3).

### Pasul 6 — Încearcă emisia

Folosește putere mică sau o sarcină artificială, scrie `TEST` în linia de jos și apasă **Enter**. Dacă stația nu emite, verifică în SmartSDR:

- **break-in** e pornit în panoul CW (pasul 1);
- slice-ul cu **TX roșu** e cel urmărit de CWKey;
- în **Settings › Radio Setup › TX**: **TX Inhibit** e oprit, iar intrările de interblocare (**TX REQ**) nu țin emisia blocată, de exemplu un amplificator oprit, dar legat la interblocare;
- **puterea RF** nu e la zero.

Întârzierea dintre PTT și primul element se setează în SmartSDR, **Settings › Radio Setup › TX › TX Delay**.

### Pasul 7 — Indicativul și macro-urile

Scrie indicativul în **⚙ › Operator** și apasă **Salvează**: macro-urile și fila Macro folosesc imediat noul indicativ.

### Jurnalul: cwkey-log.txt

CWKey scrie tot ce se întâmplă cu stația (stație găsită, slice urmărit, fluxuri audio și IQ, pachete primite, erori) în **Documente › CWKey › cwkey-log.txt**. Dacă ceva nu merge, acesta e fișierul de trimis împreună cu raportul: capitolul 24 explică cum.

### Ce e diferit la Flex

| Funcție | SunSDR (ExpertSDR3) | FlexRadio (SmartSDR) |
|---|---|---|
| Legătura | TCI, portul 40001 | API SmartSDR, portul 4992, stația găsită automat |
| Audio pentru decodor | fluxul audio TCI | flux DAX prin rețea (fără programul DAX) |
| Skimmer | fluxul IQ TCI | DAX IQ al panadapter-ului slice-ului (48, 96 sau 192 kHz) |
| Emisie | keyer-ul ExpertSDR3 | **CWX**-ul stației, cu break-in pornit în SmartSDR |
| Pitch | din filtrul de recepție | din pitch-ul CW al SmartSDR |
| XIT / split | VFO B = VFO A + decalaj, SPLIT pornit | **XIT-ul slice-ului**: emisia rămâne pe același slice |
| Întârziere PTT → CW | în ⚙ CWKey | în SmartSDR: Settings › Radio Setup › TX › **TX Delay** |
| Prosemne legate | toate (`\|SK\|`, `\|KN\|`, `\|AR\|`, `\|BT\|`) | doar `\|AR\|` și `\|BT\|`; `\|SK\|` și `\|KN\|` pleacă drept litere separate |
| Spoturi și 599 | pe panorama ExpertSDR3 | pe panadapter-ul SmartSDR |

Dacă ceva nu funcționează, ține mouse-ul pe bulină ca să citești motivul și trimite fișierul **cwkey-log.txt** cu raportul (capitolul 24).

## 6. Hermes Lite 2, ANAN și Red Pitaya cu Thetis (TCI)

De la versiunea 0.7.0, CWKey lucrează și cu stațiile **OpenHPSDR**: **Hermes Lite 2** (HL2 și HL2+), **ANAN** (Apache Labs) și **Red Pitaya** (cu firmware compatibil HPSDR). CWKey nu comandă stația direct: o comandă **Thetis**, iar CWKey se leagă la **serverul TCI din Thetis**, exact ca la un SunSDR cu ExpertSDR3. Așa poți folosi în continuare Thetis cu tot ce are (panoramă, filtre, AGC, emisie), iar CWKey adaugă decodarea, skimmer-ul și macro-urile.

> ⚠️ Partea Thetis **nu a fost încă probată pe o stație reală**: a fost probată cu un server TCI simulat care se comportă ca Thetis. Dacă ceva nu merge, trimite jurnalul (capitolul 24).

### Ce îți trebuie

- **Thetis 2.10.3.13 sau mai nou**. Abia de la această versiune Thetis trimite prin TCI **audio-ul** (pentru decodor), **fluxul IQ** (pentru skimmer) și acceptă **macro-urile CW** (pentru emisie). Cu versiunile mai vechi, TCI din Thetis face doar comanda stației, fără audio și IQ.
- Pentru Hermes Lite 2 se folosește de obicei versiunea de Thetis adaptată pentru HL2 (de exemplu cea întreținută de MI0BOT). Verifică în istoricul ei de versiuni că include audio și IQ prin TCI.
- Thetis și CWKey pot fi pe același PC (cel mai simplu) sau pe PC-uri diferite din aceeași rețea.

**Un singur program comandă stația.** Protocolul OpenHPSDR permite un singur program „stăpân” pe HL2: acela este Thetis. CWKey nu vorbește direct cu HL2, ci doar cu Thetis, deci nu se ceartă cu el.

### Pasul 1 — Pornește serverul TCI în Thetis

1. În Thetis deschide **Setup** și caută secțiunea **TCI Server**. În versiunile recente e la **Setup › Serial/Network/Midi CAT › Network**; denumirea exactă poate diferi puțin de la o versiune la alta.
2. Bifează pornirea serverului TCI. Portul implicit al Thetis este **50001**. Dacă pe același PC rulează și alt server TCI pe 50001 (de exemplu ExpertSDR3 nou), alege alt port, de exemplu 50051.
3. Bifează opțiunea **emulate ExpertSDR3** (în engleză „TCI emulate ExpertSDR3”). În instalările noi de la Thetis 2.10.3.14 e deja bifată. Cu ea, Thetis se poartă ca ExpertSDR3, iar programele TCI (inclusiv CWKey) primesc tot ce așteaptă.
4. Dacă CWKey rulează pe alt PC, serverul TCI din Thetis trebuie să asculte pe adresa de rețea a PC-ului (nu doar pe `127.0.0.1`). Notează adresa IP a PC-ului cu Thetis.

### Pasul 2 — Pune stația pe CW

În Thetis alege modul **CWU** sau **CWL** și un filtru CW obișnuit. CWKey citește frecvența și modul prin TCI. Pitch-ul îl ia din **centrul filtrului de recepție** anunțat de Thetis sau, dacă nu se poate, din centrul filtrului văzut în audio. Ține bifat **⚙ › Decodor › Pitch de la stație**.

### Pasul 3 — Alege stația în CWKey

Deschide **⚙** și la **Stația › Tipul stației** alege **Hermes Lite 2 / ANAN / Red Pitaya (Thetis, TCI)**. Titlul secțiunii devine **Conexiune TCI (Thetis › Setup › Network › TCI Server)**, iar portul trece singur pe **50001**.

| Setare | La ce folosește |
|---|---|
| **Adresă** | `127.0.0.1` dacă Thetis e pe același PC, altfel adresa IP de la pasul 1. |
| **Port** | Portul serverului TCI din Thetis: **50001** sau cel ales de tine. |
| **Receptor (TRX)** | **0** pentru RX1 din Thetis, **1** pentru RX2. |

Apasă **Salvează**. Bulina are aceleași culori ca la SunSDR (capitolul 4, pasul 3).

### Pasul 4 — Încearcă recepția și skimmer-ul

1. Acordează o stație CW în Thetis: urma apare în cascada CWKey, cu textul decodat dedesubt.
2. Deschide fila **Skimmer** și pornește-l. Skimmer-ul cere de la Thetis fluxul IQ cu lățimea aleasă în **⚙ › Skimmer (flux IQ) › Lățime de bandă** (48, 96 sau 192 kHz).
3. Dacă indicativele din skimmer apar pe frecvențe „în oglindă” (o stație de deasupra apare dedesubt), bifează **⚙ › Skimmer › Spectru inversat (inversează I și Q)**. Cu unele versiuni de Thetis și unele stații, I și Q vin inversate.

În **Documente › CWKey › cwkey-log.txt** și în lista de jurnal vezi mesaje ca acestea, utile la depanare:

| Mesaj | Ce înseamnă |
|---|---|
| „TCI: sosește audio (48000 Hz, 2 can., format 0)” | audio-ul vine din Thetis; formatul și numărul de canale contează doar pentru depanare |
| „TCI: sosește fluxul IQ (… Hz …)” | skimmer-ul primește date |
| „Thetis nu a trimis „ready”: pornesc cu starea primită” | normal la unele versiuni de Thetis; CWKey merge mai departe singur |
| „Thetis nu anunță centrul IQ (DDS): folosesc frecvența VFO” | Thetis nu spune centrul fluxului IQ; skimmer-ul presupune că e pe VFO A. Dacă în Thetis folosești CTUN (panorama mutată față de VFO), frecvențele din skimmer pot fi decalate |
| „TCI: niciun audio de la Thetis…” | Thetis e prea vechi sau „emulate ExpertSDR3” nu e bifat (pasul 1) |

### Pasul 5 — Emisia

CWKey emite prin **macro-urile CW ale TCI** (aceeași comandă ca la ExpertSDR3), pe care Thetis le acceptă de la versiunea 2.10.3.13. Încearcă întâi cu putere mică sau sarcină artificială: scrie `TEST` în linia de jos și apasă **Enter**. **Esc** sau **Stop** opresc emisia imediat. Dacă stația nu emite, verifică în Thetis că CW e configurat (break-in, keyer) și că emisia nu e blocată.

### Ce e diferit cu Thetis

| Funcție | SunSDR (ExpertSDR3) | Hermes Lite 2 / ANAN / Red Pitaya (Thetis) |
|---|---|---|
| Legătura | TCI, portul 40001 | TCI, portul **50001** |
| Versiune minimă | — | **Thetis 2.10.3.13** (audio, IQ și macro CW prin TCI) |
| Audio pentru decodor | fluxul audio TCI | fluxul audio TCI din Thetis |
| Skimmer | fluxul IQ TCI, centrat pe DDS | fluxul IQ TCI; dacă Thetis nu dă centrul, se folosește VFO A |
| Emisie | keyer-ul ExpertSDR3 | macro-urile CW din Thetis |
| Spoturi și 599 | pe panorama ExpertSDR3 | pe panorama Thetis (spoturi TCI) |

### Alte programe cu server TCI

Pentru **deskHPSDR**, **piHPSDR**, **Quisk**, **AetherSDR** sau alt program cu server TCI, alege **Alt program cu server TCI** și scrie adresa și portul serverului lor (de obicei 50001). CWKey folosește doar comenzile TCI standard. Cât merge depinde de ce trimite fiecare program: unele dau doar frecvența și modul, fără audio sau IQ. Mesajele din jurnal (tabelul de mai sus) îți arată ce sosește.

## 7. Setările (⚙) una câte una

Butonul **⚙** din dreapta sus deschide setările. Fereastra se derulează: aici e împărțită în trei părți. Modificările se aplică după **Salvează**.

![Setări, partea întâi](manual/en/settings-1.png)

- **Lingua / Language / Limba**: italiană, engleză, română sau automat, adică alegerea din installer sau, fără ea, limba sistemului. Se aplică de la următoarea pornire.
- **Stația › Tipul stației**: **SunSDR (ExpertSDR3, TCI)**, **Hermes Lite 2 / ANAN / Red Pitaya (Thetis, TCI)**, **FlexRadio (SmartSDR)** sau **Alt program cu server TCI**. Rândurile de dedesubt se schimbă după stație; pentru Flex vezi capitolul 5, pentru Thetis capitolul 6.
- **Conexiune TCI** (toate stațiile în afară de Flex): adresa și portul programului stației. `127.0.0.1` pe același PC, altfel IP-ul PC-ului stației. **Receptor** alege TRX 0 sau 1 (primul sau al doilea receptor).
- **Operator**: indicativul, numele, raportul și numărul de ordine folosite de macro-uri.
- **Întârziere PTT → CW**: timpul dintre trecerea pe emisie și primul element CW, ca să aibă timp releele amplificatorului și ale antenei. Implicit 30 ms. La Flex se setează în SmartSDR (TX Delay).
- **Log QSO (Log4OM)**: trimiterea UDP, formatul, adresa, portul și fișierul ADIF (capitolul 17).

![Setări, partea a doua](manual/en/settings-2.png)

- **Decodor**:
    - motorul **DeepCW**: rețea neurală, mult mai puține greșeli la zgomot, QSB și stații apropiate; textul sosește cu circa 2 secunde întârziere;
    - motorul **clasic**: imediat, dar mai puțin robust.
- **Pitch de la stație** și **Agățare automată**: lasă-le pornite. Prima citește pitch-ul de la programul stației, a doua lasă decodorul să urmărească stația chiar dacă e decalată cu câteva zeci de Hz.
- **Centrare automată (AFC)**: implicit oprită. Când e pornită, CWKey mută VFO-ul ca semnalul să rămână pe pitch.
- **Intensitate**, **Albul semnalelor puternice** și **Zoom interfață**: reglează cascada și mărimea întregii ferestre (capitolul 9).
- **Aspectul textului**: fontul, mărimea textului decodat, a listei skimmer-ului și a tastelor macro, culoarea textului (capitolul 9).
- **Skimmer**: lățimea de bandă a fluxului IQ (48, 96 sau 192 kHz) și câte semnale se decodează cu DeepCW. Mai multă bandă și mai multe semnale cer mai mult procesor. Tot aici alegi culorile spoturilor și ale celor doi 599 pe panorama stației (capitolul 9) și **Spectru inversat**.

![Setări, partea a treia](manual/en/settings-3.png)

- **Indicative decodate** și **Ultimul și penultimul 599**: unde să apară, **doar în CWKey**, **doar în programul stației** (ExpertSDR3, Thetis sau SmartSDR) sau **în ambele** (implicit: ambele). Vezi capitolul 14.
- **Spoturi către programele de log**: micul DX cluster al CWKey pe `telnet://localhost:7300`, cu stațiile din skimmer.
- **DX cluster**: adresa și portul cluster-ului de la care se iau spoturile (implicit `127.0.0.1:7373`, capitolul 18).
- **Schimbare de frecvență**: golește ecranul de decodare când schimbi frecvența.
- **Actualizări**: caută versiuni noi la pornire și apoi la fiecare 2 ore.
- **Jurnal pentru dezvoltator**: butonul **Deschide folderul jurnalului** deschide folderul cu cwkey-log.txt (capitolul 24).
- **Baza de date de indicative**: fișierul SCP.DB, MASTER.SCP sau MASTER.DTA de folosit (capitolul 19). Gol = CWKey îl folosește pe cel inclus.

## 8. Ecranul Decodare: fiecare buton

![Ecranul Decodare, cu numere](manual/en/ann-decode.png)

| Nr. | Buton sau zonă | Ce face |
|---|---|---|
| 1 | **Deconectează / Conectează** | Închide sau redeschide legătura cu stația fără să închidă CWKey. Cât e deconectat, linia de stare spune „Stație deconectată (butonul Conectează)”. |
| 2 | **Bulina, frecvența și modul** | Starea conexiunii (verde, portocaliu, roșu, gri: vezi capitolul 4) și frecvența VFO A. **SPLIT** apare când split-ul e pornit, iar **TX** când emiți. |
| 3 | **XIT** | Mic split de emisie pentru pile-up, până la ±50 Hz. Clic: pornit/oprit. Rotiță: ±10 Hz. Shift + rotiță: ±1 Hz. Clic dreapta: schimbă semnul. Detalii în capitolul 13. |
| 4 | **WPM, raport, S/Z** | Viteza stației recepționate, raportul linie/punct (se adaptează de la 2:1 la 4:1) și raportul semnal/zgomot în dB. |
| 5 | **Decodare / Skimmer / Macro** | Cele trei file. Cât skimmer-ul lucrează în fundal, fila lui arată o bulină (**Skimmer ●**). |
| 6 | **◐ 📌 © ⚙** | ◐ transparența ferestrei; 📌 mereu deasupra (albastru = pornit); © credite și verificarea actualizărilor; ⚙ setări. Când apare o versiune nouă, apare și un buton verde **⬆**. |
| 7 | **Cascada** | Semnalul în timp, de la stânga (trecut) la dreapta (acum). Scala din stânga e în Hz audio. Vezi capitolul 10. |
| 8 | **Linia albastră (pitch)** | Frecvența audio pe care ascultă decodorul. Dă clic pe altă urmă: stația o aduce aici. |
| 9 | **Literele de sub semne** | Fiecare literă apare sub semnele care au produs-o: albă când e sigură, gri cât DeepCW încă lucrează la ea. |
| 10 | **Indicativele din dreapta** | Indicativele decodate cu verde, cele din DX cluster cu cyan și ◆, la înălțimea frecvenței lor. |
| 11 | **☀ (cursor)** | Cât de albe devin semnalele puternice în cascadă. Util cu stații foarte puternice. |
| 12 | **Cluster · AFC · ● Rec · ✕ Șterge** | Cluster: arată sau ascunde spoturile din cluster. AFC: centrarea automată a VFO-ului. ● Rec: salvează ultimul minut de audio într-un WAV în Documente › CWKey. ✕ Șterge (Ctrl + Del): golește ecranul. |
| 13 | **Textul decodat** | Indicativele găsite în baza de date devin **portocalii**: un clic le copiază în caseta Indicativ. Dublu-clic pe un cuvânt: verificare cu cty.dat (capitolul 11). |
| 14 | **F1 … F8** | Prima bancă de macro-uri. Cu Shift apăsat, tastele arată a doua bancă (Shift + F1 … F8). |
| 15 | **Linia de text** | Scrie și apasă **Enter** ca să trimiți ce ai scris. |
| 16 | **Indicativ** | Indicativul stației cu care lucrezi. Înlocuiește `{CALL}` în macro-uri și ajunge și în Log4OM. |
| 17 | **WPM** | Viteza ta de emisie. Rotița sau săgețile sus/jos o schimbă. |
| 18 | **Log QSO · Stop** | Log QSO (Ctrl + Enter): deschide fereastra QSO-ului ca să-l înregistrezi. Stop (sau Esc): oprește emisia imediat. |

Sub text, trage **marginea gri** dintre cascadă și text ca să faci cascada mai înaltă sau mai joasă.

## 9. Cum mărești textul și schimbi culorile

### Mărește totul (zoom-ul interfeței)

Zoom-ul face **toată** fereastra CWKey mai mare sau mai mică: text, cascadă, butoane.

- **Ca să mărești totul**: ține apăsată tasta **Ctrl** și apasă tasta **+** (plus).
- **Ca să micșorezi**: ține apăsat **Ctrl** și apasă tasta **−** (minus).
- **Ca să revii la mărimea normală**: ține apăsat **Ctrl** și apasă **0** (zero).
- Merg și tastele **+** și **−** de pe tastatura numerică. Pe Mac poți folosi și tasta **Cmd (⌘)** în loc de Ctrl.
- Sau: deschide **⚙**, la **Zoom interfață** alege **125 %**, **150 %**, **200 %**… (sau **Automat**) și apasă jos **Salvează**.

### Doar textul mai mare, alt font sau altă culoare

Ca să mărești **doar textul**, fără restul, deschide **⚙ › Aspectul textului**:

| Setare | Ce schimbă | Valori |
|---|---|---|
| **Font** | fontul textului decodat, al listei skimmer-ului și al tastelor macro | **Implicit (monospațiat)** sau orice font instalat pe PC |
| **Mărime decodare** | mărimea textului decodat | de la 8 la 48 (implicit 15) |
| **Mărime skimmer** | mărimea textului din lista skimmer-ului | de la 8 la 36 (implicit 12) |
| **Mărime taste macro** | mărimea etichetelor de pe F1–F8 | de la 8 la 28 (implicit 11) |
| **Culoarea textului** | culoarea textului decodat și a listei skimmer-ului | alb, verde, galben, chihlimbar și altele |

Apasă **Salvează**: schimbarea se aplică imediat. Indicativele portocalii din baza de date rămân portocalii, ca să le vezi mereu.

![Text decodat mai mare, chihlimbar](manual/en/look-big.png)

### Culorile spoturilor pe panorama stației

În **⚙ › Skimmer** alegi culorile indicativelor pe care CWKey le desenează pe panorama ExpertSDR3, Thetis sau SmartSDR (capitolul 14):

- **Culoarea spoturilor**: indicativele decodate (implicit verde);
- **Culoare ultimul 599** (implicit roșu) și **Culoare penultimul 599** (implicit portocaliu).

Fontul și mărimea acelor etichete le hotărăște programul stației: TCI și API-ul Flex nu permit schimbarea lor.

## 10. Cascada

![Cascada explicată](manual/en/ill-cascata.png)

Cascada CWKey este **orizontală**: timpul curge de la stânga la dreapta, iar frecvența audio e pe verticală. Așa literele decodate stau exact sub punctele și liniile care le-au produs și vezi imediat dacă decodorul urmărește stația bună.

- **Clic pe o urmă**: stația se mută pe acel semnal și îl pune pe linia de pitch.
- **Rotița**: viteza de derulare (dreapta sus arată câte secunde cuprinde cascada).
- **Ctrl + rotiță**: intensitatea.
- **Shift + rotiță**: cât de albe devin semnalele puternice (la fel ca cursorul ☀).
- Indicativele din dreapta: **verzi** cele decodate de CWKey, **cyan cu ◆** cele din DX cluster.

## 11. Indicativul: dublu-clic, clic pe portocaliu, caseta

Caseta **Indicativ** de jos este „centrul” QSO-ului: macro-urile o folosesc pentru `{CALL}`, Log QSO o înregistrează, iar Log4OM o primește imediat și caută stația. Sunt trei moduri de a o completa.

### Un clic pe un indicativ portocaliu

Când în textul decodat apare un indicativ găsit în **baza de date** (SCP), el e afișat cu **portocaliu**. **Un clic** ajunge: acel indicativ, și doar el, intră în casetă.

![Clic pe un indicativ portocaliu](manual/en/scp-click.png)

### Dublu-clic pe orice cuvânt

Dublu-clicul verifică acel cuvânt cu **cty.dat**, lista de prefixe DXCC folosită și de N1MM+, Log4OM și WSJT-X:

- dacă e un **indicativ valid**, intră în casetă, iar sus apare țara cu ✓;

![Indicativ valid](manual/en/dclick-ok.png)

- dacă **nu e un indicativ** (de exemplu „CQ”, „TEST”, „5NN”), e respins, iar un mesaj **roșu** sus spune de ce.

![Cuvânt respins](manual/en/dclick-no.png)

### De mână

Scrie direct în casetă. Indicativul ajunge oricum în Log4OM.

### Schimbarea frecvenței

Când rotești butonul sau schimbi banda, ecranul de decodare se golește singur (salturi de cel puțin 300 Hz, după ce butonul se oprește). Dacă ajungi pe un semnal pe care **skimmer-ul** îl urmărea deja, ecranul repornește cu textul decodat de skimmer. Clicurile pe cascadă nu golesc ecranul. Poți opri funcția în ⚙ › Schimbare de frecvență.

## 12. Skimmer-ul: fiecare buton

Skimmer-ul decodează **toate** semnalele CW din banda recepționată, folosind fluxul IQ (48, 96 sau 192 kHz), în timp ce tu lucrezi mai departe.

![Skimmer-ul, cu numere](manual/en/ann-skimmer.png)

| Nr. | Buton sau zonă | Ce face |
|---|---|---|
| 1 | **Linia de stare** | Câte stații a găsit, lățimea de bandă și câte semnale decodează cu DeepCW. |
| 2 | **Skimmer pornit** | Pornește și oprește skimmer-ul. Rămâne pornit când treci pe Decodare sau Macro. |
| 3 | **Banda** | Spectrul benzii cu frecvențe, VFO-uri și indicativele găsite (cele din cluster cu cyan). Clic: ascultă pe VFO A. Clic dreapta: emisie în split pe VFO B. Rotiță: zoom. |
| 4 | **Săgețile roșie (1) și portocalie (2)** | Ultimul și penultimul „599/5NN” decodat: în pile-up arată unde ascultă DX-ul (capitolul 13). |
| 5 | **Linia TX punctată** | Unde emiți când ești în split. |
| 6 | **▶ în stânga rândurilor** | Marchează rândurile cu un 599 (roșu ultimul, portocaliu penultimul). |
| 7 | **Frecvența** | Frecvența fiecărui semnal. |
| 8 | **Indicativul** | Indicativul recunoscut, cu galben. Cu baza SCP, skimmer-ul corectează indicativele greșite cu un singur punct sau o singură linie. |
| 9 | **WPM** | Viteza acelei stații. |
| 10 | **Textul** | Ce transmite stația, actualizat continuu. |

**Dublu-clic pe un rând**: stația se mută pe acel semnal, iar CWKey trece pe fila Decodare, cu textul deja decodat de skimmer în partea de sus. Skimmer-ul continuă să lucreze în fundal.

![Din skimmer la decodare](manual/en/from-skimmer.png)

## 13. Pile-up și split: XIT și săgețile 599

### XIT: split pentru un pile-up „strâns”

![XIT ca split pe VFO B](manual/en/ill-xit.png)

Când multe stații cheamă pe aceeași frecvență, de multe ori ajunge să te muți cu 20–30 Hz ca să treci. **XIT**-ul din CWKey face exact asta și este un **split adevărat**: CWKey pune **VFO B** la câțiva Hz de VFO A și pornește **SPLIT**-ul programului stației. Tu asculți mai departe pe A; chemarea ta pleacă pe B. Când rotești butonul, VFO B urmează VFO A păstrând decalajul.

Cu un **FlexRadio**, CWKey folosește în schimb **XIT-ul slice-ului**: emisia rămâne pe același slice, decalată cu valoarea aleasă, și vezi XIT pornit în panoul slice-ului din SmartSDR. Comenzile sunt aceleași.

- **Clic** pe XIT: pornit/oprit.
- **Rotiță**: ±10 Hz. **Shift + rotiță**: ±1 Hz. Maximum ±50 Hz.
- **Clic dreapta**: schimbă semnul (+20 ↔ −20).

### Săgețile 599 pentru un split „larg”

![Cum citești săgețile 599](manual/en/ill-pileup.png)

În pile-up-urile DX lucrate „UP”, DX-ul ascultă câte o stație pe rând, pe altă frecvență. Skimmer-ul decodează și stațiile care cheamă și recunoaște cine transmite „599” sau „5NN”: aceea e stația pe care DX-ul **tocmai a lucrat-o**, deci acolo ascultă DX-ul chiar acum.

1. Deschide fila **Skimmer** și urmărește săgețile: cea **roșie (1)** e ultimul 599, cea **portocalie (2)** penultimul.
2. Dacă săgețile se mută mereu în aceeași direcție, DX-ul acordează în sus sau în jos: ia-i puțin înainte.
3. **Clic dreapta** pe bandă unde vrei să fii: VFO B merge acolo și emiți în split. La Flex decalajul intră în XIT-ul slice-ului (până la ±99 kHz).
4. Cheamă cu **F2** (indicativul tău) și urmărește decodorul: dacă DX-ul îți răspunde, îți vezi indicativul în text.

## 14. Spoturi pe panorama ExpertSDR3, Thetis sau SmartSDR

CWKey își poate desena rezultatele **direct pe panorama stației**, ca spoturi. Tu te uiți în continuare la panoramă, iar CWKey poate rămâne chiar mic.

![Spoturile CWKey pe ExpertSDR3 (simulat)](manual/en/ill-panorama.png)

![Spoturile CWKey pe panadapter-ul SmartSDR (simulat)](manual/en/ill-panorama-flex.png)

- **Indicativele decodate** de skimmer apar ca spoturi **verzi**.
- **Ultimul 599** apare ca „599-INDICATIV” cu **roșu**, **penultimul** cu **portocaliu**.
- Clicul pe un spot din programul stației acordează stația pe acea stație, ca la orice spot.

Culorile spoturilor se schimbă în ⚙ › Skimmer (capitolul 9). În ⚙ alegi, separat pentru indicative și pentru 599, dacă le arăți **doar în CWKey**, **doar în programul stației** sau **în ambele** (implicit ambele). Thetis afișează spoturile TCI pe panorama lui la fel ca ExpertSDR3.

## 15. Emisie și macro-uri

Jos sunt tastele macro **F1–F8**, linia pentru scris de mână, caseta **Indicativ**, viteza WPM, **Log QSO** și **Stop**.

- **Linia de text**: scrie și apasă **Enter** ca să trimiți.
- **Viteza**: rotița sau săgețile sus/jos pe caseta WPM.
- **Esc** sau **Stop**: opresc emisia imediat.
- **F1…F8**: prima bancă de macro-uri. **Shift + F1…F8**: a doua bancă. Cu Shift apăsat, tastele arată numele din a doua bancă.
- Textul trimis curge cu **portocaliu** sub cel recepționat, sincron cu ce pleacă în eter. Clic dreapta pe linia portocalie o golește.

### Macro-urile implicite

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

### Modificarea macro-urilor

Deschide fila **Macro**. Fiecare macro are un nume, afișat pe tasta lui, și un text. Modificările se salvează automat.

![Macro-uri, prima bancă](manual/en/macro.png)

![Macro-uri, a doua bancă (Shift)](manual/en/macro-shift.png)

| Scrii | Devine |
|---|---|
| `{MYCALL}` | indicativul tău |
| `{CALL}` | indicativul din caseta de jos |
| `{RST}` | raportul (de obicei 599) |
| `{NR}` | numărul de ordine, din trei cifre |
| `{NAME}` | numele tău |
| `\|SK\|` `\|KN\|` `\|AR\|` `\|BT\|` | prosemne cu literele legate (la Flex doar AR și BT, vezi capitolul 5) |
| `>` | **+2 WPM** din acel punct |
| `<` | **−2 WPM** din acel punct |

### Schimbarea vitezei în interiorul unui macro

![Viteza cu > și <](manual/en/ill-speed.png)

Cu `>` și `<` poți accelera sau încetini o parte dintr-un macro. La sfârșitul macro-ului viteza revine mereu la cea de bază. Exemplu: `5NN >TU<` trimite „5NN” cu viteza normală și „TU” cu 2 WPM mai repede, cum fac mulți concurenți.

## 16. Un QSO complet, pas cu pas

![Un QSO în cinci pași (simulat)](manual/en/ill-qso.png)

1. **Ascultă stația**: pune-o pe linia albastră (clic pe urmă sau dublu-clic pe ea în skimmer). Textul apare dedesubt; un indicativ din baza de date e portocaliu.
2. **Ia indicativul**: un clic pe indicativul portocaliu (sau dublu-clic pe cuvânt). Intră în casetă și în Log4OM.
3. **Răspunde** cu **F5** (Răspuns). În pile-up, pornește întâi **XIT**.
4. **Trimite raportul** cu **F6** (Raport) sau, într-un QSO rapid, cu **F3** (599 TU).
5. **Înregistrează-l** cu **Ctrl + Enter** (Log QSO): verifică rapoartele și apasă **Log**. QSO-ul ajunge în Log4OM și în cwkey.adi.
6. **Încheie** cu **F4** (TU 73 SK) și treci la următoarea stație: ecranul se golește singur când schimbi frecvența.

## 17. Log4OM: indicativ și Log QSO

CWKey vorbește cu Log4OM prin același protocol UDP ca **WSJT-X și JTDX**, deci merge conexiunea pe care o folosești deja pentru JTDX.

1. În Log4OM deschide **Settings › Program Configuration › Software Integration › Connections**.
2. Dacă nu există deja, adaugă o conexiune **UDP inbound** de tip **JT_MESSAGE** pe portul **2237**, activeaz-o și salvează.
3. În CWKey › ⚙ › Log QSO lasă pornită **Trimitere UDP**, cu formatul „ca WSJT-X/JTDX”, adresa `127.0.0.1` și portul `2237`.

Rezultatul:

- **indicativul** pe care îl scrii sau îl alegi cu un clic apare și în Log4OM, care caută stația;
- **Log QSO** (sau **Ctrl + Enter**) deschide fereastra QSO-ului. Verifică rapoartele și apasă **Log**: QSO-ul ajunge în Log4OM și se adaugă în `Documente\CWKey\cwkey.adi`, pe care îl poate importa orice program de log.

![Log QSO](manual/en/logqso.png)

Cu alt program de log, alege formatul „text ADIF simplu” și, în Log4OM, o conexiune ADIF_MESSAGE. Altfel importă fișierul .adi.

## 18. DX cluster pe cascadă

CWKey poate arăta și indicativele din **DX cluster** pe cascadă și pe banda skimmer-ului, cu cyan și ◆:

- **Cu Log4OM**: în setările de cluster din Log4OM pornește **Cluster server**-ul intern, care retransmite către CWKey spoturile primite de Log4OM. Scrie portul lui în ⚙ › DX cluster (implicit 7373); adresa este `127.0.0.1`.
- **Cu un cluster din rețea**: scrie adresa și portul telnet ale cluster-ului, de exemplu un nod DX Spider. Autentificarea se face cu indicativul tău.

Butonul **Cluster** de deasupra textului pornește și oprește spoturile. Spoturile rămân valabile 20 de minute.

În sens invers, CWKey e și el un mic cluster: programele de log și de concurs (N1MM+, Log4OM și altele) se pot conecta la `telnet://localhost:7300` și primesc stațiile găsite de skimmer.

## 19. Baza de indicative (SCP) și cty.dat

- **Baza de indicative** (Super Check Partial): CWKey are inclusă o **SCP.DB** și o folosește singur. Dacă preferi propriul fișier (SCP.DB, MASTER.SCP sau MASTER.DTA), pune-l lângă program sau în Documente › CWKey, ori alege-l în ⚙. Cu baza de date:
    - indicativele cunoscute din textul decodat sunt **portocalii** și se copiază cu un clic;
    - skimmer-ul preferă indicativele cunoscute și le corectează pe cele greșite cu un singur punct sau o singură linie.
- **cty.dat** e inclus în CWKey și se folosește la dublu-clicul pe indicative (țara și validitatea). Ca să-l actualizezi, pune un `cty.dat` mai nou (de pe <https://www.country-files.com>) lângă program sau în Documente › CWKey.

## 20. Fereastra transparentă peste programul stației

![CWKey transparent peste panoramă (simulat)](manual/en/ill-trasparenza.png)

CWKey e făcut să stea **peste** ExpertSDR3, Thetis sau SmartSDR fără să le ascundă:

- **◐**: reglează transparența **fundalului**. Textul, literele și butoanele rămân pline și ușor de citit; vezi panorama dedesubt.
- **📌**: ține fereastra **mereu deasupra** (albastru = pornit), chiar și când dai clic în programul stației.
- **Zoom interfață**: mărește sau micșorează totul, util pe ecranele 4K. Capitolul 9 îl explică pas cu pas.

## 21. Actualizări și credite

![Actualizare disponibilă (simulat)](manual/en/ill-update.png)

La pornire, și apoi **la fiecare 2 ore** cât e deschis, CWKey caută pe GitHub o versiune nouă. Anunțul apare **o singură dată** pentru fiecare versiune nouă. Când există una, sus apare un buton verde **⬆** cu numărul versiunii: un clic deschide pagina versiunii pe GitHub, unde alegi fișierul pentru sistemul tău (de exemplu installerul CWKey-Setup.exe). Setările și macro-urile rămân cum erau.

Poți verifica și de mână cu **©** › **Caută actualizări**. Verificarea automată se oprește din ⚙ › Actualizări.

![Credite](manual/en/credits.png)

## 22. Scurtături de tastatură

| Tasta | Ce face |
|---|---|
| F1…F8 | prima bancă de macro-uri |
| Shift + F1…F8 | a doua bancă de macro-uri |
| Enter | trimite textul scris |
| Esc | oprește emisia |
| Ctrl + Enter | Log QSO |
| Ctrl + Del | golește ecranul de decodare |
| ține Ctrl și apasă + | totul mai mare |
| ține Ctrl și apasă − | totul mai mic |
| ține Ctrl și apasă 0 | mărime normală |
| Rotița pe cascadă | viteza (Ctrl: intensitatea, Shift: albul) |
| Rotița pe XIT | ±10 Hz (Shift: ±1 Hz) |
| Clic dreapta pe XIT | schimbă semnul split-ului |
| Clic pe banda skimmer-ului | ascultă pe VFO A |
| Clic dreapta pe bandă | emisie în split pe VFO B |
| Dublu-clic pe un rând din skimmer | merge pe acea stație și deschide Decodare |

## 23. Probleme și soluții

- **SunSDR: bulina rămâne gri**: TCI din ExpertSDR3 nu e pornit sau adresa și portul din ⚙ sunt greșite. Dacă CWKey rulează pe alt PC, verifică și firewall-ul Windows pe portul 40001.
- **Bulina e portocalie**: stația nu e pe CW sau programul stației încă nu și-a trimis starea.
- **Nu se decodează nimic**: verifică dacă semnalul e aproape de linia albastră și dacă pitch-ul din ⚙ se potrivește cu al stației. Cu **● Rec** poți salva audio-ul și îl poți trimite la analiză.
- **Literele vin cu întârziere**: normal cu DeepCW (circa 2 s). Pentru răspuns imediat, alege motorul clasic.
- **Primul punct e tăiat la emisie**: mărește **Întârziere PTT → CW** în ⚙ (la Flex, TX Delay în SmartSDR).
- **Skimmer-ul încetinește PC-ul**: scade lățimea IQ (48 kHz) sau numărul de semnale DeepCW în ⚙.
- **QSO-ul nu ajunge în Log4OM**: verifică dacă în Log4OM e activă conexiunea UDP 2237 JT_MESSAGE și dacă în CWKey e pornită „Trimitere UDP”. QSO-ul e salvat oricum în fișierul .adi.
- **Nu apar indicative din cluster**: verifică dacă Cluster server din Log4OM e pornit, portul din ⚙ și butonul **Cluster**.
- **Nu apar spoturi în programul stației**: în ⚙ verifică dacă indicativele și 599 sunt setate pe programul stației sau „ambele” și dacă skimmer-ul e pornit.
- **Thetis: bulina rămâne gri**: serverul TCI din Thetis nu e pornit sau portul nu se potrivește (Thetis folosește implicit **50001**). Cu două PC-uri, serverul TCI din Thetis trebuie să asculte pe adresa de rețea, iar firewall-ul Windows de pe PC-ul cu Thetis trebuie să permită portul.
- **Thetis: bulina e verde, dar cascada e goală**: Thetis nu trimite audio prin TCI. Ai nevoie de **Thetis 2.10.3.13** sau mai nou, cu **emulate ExpertSDR3** bifat (capitolul 6, pasul 1). Jurnalul spune „niciun audio de la Thetis”.
- **Thetis: skimmer-ul e gol**: Thetis nu trimite fluxul IQ prin TCI (aceeași versiune minimă). Jurnalul spune „niciun flux IQ”.
- **Thetis: indicativele din skimmer sunt pe frecvențe greșite**: dacă sunt „în oglindă”, bifează **Spectru inversat** în ⚙ › Skimmer. Dacă sunt decalate toate cu aceeași valoare și folosești CTUN în Thetis, Thetis probabil nu anunță centrul IQ: adu panorama pe VFO (oprește CTUN) și încearcă din nou.
- **Thetis: macro-urile nu emit**: verifică versiunea Thetis (macro-urile CW prin TCI există de la 2.10.3.13) și configurarea CW din Thetis.
- **Flex: bulina rămâne gri**: SmartSDR (sau Maestro) trebuie să fie deschis și conectat la stație. Dacă stația nu e găsită automat, scrie adresa ei IP în ⚙ › Stația. Verifică firewall-ul Windows ca la pasul 2 din capitolul 5.
- **Flex: macro-urile nu emit**: pornește break-in (QSK sau semi) în SmartSDR și verifică dacă slice-ul urmărit e cel cu TX.
- **Flex: bulina e verde, dar nu vin audio sau IQ (cascadă și skimmer goale)**: firewall-ul Windows blochează fluxurile UDP ale stației, de obicei pentru că rețeaua e setată „Publică”. Urmează pasul 2 din capitolul 5: adaugă CWKey.exe la „Permiteți o aplicație prin Paravanul de protecție Windows”, cu Privată **și** Publică bifate, apoi repornește CWKey.
- **Flex: nu se decodează nimic, deși stația e conectată**: canalul DAX ales în ⚙ poate fi deja folosit de programul SmartSDR DAX sau de alt program; închide-l sau folosește canalul 2.
- **Flex: stația nu emite**: vezi pasul 6 din capitolul 5 (break-in, TX Inhibit, interblocare TX REQ, puterea RF, slice-ul cu TX roșu).
- **Flex: CWKey urmărește alt slice**: în ⚙ › Slice alege litera bună în loc de „Automat”.
- **macOS spune că aplicația e deteriorată**: folosește comanda `xattr -cr /Applications/CWKey.app` din capitolul 3.

## 24. Raportarea unei probleme și trimiterea jurnalului

Dacă ceva nu merge, cel mai rapid mod de a rezolva problema este să trimiți **jurnalul** CWKey: un fișier text în care CWKey scrie tot ce se întâmplă cu stația (conexiunea, slice-ul, fluxurile audio și IQ, erorile).

### Unde e jurnalul

| Sistem | Folder | Fișier |
|---|---|---|
| Windows | `C:\Users\<nume>\Documents\CWKey` (Documente › CWKey) | **cwkey-log.txt** |
| macOS | `~/Documents/CWKey` (Documente › CWKey) | **cwkey-log.txt** |
| Linux | `~/Documents/CWKey` (sau folderul tău personal, dacă nu există Documents) | **cwkey-log.txt** |

Nu trebuie să-l cauți: în **⚙** apasă **Deschide folderul jurnalului** și folderul se deschide singur. Fișierul o ia de la capăt când trece de 1 MB, așa că păstrează mereu ultimele ore.

### Cum raportezi problema

1. **Reprodu problema**: fă din nou ce nu merge, ca să ajungă în jurnal.
2. Ține mouse-ul pe **bulina** de sus: indicația arată ultimul mesaj de conexiune. Notează-l.
3. **Închide CWKey**, ca jurnalul să fie complet.
4. Trimite fișierul **cwkey-log.txt**: pentru versiunea în română și partea Hermes Lite 2 / Thetis, la YO7SY; pentru restul programului, deschide un tichet la <https://github.com/IZ0JNY/HF-Sun-SDR/issues> sau scrie-i lui IZ0JNY.
5. Scrie și: **stația** (de exemplu Hermes Lite 2, SunSDR2 DX, FLEX-8600), **programul stației și versiunea lui** (de exemplu Thetis 2.10.3.14), **sistemul de operare** (Windows 11, macOS…), **versiunea CWKey** (apare la ©) și **ce ai făcut** înainte de problemă.

**Pe Mac**, dacă CWKey se închide imediat după ce îl deschizi, macOS afișează o fereastră cu un buton **Raport…**: copiază textul care apare și trimite-l cu jurnalul, e la fel de util ca jurnalul.

## 25. Fă-mi cinste cu o cafea

CWKey este **gratuit pentru toți**. Totuși, dacă îl folosești, îți place și vrei să contribui la dezvoltarea lui și la orele petrecute pentru a-l face, este binevenită chiar și o sumă simbolică prin **PayPal** către autorul original, IZ0JNY. Apasă unul dintre butoanele de mai jos (în PDF sunt linkuri active):

<div class="donate"><a class="pp" href="https://www.paypal.com/donate/?business=ivan.decesaris%40gmail.com&amount=5&currency_code=EUR&item_name=CWKey">PayPal · 5 €</a> <a class="pp" href="https://www.paypal.com/donate/?business=ivan.decesaris%40gmail.com&amount=10&currency_code=EUR&item_name=CWKey">PayPal · 10 €</a> <a class="pp" href="https://www.paypal.com/donate/?business=ivan.decesaris%40gmail.com&amount=25&currency_code=EUR&item_name=CWKey">PayPal · 25 €</a> <a class="pp" href="https://www.paypal.com/donate/?business=ivan.decesaris%40gmail.com&amount=50&currency_code=EUR&item_name=CWKey">PayPal · 50 €</a> <a class="pp free" href="https://www.paypal.com/donate/?business=ivan.decesaris%40gmail.com&currency_code=EUR&item_name=CWKey">PayPal · orice sumă</a></div>

Mulțumesc! 73 de IZ0JNY.

---

CWKey este software liber (GNU GPL 3.0) și vine fără nicio garanție. Dezvoltat de IZ0JNY cu IC8TEM (părți din IP-TRX-CTRL). Versiunea în limba română și suportul Hermes Lite 2 / Thetis: YO7SY cu Claude (Anthropic). DeepCW este de e04 (licență MIT, <https://github.com/e04/web-deep-cw-decoder>). cty.dat este de AD1C (<https://www.country-files.com>). Imaginile marcate „simulat” sunt reconstituiri ale interfeței: indicativele și versiunile sunt exemple.
