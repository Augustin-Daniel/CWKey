# SunKey — Manuale d'uso

**Decodificatore, skimmer e keyer CW per SunSDR via TCI**

Versione 0.5 · Sviluppato da IZ0JNY con IC8TEM · Licenza GNU GPL 3.0 · <https://github.com/IZ0JNY/HF-Sun-SDR>

---

## 1. Cos'è SunKey

SunKey è un programma leggero per il CW con le radio **SunSDR** (e le altre radio con **ExpertSDR3**). Si collega a ExpertSDR3 con il **TCI**, quindi non servono cavi audio, schede audio virtuali o porte seriali. In un'unica finestra hai:

- la **decodifica** del segnale che stai ascoltando, con la rete neurale **DeepCW** o con un decodificatore classico;
- una **cascata orizzontale** con le lettere sotto i segni e i nominativi accanto ai segnali;
- lo **skimmer**, che decodifica tutta la banda visibile;
- il **keyer** con 16 macro, la riga per scrivere a mano e l'XIT per i pileup;
- il **Log QSO** verso Log4OM e su un file ADIF.

SunKey non cambia mai la tua ricezione: legge il pitch dalla radio e il decodificatore insegue da solo la stazione.

## 2. Installazione

Tutti i file si scaricano dalla pagina **Releases**: <https://github.com/IZ0JNY/HF-Sun-SDR/releases/latest>

### Windows 10 e 11 (64 bit)

Hai due possibilità:

- **SunKey-Setup.exe** (consigliato): è l'installer. All'inizio chiede la lingua (italiano o inglese), che sarà anche la lingua del programma. Crea l'icona nel menu Start e, se vuoi, sul desktop. Installa anche questo manuale.
- **SunKey.exe**: è il programma in un file solo, senza installazione. Mettilo in una cartella qualunque e avvialo con un doppio clic.

Il programma non è firmato digitalmente, quindi Windows SmartScreen può avvisare «Windows ha protetto il PC». Scegli **Ulteriori informazioni** e poi **Esegui comunque**.

### Linux (x86_64)

1. Scarica **SunKey-x86_64.AppImage**.
2. Rendilo eseguibile: tasto destro › Proprietà › Permessi › «Consenti l'esecuzione», oppure dal terminale `chmod +x SunKey-x86_64.AppImage`.
3. Avvialo con un doppio clic.

### macOS (Apple Silicon e Intel)

1. Scarica **SunKey-macOS-AppleSilicon.zip** per i Mac con chip M1, M2, M3 o M4, oppure **SunKey-macOS-Intel.zip** per i Mac con processore Intel.
2. Scompatta lo zip e trascina **SunKey** nella cartella Applicazioni.
3. L'app non è firmata da Apple (è software libero, senza il certificato a pagamento), quindi la prima volta macOS la blocca e può dire che è «danneggiata» o «corrotta». Non lo è: è solo la quarantena di macOS. Apri il Terminale (Applicazioni › Utility › Terminale), scrivi questo comando e premi Invio:
    `xattr -cr /Applications/SunKey.app`
4. Avvia SunKey. Se compare ancora un avviso, vai in **Impostazioni di Sistema › Privacy e sicurezza** e in fondo premi **Apri comunque**.

Le stesse istruzioni sono nel file **LEGGIMI - README.txt** dentro lo zip.

ExpertSDR3 gira su Windows. Su Linux e macOS SunKey si collega in rete al PC Windows dove gira ExpertSDR3 (vedi il paragrafo 4).

## 3. Preparare ExpertSDR3

1. In ExpertSDR3 apri **Options › TCI** e attiva il server TCI. La porta di solito è **40001**.
2. Se SunKey gira su un altro computer, il TCI deve accettare collegamenti dalla rete. Annota l'indirizzo IP del PC con ExpertSDR3.
3. Metti la radio in **CW** (CWU o CWL). SunKey legge da solo frequenza, modo e pitch.
4. Il **pitch** viene preso dal filtro di ricezione di ExpertSDR3. Se SunKey non lo riconosce, impostalo in ⚙ uguale a quello della radio.

