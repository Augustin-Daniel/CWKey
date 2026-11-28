// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// Scheda delle macro ispirata a IP-TRX-CTRL (UI/KeyerWindows.cs), Copyright (C) 2026 Costantino Cerrotta IC8TEM
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using HfSunSdr.Settings;

namespace HfSunSdr.App
{
    /// <summary>
    /// Scheda MACRO: i messaggi dei tasti F1–F8 e Maiusc + F1–F8 (nome sul tasto e testo) e i dati che le macro usano
    /// ({MYCALL}, {NAME}, {RST}). Si salva da sola mentre si scrive.
    /// </summary>
    public sealed class MacroEditor : UserControl
    {
        public event Action? Changed;

        public MacroEditor(AppSettings s)
        {
            var mono = new FontFamily("Cascadia Mono, Consolas, Menlo, DejaVu Sans Mono, monospace");
            TextBox Box(string? text, double width = double.NaN, string watermark = "")
            {
                var t = new TextBox { Text = text, Watermark = watermark, FontFamily = mono, Padding = new Thickness(4, 1), MinHeight = 22, FontSize = 12, Margin = new Thickness(0, 1, 4, 1) };
                if (!double.IsNaN(width)) t.Width = width;
                return t;
            }
            var my = Box(s.MyCall, 90, "IZ0JNY");
            var name = Box(s.Name, 80, "nome");
            var rst = Box(s.Rst, 50, "599");
            my.TextChanged += (_, _) => { s.MyCall = (my.Text ?? "").Trim().ToUpperInvariant(); Changed?.Invoke(); };
            name.TextChanged += (_, _) => { s.Name = (name.Text ?? "").Trim().ToUpperInvariant(); Changed?.Invoke(); };
            rst.TextChanged += (_, _) => { s.Rst = (rst.Text ?? "").Trim().ToUpperInvariant(); Changed?.Invoke(); };
            var head = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 2, 0, 4) };
            TextBlock L(string t) => new() { Text = t, VerticalAlignment = VerticalAlignment.Center, FontSize = 11, Foreground = Brushes.Gray, Margin = new Thickness(0, 0, 4, 0) };
            head.Children.AddRange(new Control[] { L("{MYCALL}"), my, L("{NAME}"), name, L("{RST}"), rst });

