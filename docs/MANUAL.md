# SunKey — User manual

**CW decoder, skimmer and keyer for SunSDR via TCI**

Version 0.5 · Developed by IZ0JNY with IC8TEM · GNU GPL 3.0 license · <https://github.com/IZ0JNY/HF-Sun-SDR>

---

## 1. What SunKey is

SunKey is a lightweight CW program for **SunSDR** radios (and other radios running **ExpertSDR3**). It connects to ExpertSDR3 over **TCI**, so you need no audio cables, no virtual sound cards and no serial ports. One window gives you:

- **decoding** of the signal you are listening to, with the **DeepCW** neural network or a classic decoder;
- a **horizontal waterfall** with the letters under the marks and the callsigns next to the signals;
- the **skimmer**, which decodes the whole visible band;
- the **keyer** with 16 macros, a line for typing by hand and XIT for pileups;
- **Log QSO** to Log4OM and to an ADIF file.

SunKey never changes your reception: it reads the pitch from the radio and the decoder follows the station by itself.

## 2. Installation

All files are on the **Releases** page: <https://github.com/IZ0JNY/HF-Sun-SDR/releases/latest>

### Windows 10 and 11 (64-bit)

There are two choices:

- **SunKey-Setup.exe** (recommended): the installer. It first asks for the language (Italian or English), which is also the language of the program. It adds SunKey to the Start menu and, if you want, to the desktop. It also installs this manual.
- **SunKey.exe**: the program as a single file, with no installation. Put it in any folder and double-click it.

The program is not digitally signed, so Windows SmartScreen may say "Windows protected your PC". Choose **More info** and then **Run anyway**.

### Linux (x86_64)

1. Download **SunKey-x86_64.AppImage**.
2. Make it executable: right-click › Properties › Permissions › "Allow executing", or `chmod +x SunKey-x86_64.AppImage` in a terminal.
3. Double-click it.

### macOS (Apple Silicon and Intel)

1. Download **SunKey-macOS-AppleSilicon.zip** for Macs with an M1, M2, M3 or M4 chip, or **SunKey-macOS-Intel.zip** for Macs with an Intel processor.
2. Unzip it and drag **SunKey** to the Applications folder.
3. The app is not signed by Apple (it is free software, without a paid certificate), so the first time macOS blocks it and may say it "is damaged". It is not: it is only the macOS quarantine. Open Terminal (Applications › Utilities › Terminal), type this command and press Return:
    `xattr -cr /Applications/SunKey.app`
4. Start SunKey. If a warning still appears, go to **System Settings › Privacy & Security** and click **Open Anyway** at the bottom.

The same instructions are in the **LEGGIMI - README.txt** file inside the zip.

ExpertSDR3 runs on Windows. On Linux and macOS, SunKey connects over the network to the Windows PC running ExpertSDR3 (see section 4).

## 3. Setting up ExpertSDR3

1. In ExpertSDR3 open **Options › TCI** and enable the TCI server. The port is usually **40001**.
2. If SunKey runs on another computer, the TCI must accept network connections. Note the IP address of the ExpertSDR3 PC.
3. Put the radio in **CW** (CWU or CWL). SunKey reads frequency, mode and pitch by itself.
4. The **pitch** is taken from the ExpertSDR3 receive filter. If SunKey cannot work it out, set it in ⚙ to the same value as the radio.

## 4. First start and settings (⚙)

On first start SunKey connects by itself to `127.0.0.1:40001`, which is ExpertSDR3 on the same PC. The dot at the top left turns **green** when the radio answers. Open the settings with the **⚙** button at the top right.

![Settings, first part](manual/en/settings-1.png)

- **Lingua / Language**: Italian, English or automatic. Automatic uses the language chosen in the installer or, if there is none, the system language. A new language applies from the next start.
- **TCI connection**: ExpertSDR3 address and port. Use `127.0.0.1` on the same PC, otherwise the IP of the radio PC. **Receiver** selects TRX 0 or 1.
- **Operator**: your callsign, name, report and serial number, used by the macros.
- **PTT → CW delay**: the time between switching to transmit and the first CW element, so amplifier and antenna relays can settle. It starts at 30 ms.
- **Log QSO (Log4OM)**: see section 8.