## 4. Primo avvio e impostazioni (⚙)

Al primo avvio SunKey si collega da solo a `127.0.0.1:40001`, cioè a ExpertSDR3 sullo stesso PC. Il pallino in alto a sinistra diventa **verde** quando la radio risponde. Apri le impostazioni con il tasto **⚙** in alto a destra.

![Impostazioni, prima parte](manual/it/settings-1.png)

- **Lingua / Language**: italiano, inglese o automatica, cioè quella scelta nell'installer o, se manca, quella del sistema. La nuova lingua vale dal prossimo avvio.
- **Collegamento TCI**: indirizzo e porta di ExpertSDR3. Usa `127.0.0.1` se è sullo stesso PC, altrimenti l'IP del PC con la radio. Con **Ricevitore** scegli TRX 0 o 1.
- **Operatore**: il tuo nominativo, il nome, il rapporto e il numero progressivo usati dalle macro.
- **Ritardo PTT → CW**: il tempo tra la commutazione in trasmissione e il primo segno CW, per dare tempo ai relè di amplificatore e antenna. Parte da 30 ms.
- **Log QSO (Log4OM)**: vedi il paragrafo 8.

![Impostazioni, seconda parte](manual/it/settings-2.png)

- **Decodificatore**:
    - Motore **DeepCW**: è la rete neurale e sbaglia molto meno con rumore, QSB e stazioni vicine. Il testo arriva con circa 2 secondi di ritardo.
    - Motore **classico**: risponde subito, ma è meno robusto.
- **Pitch dalla radio** e **Aggancio automatico**: lasciali accesi.
- **Autocentratura (AFC)**: è spenta di serie. Se la accendi, SunKey sposta il VFO per tenere il segnale sul pitch.
- **Intensità**, **Bianco dei segnali forti** e **Zoom interfaccia**: servono a regolare la cascata e la dimensione della finestra. Lo zoom è utile sugli schermi grandi ad alta risoluzione.
- **Skimmer**: la larghezza di banda del flusso IQ (48, 96 o 192 kHz) e quanti segnali decodificare con DeepCW.

![Impostazioni, terza parte](manual/it/settings-3.png)

