**SunKey** è un decodificatore, skimmer e keyer CW leggero per **SunSDR2 DX** e le altre radio con **ExpertSDR3**, collegato con il **TCI**: niente cavi audio e niente schede virtuali. È pensato per essere semplice da installare e configurare.

Sviluppato da **IZ0JNY** con **IC8TEM**. È software libero sotto licenza **GNU GPL 3.0**. Il riconoscimento CW usa la rete neurale **DeepCW** di e04 (licenza MIT).

## Download

| Sistema | File | Come si avvia |
|---|---|---|
| Windows 10/11 64 bit | **SunKey-Setup.exe** (installer) | Avvialo, scegli **italiano o inglese** e segui i passi. Windows avvisa che il programma non è firmato: scegli «Ulteriori informazioni» › «Esegui comunque». |
| Windows, senza installare | **SunKey.exe** | Un file solo da avviare con un doppio clic. La lingua si sceglie in ⚙. |
| Linux x86_64 | **SunKey-x86_64.AppImage** | Rendilo eseguibile con `chmod +x SunKey-x86_64.AppImage` (o da Proprietà › Permessi), poi doppio clic. |
| macOS Apple Silicon (M1–M4) | **SunKey-macOS-AppleSilicon.zip** | Scompatta e trascina SunKey in Applicazioni. La prima volta usa clic destro › «Apri». Se macOS dice che è danneggiata o corrotta: nel Terminale `xattr -cr /Applications/SunKey.app` (istruzioni nel file LEGGIMI dentro lo zip). |
| macOS Intel | **SunKey-macOS-Intel.zip** | Come sopra. |
| Manuale in italiano | **SunKey-Manuale.pdf** | Installazione, configurazione di ExpertSDR3 e Log4OM, tutte le funzioni con le schermate. |
| Manual in English | **SunKey-Manual.pdf** | The same manual in English. |

## Come si collega

1. In ExpertSDR3 attiva il server TCI: Options › TCI, di solito sulla porta 40001.
2. Avvia SunKey. Si collega da solo a `127.0.0.1:40001`. Su Linux e macOS, in ⚙ metti l'indirizzo del PC Windows dove gira ExpertSDR3.
3. Metti la radio in CW. Il pitch viene letto dalla radio e SunKey non cambia la tua ricezione.

## Cosa fa

- Decodifica con **DeepCW** o con il decodificatore classico. Velocità e rapporto linea/punto si adattano da soli.
- Cascata orizzontale con le lettere sotto i segni. I nominativi decodificati sono in verde, quelli del **DX cluster** (via Log4OM) in azzurro.
- Database nominativi **SCP.DB** già incluso. Nel testo i nominativi del database sono in arancione: un clic e vanno nella casella del nominativo.
- Doppio clic su un nominativo nel testo: SunKey lo controlla con **cty.dat** e, se è valido, lo copia nella casella del nominativo e in Log4OM.
- **Skimmer** su tutta la banda, fino a 192 kHz. Resta acceso anche mentre decodifichi, così gli spot continuano ad arrivare. Con un doppio clic su un segnale la radio va su quella stazione e ritrovi il testo già decodificato.
- Lo schermo si pulisce da solo quando cambi frequenza.
- Nominativi decodificati e ultimi due **599** anche sul panorama di **ExpertSDR3** come spot: in ⚙ scegli solo SunKey, solo ExpertSDR3 o entrambi.
- **Keyer** con 16 macro (F1–F8 e Maiusc + F1–F8). `>` e `<` alzano e abbassano la velocità di 2 WPM. C'è un ritardo PTT impostabile e un **XIT** di ±50 Hz per i pileup.
- **Log QSO** verso Log4OM, sulla stessa connessione UDP di JTDX (porta 2237), e su un file .adi.
- Interfaccia in **italiano e inglese**. Controlla da solo gli aggiornamenti su GitHub, all'avvio e ogni 2 ore.

## In English

SunKey is a lightweight CW decoder, skimmer and keyer for SunSDR radios over TCI. It uses the DeepCW neural decoder, offers a band skimmer, 16 macros and Log4OM integration, and runs on Windows, Linux and macOS. Download **SunKey-Setup.exe** for Windows and choose English in the installer, or get the AppImage or the macOS zip. Then read **SunKey-Manual.pdf**.

Segnalazioni e idee / Issues and ideas: https://github.com/IZ0JNY/HF-Sun-SDR/issues
