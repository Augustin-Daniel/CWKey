**SunKey** è un decodificatore, skimmer e keyer CW per **SunSDR2 DX** e le altre radio con **ExpertSDR3**, collegato con il **TCI**: niente cavi audio e niente schede virtuali.

Sviluppato da **IZ0JNY**, con **IC8TEM** come co-sviluppatore. È software libero sotto licenza **GNU GPL 3.0**. Il riconoscimento CW usa la rete neurale **DeepCW** di e04 (licenza MIT).

## Download

| Sistema | File | Come si avvia |
|---|---|---|
| Windows 10/11 64 bit | **SunKey.exe** | Avvialo con un doppio clic, non serve installare niente. Windows avvisa che il programma non è firmato: scegli «Ulteriori informazioni» › «Esegui comunque». |
| Linux x86_64 | **SunKey-x86_64.AppImage** | Rendilo eseguibile con `chmod +x SunKey-x86_64.AppImage` (o da Proprietà › Permessi), poi doppio clic. |
| macOS Apple Silicon (M1–M4) | **SunKey-macOS-AppleSilicon.zip** | Scompatta e trascina «SunKey» in Applicazioni. Al primo avvio usa clic destro › «Apri» › «Apri», perché l'app non è firmata da Apple. Se macOS dice che è danneggiata, apri il Terminale e scrivi `xattr -cr "/Applications/SunKey.app"`. |
| macOS Intel | **SunKey-macOS-Intel.zip** | Come sopra. |

Lo zip per Windows contiene anche il programma a riga di comando `sunkey-cli.exe`. Con `sunkey-cli simulate` si prova tutto senza radio.

## Come si collega

1. In ExpertSDR3 attiva il server TCI: Opzioni › TCI, di solito sulla porta 40001.
2. Avvia SunKey. Si collega da solo a `127.0.0.1:40001`. Su Linux e macOS, in ⚙ metti l'indirizzo del PC Windows dove gira ExpertSDR3.
3. Metti la radio in CW. Il pitch viene letto dalla radio e il programma non cambia la tua ricezione.

## Cosa fa

- Decodifica con la rete neurale **DeepCW**, oppure con il decodificatore classico. La velocità e il rapporto linea/punto si adattano da soli.
- Cascata orizzontale con le lettere sotto i segni. I nominativi decodificati sono in verde, quelli del DX cluster (via Log4OM) in azzurro.
- **Skimmer** su tutta la banda (fino a 192 kHz) con DeepCW sui segnali più forti. Con un doppio clic su un segnale la radio va su quella stazione.
- Keyer con 16 macro: F1–F8 e Maiusc + F1–F8. Ha un ritardo PTT impostabile e un **XIT** di ±50 Hz per i pileup.
- **Log QSO** verso Log4OM, sulla stessa connessione UDP di JTDX (porta 2237), e su un file .adi.
- Doppio clic su un nominativo nel testo decodificato: il programma lo controlla con **cty.dat**. Se è valido lo copia nella casella del nominativo e in Log4OM; se non lo è lo scarta e lo segnala in rosso.

## Novità della 0.4.0

- Il programma si chiama **SunKey** ed è sotto licenza GNU GPL 3.0.
- **Cambio di frequenza:** quando giri la manopola o cambi banda, lo schermo di decodifica si pulisce da solo. Se vai su un segnale che lo skimmer stava già seguendo, riparte con il testo che lo skimmer aveva decodificato. Si spegne in ⚙.
- Pulsante **©** con autori, licenza e **controllo degli aggiornamenti**. All'avvio SunKey controlla anche da solo su GitHub se c'è una versione nuova e, se la trova, mostra un tasto verde **⬆** che scarica il file giusto per il tuo sistema. Il controllo si spegne in ⚙.
- Versioni per **Linux** (AppImage) e **macOS** (Apple Silicon e Intel).
- Chi aveva HF Sun CW ritrova le stesse impostazioni. Il log .adi continua nel file di prima, se esiste.

Segnalazioni e idee: https://github.com/IZ0JNY/HF-Sun-SDR/issues