- **Nominativi decodificati** e **Ultimo e penultimo 599**: scegli dove vederli, **solo su SunKey**, **solo su ExpertSDR3** o **su entrambi** (di serie: entrambi). Su ExpertSDR3 arrivano come spot sul panorama: i nominativi in verde, il 599 come «599-NOMINATIVO» in rosso (l'ultimo) e in arancione (il penultimo).
- **Spot ai programmi di log**: SunKey fa da piccolo DX cluster su `telnet://localhost:7300` con le stazioni trovate dallo skimmer.
- **DX cluster**: indirizzo e porta del cluster da cui prendere gli spot (vedi il paragrafo 9).
- **Cambio di frequenza**: pulisce lo schermo quando cambi frequenza.
- **Aggiornamenti**: controllo delle nuove versioni all'avvio e poi ogni 2 ore.
- **Database nominativi**: il file SCP.DB, MASTER.SCP o MASTER.DTA (vedi il paragrafo 10).

Premi **Salva** per confermare.

## 5. La schermata Decodifica

![Schermata Decodifica](manual/it/decode.png)

### Barra in alto

- **Pallino**: verde se la radio è collegata e in CW, rosso mentre trasmetti, arancione se è collegata ma non in CW (o se SunKey aspetta ancora la radio), grigio se non è collegata.
- **Frequenza e modo** del VFO A. Diventano **SPLIT** e **TX** quando servono.
- **XIT**: è un piccolo split in trasmissione per entrare nei pileup, al massimo ±50 Hz. SunKey mette il VFO B a pochi Hz dal VFO A e accende lo SPLIT di ExpertSDR3; quando giri la manopola, il VFO B segue il VFO A.
    - Clic: lo accende e lo spegne.
    - Rotella: ±10 Hz. Maiusc + rotella: ±1 Hz.
    - Clic destro: cambia il segno.
- **WPM, rapporto linea/punto e S/N** della stazione decodificata. Il rapporto si adatta da solo da 2:1 a 4:1.
- **Decodifica / Skimmer / Macro**: le tre schede.
- **◐**: trasparenza della finestra. **📌**: sempre in primo piano. **©**: crediti e aggiornamenti. **⚙**: impostazioni.

### Cascata

La cascata scorre da sinistra a destra. Il presente è a destra e la scala a sinistra è in Hz audio.

- La **riga blu** è il pitch. Le **lettere** compaiono sotto i segni che le hanno prodotte: bianche quando sono sicure, grigie mentre DeepCW ci sta ancora lavorando.
- I **nominativi decodificati** sono in **verde**. Quelli del **DX cluster** sono in **azzurro** con ◆, nella colonna a destra.
- **Clic su una traccia**: la radio va su quel segnale e lo porta sul pitch.
- **Rotella**: velocità di scorrimento. **Ctrl + rotella**: intensità. **Maiusc + rotella**: quanto diventano bianchi i segnali forti. Lo stesso si fa con il cursore **☀**.
- Il **bordo sotto la cascata** si trascina per allargarla.

### Strumenti sopra il testo

- **Cluster**: accende e spegne i nominativi del DX cluster sulla cascata.
- **AFC**: autocentratura del VFO.
- **● Rec**: salva l'ultimo minuto di audio in un WAV in Documenti › SunKey. È utile per segnalare un segnale che non si decodifica bene.
- **✕ Pulisci** (Ctrl + Canc): svuota lo schermo di decodifica.

### Doppio clic su un nominativo

Fai doppio clic su una parola del testo decodificato. SunKey la controlla con **cty.dat**, l'elenco dei prefissi DXCC usato anche da N1MM+, Log4OM e WSJT-X:

- se è un **nominativo valido**, va nella casella **Nominativo** in basso e anche in Log4OM. In alto compare il paese con ✓;

![Nominativo valido](manual/it/dclick-ok.png)

- se **non è un nominativo**, viene scartato e in alto compare un avviso in **rosso** con il motivo.

![Parola scartata](manual/it/dclick-no.png)

### Nominativi del database in arancione

Se hai un database dei nominativi (**MASTER.SCP**, **MASTER.DTA** o **SCP.DB**, vedi il paragrafo 10), ogni parola del testo decodificato che è un nominativo del database diventa **arancione**. Basta **un clic** su una parola arancione e quel nominativo, e solo quello, va nella casella **Nominativo** e in Log4OM.

![Clic su un nominativo arancione](manual/it/scp-click.png)

### Cambio di frequenza

Quando giri la manopola o cambi banda, lo schermo di decodifica si pulisce da solo. Conta uno spostamento di almeno 300 Hz, a manopola ferma. Se vai su un segnale che lo **skimmer** stava già seguendo, lo schermo riparte con il testo che lo skimmer aveva decodificato. I clic sulla cascata non puliscono lo schermo. L'opzione si spegne in ⚙ › Cambio di frequenza.

## 6. Lo skimmer

![Skimmer](manual/it/skimmer.png)

Lo skimmer decodifica tutti i segnali CW della banda ricevuta con il flusso IQ del TCI, fino a 192 kHz.

- La **striscia** in alto mostra lo spettro, i VFO A e B e i segnali trovati. I nominativi del cluster sono in azzurro.
    - Clic: ascolto sul VFO A.
    - Clic destro: trasmissione in split sul VFO B.
    - Rotella: zoom.
    - Le **frecce** rossa e arancione segnano l'ultimo e il penultimo «599» decodificato: in un pileup ti dicono chi ha appena avuto il QSO.
- L'**elenco** mostra per ogni segnale la frequenza, il nominativo (in giallo), la velocità e il testo.
- Gli stessi nominativi e i due 599 compaiono anche sul **panorama di ExpertSDR3**, come spot. In ⚙ scegli se vederli solo su SunKey, solo su ExpertSDR3 o su entrambi.
- **Doppio clic** su una riga: la radio va su quel segnale e SunKey passa alla decodifica, con in cima il testo che lo skimmer aveva già decodificato. Lo skimmer continua a lavorare dietro.
- Lo skimmer si accende quando apri la sua scheda e **resta acceso** anche quando passi alla decodifica o alle macro: l'elenco, gli spot verdi e i 599 continuano ad arrivare, anche su ExpertSDR3. Sulla scheda compare un pallino (**Skimmer ●**). Per spegnerlo usa il tasto **Skimmer acceso** in alto a destra.

![Dallo skimmer alla decodifica](manual/it/from-skimmer.png)

## 7. Trasmissione e macro

In basso ci sono i tasti delle macro **F1–F8**, la riga per scrivere a mano, la casella **Nominativo**, la velocità in WPM, **Log QSO** e **Stop**.

- **Riga di testo**: scrivi e premi **Invio** per trasmettere.
- **Velocità**: rotella o frecce su e giù sulla casella WPM.
- **Esc** o **Stop**: ferma subito la trasmissione.
- **Maiusc + F1…F8**: secondo banco di 8 macro. Tenendo premuto Maiusc, i tasti mostrano il secondo banco.
- Il testo trasmesso scorre in **arancione** sotto, in sincrono con l'aria. Clic destro sulla riga per cancellarla.

### Modificare le macro

Apri la scheda **Macro**:

![Macro, primo banco](manual/it/macro.png)

Ogni macro ha un nome, che compare sul tasto, e un testo. Le modifiche si salvano da sole.

| Scrivi | Diventa |
|---|---|
| `{MYCALL}` | il tuo nominativo |
| `{CALL}` | il nominativo nella casella in basso |
| `{RST}` | il rapporto (di solito 599) |
| `{NR}` | il numero progressivo a tre cifre |
| `{NAME}` | il tuo nome |
| `\|SK\|` `\|KN\|` `\|AR\|` `\|BT\|` | abbreviazioni con le lettere unite |
| `>` | da quel punto **+2 WPM** |
| `<` | da quel punto **−2 WPM** |

Con `>` e `<`, alla fine della macro la velocità torna a quella di base. Per esempio `5NN >TU<` manda «5NN» alla velocità normale e «TU» 2 WPM più veloce.

![Macro, secondo banco (Maiusc)](manual/it/macro-shift.png)

## 8. Log4OM: nominativo e Log QSO

SunKey parla con Log4OM con lo stesso protocollo UDP di **WSJT-X e JTDX**, quindi va bene la connessione che usi già per JTDX.

1. In Log4OM apri **Settings › Program Configuration › Software Integration › Connections**.
2. Se non c'è già, aggiungi una connessione **UDP inbound** di tipo **JT_MESSAGE** sulla porta **2237**, poi attivala e salva.
3. In SunKey › ⚙ › Log QSO lascia attivo **Invio UDP**, con il formato «come WSJT-X/JTDX», indirizzo `127.0.0.1` e porta `2237`.

Il risultato:

- Il **nominativo** che scrivi nella casella in basso, o che prendi con il doppio clic, compare anche nella casella del nominativo di Log4OM, che cerca i dati della stazione.
- **Log QSO** (o **Ctrl + Invio**) apre la finestra del QSO. Controlla i rapporti e premi **Log**: il QSO va a Log4OM e si aggiunge anche al file `Documenti\SunKey\sunkey.adi`, che si importa in qualunque log.

![Log QSO](manual/it/logqso.png)

Se usi un altro programma di log, scegli il formato «ADIF in testo» e una connessione di tipo ADIF_MESSAGE. Altrimenti importa il file .adi.

## 9. DX cluster sulla cascata

SunKey può mostrare sulla cascata e sulla striscia dello skimmer anche i nominativi del **DX cluster**:

- **Con Log4OM**: nelle impostazioni del cluster di Log4OM attiva il **Cluster server** interno, che rimanda a SunKey gli spot ricevuti da Log4OM. Scrivi la sua porta in ⚙ › DX cluster; l'indirizzo è `127.0.0.1`.
- **Con un cluster in rete**: scrivi l'indirizzo e la porta telnet del cluster, per esempio un nodo DX Spider. Il login è il tuo nominativo.

Il tasto **Cluster** sopra il testo accende e spegne gli spot. Gli spot restano validi 20 minuti.

## 10. Nominativi: SCP e cty.dat

- **cty.dat** è già dentro SunKey e serve per il doppio clic sui nominativi. Per aggiornarlo, metti un `cty.dat` più recente (da <https://www.country-files.com>) accanto al programma o in Documenti › SunKey.
- **Database nominativi** (Super Check Partial): SunKey ha già dentro un **SCP.DB** e lo usa da solo. Se preferisci il tuo file (SCP.DB, MASTER.SCP o MASTER.DTA), mettilo accanto al programma o in Documenti/SunKey, oppure sceglilo in ⚙. Con il database lo skimmer preferisce i nominativi noti e corregge quelli sbagliati di un solo punto o linea, e nel testo decodificato i nominativi del database sono in arancione.

## 11. Aggiornamenti e crediti

![Crediti](manual/it/credits.png)

All'avvio, e poi ogni 2 ore finché resta aperto, SunKey controlla su GitHub se è uscita una nuova versione. L'avviso compare una volta sola per ogni versione nuova. Se la trova, in alto compare un tasto verde **⬆** che apre la pagina della nuova versione su GitHub, dove scegli il file che preferisci (per esempio l'installer SunKey-Setup.exe). Puoi controllare anche a mano con **©** › **Controlla aggiornamenti**. Il controllo automatico si spegne in ⚙ › Aggiornamenti.

## 12. Tasti rapidi

| Tasto | Cosa fa |
|---|---|
| F1…F8 | macro del primo banco |
| Maiusc + F1…F8 | macro del secondo banco |
| Invio | trasmette il testo scritto |
| Esc | ferma la trasmissione |
| Ctrl + Invio | Log QSO |
| Ctrl + Canc | pulisce lo schermo di decodifica |
| Ctrl + «+» / «−» / 0 | zoom dell'interfaccia |
| Rotella sulla cascata | velocità (Ctrl: intensità, Maiusc: bianco) |
| Rotella su XIT | ±10 Hz (Maiusc: ±1 Hz) |

## 13. Problemi comuni

- **Il pallino resta grigio**: il TCI di ExpertSDR3 non è attivo, oppure indirizzo e porta in ⚙ non sono giusti. Controlla anche il firewall se SunKey gira su un altro PC.
- **Il pallino è arancione**: la radio non è in CW, oppure ExpertSDR3 non ha ancora mandato il suo stato.
- **Non decodifica niente**: controlla che il segnale sia vicino alla riga del pitch e che il pitch in ⚙ corrisponda a quello della radio. Con **● Rec** puoi salvare l'audio e mandarlo per un'analisi.
- **Il QSO non arriva a Log4OM**: controlla che la connessione UDP 2237 di tipo JT_MESSAGE sia attiva in Log4OM e che in SunKey ci sia «Invio UDP». In ogni caso il QSO è salvato nel file .adi.
- **Niente nominativi del cluster**: controlla che il Cluster server di Log4OM sia attivo, la porta in ⚙ e il tasto **Cluster**.
- **macOS dice che l'app è danneggiata o corrotta**: usa il comando `xattr -cr /Applications/SunKey.app` del paragrafo 2.

---

SunKey è software libero (GNU GPL 3.0) ed è fornito senza garanzie. DeepCW è di e04 (licenza MIT, <https://github.com/e04/web-deep-cw-decoder>). cty.dat è di AD1C (<https://www.country-files.com>). Segnalazioni e idee: <https://github.com/IZ0JNY/HF-Sun-SDR/issues>