![Settings, second part](manual/en/settings-2.png)

- **Decoder**:
    - **DeepCW** engine: the neural network. It makes far fewer errors with noise, QSB and nearby stations, and the text arrives about 2 seconds late.
    - **Classic** engine: answers at once but is less robust.
- **Pitch from the radio** and **Automatic lock**: leave them on.
- **Auto-centering (AFC)**: off by default. When on, SunKey moves the VFO to keep the signal on the pitch.
- **Intensity**, **White of strong signals** and **Interface zoom**: adjust the waterfall and the window size. Zoom helps on large high-resolution screens.
- **Skimmer**: IQ bandwidth (48, 96 or 192 kHz) and how many signals to decode with DeepCW.

![Settings, third part](manual/en/settings-3.png)

- **Decoded callsigns** and **Last and previous 599**: choose where they appear, **on SunKey only**, **on ExpertSDR3 only** or **on both** (default: both). On ExpertSDR3 they arrive as spots on the panorama: callsigns in green, the 599 as "599-CALL" in red (the last one) and orange (the previous one).
- **Spots to logging programs**: SunKey works as a small DX cluster on `telnet://localhost:7300` with the stations found by the skimmer.
- **DX cluster**: address and port of the cluster that supplies the spots (see section 9).
- **Frequency change**: clears the screen when you change frequency.
- **Updates**: checks for new versions at startup and then every 2 hours.
- **Callsign database**: the SCP.DB, MASTER.SCP or MASTER.DTA file (see section 10).

Press **Save** to confirm.

## 5. The Decode screen

![Decode screen](manual/en/decode.png)

### Top bar

- **Dot**: green when the radio is connected and in CW, red while you transmit, orange when it is connected but not in CW (or SunKey is still waiting for the radio), grey when it is not connected.
- **Frequency and mode** of VFO A, with **SPLIT** and **TX** shown when they apply.
- **XIT**: a small transmit split for pileups, at most ±50 Hz. SunKey puts VFO B a few Hz away from VFO A and turns on the ExpertSDR3 SPLIT; when you turn the knob, VFO B follows VFO A.
    - Click: turns it on and off.
    - Wheel: ±10 Hz. Shift + wheel: ±1 Hz.
    - Right-click: flips the sign.
- **WPM, dash/dot ratio and S/N** of the decoded station. The ratio adapts by itself from 2:1 to 4:1.
- **Decode / Skimmer / Macro**: the three tabs.
- **◐**: window transparency. **📌**: always on top. **©**: credits and updates. **⚙**: settings.

### Waterfall

The waterfall scrolls from left to right. The present is on the right and the scale on the left is in audio Hz.

- The **blue line** is the pitch. **Letters** appear under the marks that produced them: white when certain, grey while DeepCW is still working on them.
- **Decoded callsigns** are in **green**. **DX cluster** callsigns are in **light blue** with ◆, in the right-hand column.
- **Click a trace**: the radio goes to that signal and brings it onto the pitch.
- **Wheel**: scroll speed. **Ctrl + wheel**: intensity. **Shift + wheel**: how white strong signals become. The **☀** slider does the same.
- **Drag the edge** below the waterfall to make it taller.

### Tools above the text

- **Cluster**: turns DX cluster callsigns on the waterfall on and off.
- **AFC**: VFO auto-centering.
- **● Rec**: saves the last minute of audio to a WAV file in Documents › SunKey. Use it to report a signal that does not decode well.
- **✕ Clear** (Ctrl + Del): empties the decode screen.

### Double-click a callsign

Double-click a word in the decoded text. SunKey checks it against **cty.dat**, the DXCC prefix list also used by N1MM+, Log4OM and WSJT-X:

- if it is a **valid callsign**, it goes to the **Callsign** box at the bottom and to Log4OM, and the country is shown at the top with ✓;