            var g = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,82,*") };
            for (int i = 0; i < AppSettings.MacroCount; i++)
            {
                int idx = i;
                g.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
                var l = new TextBlock { Text = i < 8 ? $"F{i + 1}" : $"⇧F{i - 7}", VerticalAlignment = VerticalAlignment.Center, FontSize = 11, Margin = new Thickness(0, i == 8 ? 8 : 0, 4, 0), Foreground = i < 8 ? Brushes.White : Brushes.LightSkyBlue };
                var n = Box(s.Macros[i].Name);
                var t = Box(s.Macros[i].Text);
                n.TextChanged += (_, _) => { s.Macros[idx].Name = (n.Text ?? "").Trim(); Changed?.Invoke(); };
                t.TextChanged += (_, _) => { s.Macros[idx].Text = (t.Text ?? "").ToUpperInvariant(); Changed?.Invoke(); };
                Grid.SetRow(l, i); Grid.SetRow(n, i); Grid.SetRow(t, i);
                Grid.SetColumn(n, 1); Grid.SetColumn(t, 2);
                g.Children.Add(l); g.Children.Add(n); g.Children.Add(t);
            }
            var help = new TextBlock
            {
                TextWrapping = TextWrapping.Wrap, FontSize = 10, Foreground = Brushes.Gray, Margin = new Thickness(0, 4, 0, 0),
                Text = "{MYCALL} il mio nominativo · {CALL} il corrispondente (casella in basso) · {RST} rapporto · {NR} numero progressivo · {NAME} il mio nome. " +
                       "⇧F1–⇧F8: secondo banco, con Maiusc + F1…F8 o Maiusc + clic sul tasto (tenendo premuto Maiusc i tasti mostrano il secondo banco). " +
                       "|SK| |KN| |AR| |BT| abbreviazioni unite; > e < cambiano la velocità di 5 WPM (keyer di ExpertSDR3)."
            };
            var root = new StackPanel();
            root.Children.AddRange(new Control[] { head, g, help });
            Content = new ScrollViewer { Content = root };
        }
    }

    /// <summary>Log QSO: dati del collegamento da mandare al programma di log (Log4OM) in ADIF.</summary>
    /// <summary>Autori, licenza e componenti di terzi.</summary>
    public sealed class CreditsWindow : Window
    {
        public static Version AppVersion => typeof(CreditsWindow).Assembly.GetName().Version ?? new Version(0, 0, 0);

        /// <summary>Apre un indirizzo nel browser del sistema.</summary>
        public static void Open(Visual from, string url)
        {
            try { _ = TopLevel.GetTopLevel(from)?.Launcher.LaunchUriAsync(new Uri(url)); } catch { }
        }

        public CreditsWindow()
        {
            Title = "Credits";
            Width = 460; SizeToContent = SizeToContent.Height;
            FontSize = 12;
            CanResize = false;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            string ver = AppVersion.ToString(3);
            var p = new StackPanel { Margin = new Thickness(16), Spacing = 6 };
            TextBlock T(string s, double size = 12, FontWeight w = FontWeight.Normal, IBrush? fg = null) =>
                new() { Text = s, FontSize = size, FontWeight = w, TextWrapping = TextWrapping.Wrap, Foreground = fg ?? Brushes.White };
            var grey = new SolidColorBrush(Color.FromRgb(170, 180, 190));
            p.Children.Add(T($"SunKey {ver}", 18, FontWeight.Bold));
            p.Children.Add(T("Decodificatore, skimmer e keyer CW per SunSDR via TCI"));
            p.Children.Add(T("Sviluppato da IZ0JNY, con IC8TEM (Costantino Cerrotta) come co-sviluppatore: collegamento TCI, decodificatore, cascata e macro vengono dal suo IP-TRX-CTRL.", 12, FontWeight.SemiBold));
            p.Children.Add(T("Software libero sotto licenza GNU General Public License 3.0 o successiva (GPL 3.0). Senza alcuna garanzia.\nCodice sorgente: https://github.com/IZ0JNY/HF-Sun-SDR"));
            p.Children.Add(T("Componenti di terzi", 13, FontWeight.Bold));
            p.Children.Add(T("• IP-TRX-CTRL — IC8TEM: github.com/ic8tem/IP-TRX-CTRL\n" +
                             "• DeepCW, rete neurale per il CW — e04, licenza MIT: github.com/e04/web-deep-cw-decoder e github.com/e04/deepcw-engine (modello model_narrow.onnx)\n" +
                             "• cty.dat (prefissi DXCC) — AD1C, country-files.com\n" +
                             "• Specifica TCI — Expert Electronics, MIT\n" +
                             "• Avalonia UI, .NET, ONNX Runtime, Microsoft.Data.Sqlite — MIT; SQLite — pubblico dominio", 11, FontWeight.Normal, grey));
            var result = T("", 11, FontWeight.Normal, grey);
            var check = new Button { Content = "Controlla aggiornamenti" };
            var get = new Button { Content = "Scarica", IsVisible = false, Background = new SolidColorBrush(Color.FromRgb(40, 110, 60)) };
            var page = new Button { Content = "Pagina del progetto" };
            page.Click += (_, _) => Open(this, "https://github.com/IZ0JNY/HF-Sun-SDR");
            string? url = null;
            get.Click += (_, _) => { if (url != null) Open(this, url); };
            check.Click += async (_, _) =>
            {
                result.Text = "Controllo su GitHub…"; check.IsEnabled = false;
                try
                {
                    var u = await HfSunSdr.Update.UpdateCheck.CheckAsync(AppVersion);
                    if (u == null) result.Text = $"Hai già l'ultima versione ({ver}).";
                    else { url = u.DownloadUrl; get.IsVisible = true; result.Text = $"È uscita la versione {u.Version.ToString(3)}" + (u.FileName.Length > 0 ? $": {u.FileName}" : ""); }
                }
                catch (Exception ex) { result.Text = "GitHub non risponde: " + ex.Message; }
                check.IsEnabled = true;
            };
            var ok = new Button { Content = "Chiudi", IsDefault = true, IsCancel = true };
            ok.Click += (_, _) => Close();
            var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, Margin = new Thickness(0, 8, 0, 0) };
            row.Children.AddRange(new Control[] { check, get, page, ok });
            p.Children.Add(row);
            p.Children.Add(result);
            Content = p;
        }
    }

    public sealed class QsoWindow : Window
    {
        public QsoWindow(HfSunSdr.Logging.Qso q)
        {
            Title = "Log QSO";
            Width = 340; SizeToContent = SizeToContent.Height;
            FontSize = 12;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            var mono = new FontFamily("Cascadia Mono, Consolas, Menlo, DejaVu Sans Mono, monospace");
            var g = new Grid { ColumnDefinitions = new ColumnDefinitions("110,*"), Margin = new Thickness(12) };
            int row = 0;
            TextBox Add(string label, string value)
            {
                g.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
                var l = new TextBlock { Text = label, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 3, 8, 3) };
                var t = new TextBox { Text = value, FontFamily = mono, Margin = new Thickness(0, 2) };
                Grid.SetRow(l, row); Grid.SetRow(t, row); Grid.SetColumn(t, 1);
                g.Children.Add(l); g.Children.Add(t);
                row++;
                return t;
            }
            var call = Add("Nominativo", q.Call);
            var sent = Add("RST dato", q.RstSent);
            var rcvd = Add("RST ricevuto", q.RstRcvd);
            var name = Add("Nome", q.Name);
            var comment = Add("Note", q.Comment);
            string qrg = (q.FrequencyHz / 1000.0).ToString("0.00", CultureInfo.InvariantCulture);
            string split = q.TxFrequencyHz > 0 && q.TxFrequencyHz != q.FrequencyHz ? $" (TX {(q.TxFrequencyHz / 1000.0).ToString("0.00", CultureInfo.InvariantCulture)})" : "";
            var info = new TextBlock
            {
                Text = $"{qrg} kHz{split} {HfSunSdr.Logging.Adif.Band(q.TxFrequencyHz > 0 ? q.TxFrequencyHz : q.FrequencyHz)} {q.Mode} · inizio {q.StartUtc:HH:mm} UTC, fine {q.EndUtc:HH:mm} UTC",
                Foreground = Brushes.Gray, FontSize = 11, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(12, 0, 12, 8)
            };
            var ok = new Button { Content = "Log", IsDefault = true, Margin = new Thickness(0, 0, 6, 0) };
            var cancel = new Button { Content = "Annulla", IsCancel = true };
            ok.Click += (_, _) =>
            {
                q.Call = (call.Text ?? "").Trim().ToUpperInvariant();
                q.RstSent = (sent.Text ?? "").Trim().ToUpperInvariant();
                q.RstRcvd = (rcvd.Text ?? "").Trim().ToUpperInvariant();
                q.Name = (name.Text ?? "").Trim();
                q.Comment = (comment.Text ?? "").Trim();
                if (q.Call.Length == 0) { call.Focus(); return; }
                Close(true);
            };
            cancel.Click += (_, _) => Close(false);
            var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(12, 0, 12, 12) };
            buttons.Children.AddRange(new Control[] { ok, cancel });
            var root = new StackPanel();
            root.Children.AddRange(new Control[] { g, info, buttons });
            Content = root;
            Opened += (_, _) => { (call.Text?.Length > 0 ? rcvd : call).Focus(); };
        }
    }

    /// <summary>Impostazioni: collegamento TCI, decodificatore, skimmer, dati dell'operatore.</summary>
    public sealed class SettingsWindow : Window
    {
        public SettingsWindow(AppSettings s)
        {
            Title = "Impostazioni";
            Width = 420; SizeToContent = SizeToContent.Height;
            FontSize = 12;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            var g = new Grid { ColumnDefinitions = new ColumnDefinitions("170,*"), Margin = new Thickness(12) };
            int row = 0;
            T Add<T>(string label, T c) where T : Control
            {
                g.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
                var l = new TextBlock { Text = label, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 3, 8, 3) };
                Grid.SetRow(l, row); Grid.SetRow(c, row); Grid.SetColumn(c, 1);
                c.Margin = new Thickness(0, 2);
                g.Children.Add(l); g.Children.Add(c);
                row++;
                return c;
            }
            void Head(string text)
            {
                g.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
                var h = new TextBlock { Text = text, FontWeight = FontWeight.SemiBold, Margin = new Thickness(0, row == 0 ? 0 : 10, 0, 2), Foreground = Brushes.LightSkyBlue };
                Grid.SetRow(h, row); Grid.SetColumnSpan(h, 2);
                g.Children.Add(h);
                row++;
            }
            NumericUpDown Num(double v, double min, double max, double inc, string fmt = "0") =>
                new() { Value = (decimal)v, Minimum = (decimal)min, Maximum = (decimal)max, Increment = (decimal)inc, FormatString = fmt };

            Head("Collegamento TCI (ExpertSDR3 › Opzioni › TCI)");
            var host = Add("Indirizzo", new TextBox { Text = s.TciHost });
            var port = Add("Porta", Num(s.TciPort, 1, 65535, 1));
            var rx = Add("Ricevitore (TRX)", Num(s.Receiver, 0, 3, 1));

            Head("Operatore");
            var my = Add("Il mio nominativo", new TextBox { Text = s.MyCall });
            var name = Add("Il mio nome", new TextBox { Text = s.Name });
            var rst = Add("Rapporto {RST}", new TextBox { Text = s.Rst });
            var nr = Add("Numero {NR}", Num(s.Nr, 1, 99999, 1));
            var ptt = Add("Ritardo PTT → CW (ms)", Num(s.PttDelayMs, 0, 1000, 5));

            Head("Log QSO (Log4OM)");
            var logUdp = Add("Invio UDP", new CheckBox { IsChecked = s.LogUdpOn, Content = "manda il QSO al programma di log" });
            var logFmt = Add("Formato", new ComboBox { ItemsSource = new[] { "come WSJT-X/JTDX (Logged ADIF)", "come WSJT-X (QSO Logged)", "ADIF in testo" }, SelectedIndex = s.LogFormat });
            ToolTip.SetTip(logFmt, "Come WSJT-X/JTDX: va bene la connessione UDP in ingresso di Log4OM che già usi per JTDX (tipo JT_MESSAGE, di solito porta 2237). " +
                "ADIF in testo: serve una connessione di tipo ADIF_MESSAGE (per esempio sulla porta 2333)");
            var logHost = Add("Indirizzo", new TextBox { Text = s.LogUdpHost });
            var logPort = Add("Porta UDP", Num(s.LogUdpPort, 1, 65535, 1));
            var logFile = Add("File ADIF", new TextBox { Text = s.LogFile, Watermark = "Documenti › SunKey › sunkey.adi" });
            ToolTip.SetTip(logFile, "Ogni QSO si aggiunge anche a questo file: si importa in qualunque log se l'invio UDP non è arrivato");
            ToolTip.SetTip(ptt, "Attesa tra il passaggio in trasmissione e il primo segno CW, per dare tempo ai relè di amplificatore e antenna (CW_MACROS_DELAY di ExpertSDR3)");

            Head("Decodificatore");
            var deep = Add("Motore", new CheckBox { IsChecked = s.UseDeep, Content = "DeepCW, rete neurale (se no: classico)" });
            ToolTip.SetTip(deep, "DeepCW sbaglia molto meno con rumore, QSB e stazioni vicine; il testo arriva con circa 2 secondi di ritardo");
            var autoPitch = Add("Pitch dalla radio", new CheckBox { IsChecked = s.AutoPitch, Content = "dal filtro di ricezione di ExpertSDR3" });
            var pitch = Add("Pitch CW (Hz)", Num(s.PitchHz, 200, 1500, 10));
            var track = Add("Aggancio automatico", new CheckBox { IsChecked = s.AutoTrack, Content = "segue il segnale vicino al pitch" });
            var thr = Add("Soglia (classico, 0,25–0,75)", Num(s.Threshold, 0.25, 0.75, 0.05, "0.00"));
            var afc = Add("Autocentratura (AFC)", new CheckBox { IsChecked = s.AutoCenter, Content = "sposta il VFO per tenere il segnale sul pitch (spenta: il decodificatore insegue da solo)" });
            var wpm = Add("Velocità RX fissa (classico)", Num(s.FixedRxWpm, 0, 60, 1));
            ToolTip.SetTip(wpm, "Solo per il decodificatore classico; 0 = automatica. DeepCW trova la velocità da solo");
            var inten = Add("Intensità cascata", new Slider { Minimum = 0, Maximum = 100, Value = s.Intensity });
            ToolTip.SetTip(inten, "Anche con Ctrl + rotella sulla cascata; la rotella da sola cambia la velocità");
            var white = Add("Bianco dei segnali forti", new Slider { Minimum = 0, Maximum = 100, Value = s.WaterfallWhite });
            ToolTip.SetTip(white, "A sinistra i segnali fortissimi restano verdi e non abbagliano; anche con Maiusc + rotella sulla cascata");
            var zoom = Add("Zoom interfaccia", new ComboBox { ItemsSource = new[] { "Automatico", "100 %", "125 %", "150 %", "175 %", "200 %", "250 %" }, SelectedIndex = s.UiScale switch { <= 0 => 0, < 1.13 => 1, < 1.38 => 2, < 1.63 => 3, < 1.88 => 4, < 2.25 => 5, _ => 6 } });
            ToolTip.SetTip(zoom, "Per gli schermi grandi ad alta risoluzione; anche con Ctrl + «+», Ctrl + «−» e Ctrl + 0");

            Head("Skimmer (flusso IQ)");
            var iq = Add("Larghezza di banda", new ComboBox { ItemsSource = new[] { "48 kHz", "96 kHz", "192 kHz" }, SelectedIndex = s.IqRate switch { 48000 => 0, 192000 => 2, _ => 1 } });
            var det = Add("Soglia di rilevamento (dB)", Num(s.SkimmerDetectDb, 4, 20, 1));
            var deepN = Add("Segnali con DeepCW", Num(s.SkimmerDeepChannels, 0, 200, 4));
            ToolTip.SetTip(deepN, "I segnali più forti dello skimmer decodificati con la rete neurale; ognuno costa circa lo 0,6 % di un core (i calcoli si dividono sui core del PC)");
            var mir = Add("Spettro rovesciato", new CheckBox { IsChecked = s.SkimmerMirror, Content = "scambia I e Q" });
            var spotOn = Add("Spot ai programmi di log", new CheckBox { IsChecked = s.SpotServerOn, Content = "server Telnet su localhost" });
            var spotPort = Add("Porta Telnet", Num(s.SpotServerPort, 1, 65535, 1));
            Head("DX cluster (nominativi sulla cascata)");
            var clOn = Add("Cluster", new CheckBox { IsChecked = s.ClusterOn, Content = "mostra gli spot del cluster" });
            var clHost = Add("Indirizzo", new TextBox { Text = s.ClusterHost, Watermark = "127.0.0.1 = Log4OM su questo PC" });
            var clPort = Add("Porta Telnet", Num(s.ClusterPort, 1, 65535, 1));
            ToolTip.SetTip(clHost, "In Log4OM: Impostazioni › Cluster › attiva il «Cluster server» interno (rimanda gli spot che Log4OM riceve) e scrivi qui la sua porta. Va bene anche un DX cluster qualunque (host e porta telnet): il login è il tuo nominativo");
            var qsyClear = Add("Cambio di frequenza", new CheckBox { IsChecked = s.ClearOnQsy, Content = "pulisci lo schermo di decodifica" });
            ToolTip.SetTip(qsyClear, "Quando giri la manopola o cambi banda (spostamenti da 300 Hz in su, a manopola ferma) il testo decodificato si cancella. Non vale per i clic sulla cascata e per il doppio clic nello skimmer");
            var upd = Add("Aggiornamenti", new CheckBox { IsChecked = s.CheckUpdates, Content = "controlla su GitHub all'avvio" });
            var scp = Add("Database nominativi", new TextBox { Text = s.ScpPath, Watermark = "SCP.DB o MASTER.SCP (vuoto: accanto al programma)" });
            ToolTip.SetTip(scp, "Percorso del file SCP.DB (SQLite) o MASTER.SCP: lo skimmer preferisce i nominativi noti e corregge quelli quasi giusti");

            var ok = new Button { Content = "Salva", IsDefault = true, Margin = new Thickness(0, 0, 6, 0) };
            var cancel = new Button { Content = "Annulla", IsCancel = true };
            ok.Click += (_, _) =>
            {
                s.TciHost = (host.Text ?? "127.0.0.1").Trim();
                s.TciPort = (int)(port.Value ?? 40001);
                s.Receiver = (int)(rx.Value ?? 0);
                s.MyCall = (my.Text ?? "").Trim().ToUpperInvariant();
                s.Name = (name.Text ?? "").Trim().ToUpperInvariant();
                s.Rst = (rst.Text ?? "599").Trim().ToUpperInvariant();
                s.Nr = (int)(nr.Value ?? 1);
                s.PttDelayMs = (int)(ptt.Value ?? 30);
                s.LogUdpOn = logUdp.IsChecked == true;
                s.LogFormat = Math.Max(0, logFmt.SelectedIndex);
                s.LogUdpHost = string.IsNullOrWhiteSpace(logHost.Text) ? "127.0.0.1" : logHost.Text.Trim();
                s.LogUdpPort = (int)(logPort.Value ?? 2237);
                s.LogFile = (logFile.Text ?? "").Trim().Trim('"');
                s.PitchHz = (double)(pitch.Value ?? 600);
                s.UseDeep = deep.IsChecked == true;
                s.AutoPitch = autoPitch.IsChecked == true;
                s.ScpPath = (scp.Text ?? "").Trim().Trim('"');
                s.AutoTrack = track.IsChecked == true;
                s.AutoCenter = afc.IsChecked == true;
                s.Threshold = (double)(thr.Value ?? 0.45m);
                s.FixedRxWpm = (int)(wpm.Value ?? 0);
                s.Intensity = inten.Value;
                s.WaterfallWhite = Math.Round(white.Value);
                s.UiScale = zoom.SelectedIndex switch { 0 => 0, 1 => 1, 2 => 1.25, 3 => 1.5, 4 => 1.75, 5 => 2, _ => 2.5 };
                s.IqRate = iq.SelectedIndex switch { 0 => 48000, 2 => 192000, _ => 96000 };
                s.SkimmerDetectDb = (double)(det.Value ?? 8);
                s.SkimmerMirror = mir.IsChecked == true;
                s.SkimmerDeepChannels = (int)(deepN.Value ?? 48);
                s.SpotServerOn = spotOn.IsChecked == true;
                s.SpotServerPort = (int)(spotPort.Value ?? 7300);
                s.ClusterOn = clOn.IsChecked == true;
                s.CheckUpdates = upd.IsChecked == true;
                s.ClearOnQsy = qsyClear.IsChecked == true;
                s.ClusterHost = string.IsNullOrWhiteSpace(clHost.Text) ? "127.0.0.1" : clHost.Text.Trim();
                s.ClusterPort = (int)(clPort.Value ?? 7373);
                Close(true);
            };
            cancel.Click += (_, _) => Close(false);
            var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(12, 0, 12, 12) };
            buttons.Children.Add(ok); buttons.Children.Add(cancel);
            var root = new StackPanel();
            root.Children.Add(g); root.Children.Add(buttons);
            Content = new ScrollViewer { Content = root, MaxHeight = 700 };
        }
    }
}
