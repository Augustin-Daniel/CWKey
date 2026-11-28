**HF Sun CW** è un decodificatore, skimmer e keyer CW per **SunSDR2 DX** e le altre radio con **ExpertSDR3**, collegato con il **TCI**: niente cavi audio e niente schede virtuali.

Sviluppato da **IZ0JNY**, con **IC8TEM** come co-sviluppatore. È software libero sotto licenza GNU AGPL 3.0.

## Download

| Sistema | File | Come si avvia |
|---|---|---|
| Windows 10/11 64 bit | **HF-Sun-CW.exe** | Avvialo con un doppio clic, non serve installare niente. Windows avvisa che il programma non è firmato: scegli «Ulteriori informazioni» › «Esegui comunque». |
| Linux x86_64 | **HF-Sun-CW-x86_64.AppImage** | Rendilo eseguibile con `chmod +x HF-Sun-CW-x86_64.AppImage` (o da Proprietà › Permessi), poi doppio clic. |
| macOS Apple Silicon (M1–M4) | **HF-Sun-CW-macOS-AppleSilicon.zip** | Scompatta e trascina «HF Sun CW» in Applicazioni. Al primo avvio usa clic destro › «Apri» › «Apri», perché l'app non è firmata da Apple. Se macOS dice che è danneggiata, apri il Terminale e scrivi `xattr -cr "/Applications/HF Sun CW.app"`. |
| macOS Intel | **HF-Sun-CW-macOS-Intel.zip** | Come sopra. |

Lo zip per Windows contiene anche il programma a riga di comando `hfsun-cw.exe`. Con `hfsun-cw simulate` si prova tutto senza radio.

## Come si collega

1. In ExpertSDR3 attiva il server TCI: Opzioni › TCI, di solito sulla porta 40001.
2. Avvia HF Sun CW. Si collega da solo a `127.0.0.1:40001`. Su Linux e macOS, in ⚙ metti l'indirizzo del PC Windows dove gira ExpertSDR3.
3. Metti la radio in CW. Il pitch viene letto dalla radio e il programma non cambia la tua ricezione.

## Cosa fa

- Decodifica con la rete neurale **DeepCW**, oppure con il decodificatore classico. La velocità e il rapporto linea/punto si adattano da soli.
- Cascata orizzontale con le lettere sotto i segni. I nominativi decodificati sono in verde, quelli del DX cluster (via Log4OM) in azzurro.
- **Skimmer** su tutta la banda (fino a 192 kHz) con DeepCW sui segnali più forti. Con un doppio clic su un segnale la radio va su quella stazione.
- Keyer con 16 macro: F1–F8 e Maiusc + F1–F8. Ha un ritardo PTT impostabile e un **XIT** di ±50 Hz per i pileup.
- **Log QSO** verso Log4OM, sulla stessa connessione UDP di JTDX (porta 2237), e su un file .adi.
- **Novità della 0.3.3:**
  - Con un doppio clic su un nominativo nel testo decodificato, il programma lo controlla con **cty.dat**. Se è valido lo copia nella casella del nominativo e in Log4OM; se non lo è lo scarta e lo segnala in rosso.
  - Pulsante **©** con i crediti.
  - Versioni per **Linux** e **macOS**.

Segnalazioni e idee: https://github.com/IZ0JNY/HF-Sun-SDR/issues