![Valid callsign](manual/en/dclick-ok.png)

- if it is **not a callsign**, it is discarded and a **red** warning at the top tells you why.

![Discarded word](manual/en/dclick-no.png)

### Database callsigns in orange

If you have a callsign database (**MASTER.SCP**, **MASTER.DTA** or **SCP.DB**, see section 10), every word in the decoded text that is a callsign in the database turns **orange**. **A single click** on an orange word puts that callsign, and only that, in the **Callsign** box and in Log4OM.

![Click on an orange callsign](manual/en/scp-click.png)

### Frequency change

When you turn the knob or change band, the decode screen clears by itself. A move counts when it is at least 300 Hz and the knob has stopped. If you go to a signal the **skimmer** was already following, the screen starts again with the text the skimmer had decoded. Clicks on the waterfall do not clear it. Turn this off in ⚙ › Frequency change.

## 6. The skimmer

![Skimmer](manual/en/skimmer.png)

The skimmer decodes every CW signal in the band received through the TCI IQ stream, up to 192 kHz.

- The **strip** at the top shows the spectrum, VFOs A and B and the signals found. Cluster callsigns are in light blue.
    - Click: listen on VFO A.
    - Right-click: transmit in split on VFO B.
    - Wheel: zoom.
    - The red and orange **arrows** mark the last and the previous "599" decoded. In a pileup they show who has just worked the DX.
- The **list** shows each signal's frequency, callsign (in yellow), speed and text.
- The same callsigns and the two 599s also appear on the **ExpertSDR3 panorama**, as spots. In ⚙ choose whether to see them on SunKey only, on ExpertSDR3 only or on both.
- **Double-click** a row: the radio goes to that signal and SunKey switches to Decode, with the text the skimmer had already decoded at the top. The skimmer keeps working in the background.
- The skimmer starts when you open its tab and **stays on** when you switch to Decode or Macros: the list, the green spots and the 599s keep coming, on ExpertSDR3 too. The tab shows a dot (**Skimmer ●**). To turn it off use the **Skimmer on** button at the top right.

![From the skimmer to Decode](manual/en/from-skimmer.png)

## 7. Transmitting and macros

At the bottom are the macro keys **F1–F8**, the line for typing by hand, the **Callsign** box, the speed in WPM, **Log QSO** and **Stop**.

- **Text line**: type and press **Enter** to transmit.
- **Speed**: wheel or up/down arrows on the WPM box.
- **Esc** or **Stop**: stops transmitting at once.
- **Shift + F1…F8**: second bank of 8 macros. While Shift is held, the keys show the second bank.
- The transmitted text scrolls in **orange** below, in step with what goes on the air. Right-click the line to clear it.

### Editing the macros

Open the **Macro** tab:

![Macros, first bank](manual/en/macro.png)

Each macro has a name, shown on the key, and a text. Changes are saved automatically.

| You type | It becomes |
|---|---|
| `{MYCALL}` | your callsign |
| `{CALL}` | the callsign in the box at the bottom |
| `{RST}` | the report (usually 599) |
| `{NR}` | the three-digit serial number |
| `{NAME}` | your name |
| `\|SK\|` `\|KN\|` `\|AR\|` `\|BT\|` | prosigns sent as joined letters |
| `>` | **+2 WPM** from that point |
| `<` | **−2 WPM** from that point |

With `>` and `<`, the speed returns to the base speed at the end of the macro. For example `5NN >TU<` sends "5NN" at normal speed and "TU" 2 WPM faster.

![Macros, second bank (Shift)](manual/en/macro-shift.png)

## 8. Log4OM: callsign and Log QSO

SunKey talks to Log4OM with the same UDP protocol as **WSJT-X and JTDX**, so the connection you already use for JTDX works.

1. In Log4OM open **Settings › Program Configuration › Software Integration › Connections**.
2. If it is not there yet, add an **inbound UDP** connection of type **JT_MESSAGE** on port **2237**, enable it and save.
3. In SunKey › ⚙ › Log QSO keep **UDP send** on, with the format "like WSJT-X/JTDX", address `127.0.0.1` and port `2237`.

What happens:

- The **callsign** you type in the box at the bottom, or pick with a double-click, also appears in the Log4OM callsign box, and Log4OM looks up the station.
- **Log QSO** (or **Ctrl + Enter**) opens the QSO window. Check the reports and press **Log**: the QSO goes to Log4OM and is also appended to `Documents\SunKey\sunkey.adi`, which any logger can import.

![Log QSO](manual/en/logqso.png)

With another logging program, choose the "plain ADIF text" format and an ADIF_MESSAGE connection, or import the .adi file.

## 9. DX cluster on the waterfall

SunKey can also show **DX cluster** callsigns on the waterfall and on the skimmer strip:

- **With Log4OM**: in the Log4OM cluster settings, enable the internal **Cluster server**, which forwards the spots Log4OM receives to SunKey. Enter its port in ⚙ › DX cluster; the address is `127.0.0.1`.
- **With a network cluster**: enter the cluster's telnet address and port, for example a DX Spider node. The login is your callsign.

The **Cluster** button above the text turns the spots on and off. Spots stay valid for 20 minutes.

## 10. Callsigns: SCP and cty.dat

- **cty.dat** is built into SunKey and is used for the callsign double-click. To update it, put a newer `cty.dat` (from <https://www.country-files.com>) next to the program or in Documents › SunKey.
- **Callsign database** (Super Check Partial): SunKey comes with an **SCP.DB** built in and uses it by itself. If you prefer your own file (SCP.DB, MASTER.SCP or MASTER.DTA), put it next to the program or in Documents/SunKey, or choose it in ⚙. With the database the skimmer prefers known callsigns and fixes ones that are wrong by a single dot or dash, and in the decoded text the database callsigns are orange.

## 11. Updates and credits

![Credits](manual/en/credits.png)

At startup, and then every 2 hours while it stays open, SunKey checks GitHub for a new version. The notice appears only once for each new version. If there is one, a green **⬆** button appears at the top and opens the new version's page on GitHub, where you pick the file you prefer (for example the SunKey-Setup.exe installer). You can also check by hand with **©** › **Check for updates**. Turn the automatic check off in ⚙ › Updates.

## 12. Keyboard shortcuts

| Key | What it does |
|---|---|
| F1…F8 | first-bank macros |
| Shift + F1…F8 | second-bank macros |
| Enter | sends the typed text |
| Esc | stops transmitting |
| Ctrl + Enter | Log QSO |
| Ctrl + Del | clears the decode screen |
| Ctrl + "+" / "−" / 0 | interface zoom |
| Wheel on the waterfall | speed (Ctrl: intensity, Shift: white) |
| Wheel on XIT | ±10 Hz (Shift: ±1 Hz) |

## 13. Troubleshooting

- **The dot stays grey**: the ExpertSDR3 TCI server is off, or the address and port in ⚙ are wrong. If SunKey runs on another PC, check the firewall too.
- **The dot is orange**: the radio is not in CW, or ExpertSDR3 has not sent its state yet.
- **Nothing is decoded**: check that the signal is near the pitch line and that the pitch in ⚙ matches the radio. **● Rec** saves the audio so you can send it for analysis.
- **The QSO does not reach Log4OM**: check that the UDP 2237 JT_MESSAGE connection is enabled in Log4OM and that "UDP send" is on in SunKey. The QSO is saved in the .adi file anyway.
- **No cluster callsigns**: check that the Log4OM Cluster server is on, the port in ⚙ and the **Cluster** button.
- **macOS says the app is damaged**: use the `xattr -cr /Applications/SunKey.app` command from section 2.

---

SunKey is free software (GNU GPL 3.0), provided without warranty. DeepCW is by e04 (MIT license, <https://github.com/e04/web-deep-cw-decoder>). cty.dat is by AD1C (<https://www.country-files.com>). Reports and ideas: <https://github.com/IZ0JNY/HF-Sun-SDR/issues>
