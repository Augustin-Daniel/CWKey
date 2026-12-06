// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// Scheda delle macro ispirata a IP-TRX-CTRL (UI/KeyerWindows.cs), Copyright (C) 2026 Costantino Cerrotta IC8TEM
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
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
        /// <summary>Salva o Annulla: si torna alla schermata di prima.</summary>
        public event Action<bool>? Done;
        private readonly AppSettings _s;
        private (string name, string text)[] _saved = Array.Empty<(string, string)>();

        /// <summary>Ricorda le macro com'erano all'apertura, per Annulla.</summary>
        public void BeginEdit()
        {
            _saved = new (string, string)[AppSettings.MacroCount];
            for (int i = 0; i < AppSettings.MacroCount; i++) _saved[i] = (_s.Macros[i].Name, _s.Macros[i].Text);
        }
        private readonly TextBox[] _names = new TextBox[AppSettings.MacroCount], _texts = new TextBox[AppSettings.MacroCount];
        private bool _loading;

        /// <summary>Riscrive i testi (dopo un cambio in ⚙ del nominativo, del nome o delle zone).</summary>
        public void Reload()
        {
            _loading = true;
            for (int i = 0; i < AppSettings.MacroCount; i++)
            {
                _names[i].Text = _s.ToFriendly(_s.Macros[i].Name);
                _texts[i].Text = _s.ToFriendly(_s.Macros[i].Text);
            }
            _loading = false;
        }

        public MacroEditor(AppSettings s)
        {
            _s = s;
            var mono = new FontFamily("Cascadia Mono, Consolas, Menlo, DejaVu Sans Mono, monospace");
            TextBox Box(string? text)
            {
                return new TextBox { Text = text, FontFamily = mono, Padding = new Thickness(4, 1), MinHeight = 22, FontSize = 12, Margin = new Thickness(0, 1, 4, 1) };
            }
            TextBox? last = null;
            var g = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,96,*") };
            for (int i = 0; i < AppSettings.MacroCount; i++)
            {
                int idx = i;
                g.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
                var l = new TextBlock { Text = i < 8 ? $"F{i + 1}" : $"⇧F{i - 7}", VerticalAlignment = VerticalAlignment.Center, FontSize = 11, Margin = new Thickness(0, i == 8 ? 8 : 0, 4, 0), Foreground = i < 8 ? Brushes.White : Brushes.LightSkyBlue };
                var n = _names[i] = Box(s.ToFriendly(s.Macros[i].Name));
                var t = _texts[i] = Box(s.ToFriendly(s.Macros[i].Text));
                n.TextChanged += (_, _) => { if (_loading) return; s.Macros[idx].Name = s.FromFriendly(n.Text ?? "").Trim(); Changed?.Invoke(); };
                t.TextChanged += (_, _) => { if (_loading) return; s.Macros[idx].Text = s.FromFriendly(t.Text ?? ""); Changed?.Invoke(); };
                t.GotFocus += (_, _) => last = t;
                Grid.SetRow(l, i); Grid.SetRow(n, i); Grid.SetRow(t, i);
                Grid.SetColumn(n, 1); Grid.SetColumn(t, 2);
                g.Children.Add(l); g.Children.Add(n); g.Children.Add(t);
            }
            // i due campi che cambiano a ogni QSO si aggiungono con un tasto, dove c'è il cursore
            var bar = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4, Margin = new Thickness(0, 2, 0, 4) };
            bar.Children.Add(new TextBlock { Text = Lang.T("Aggiungi nel messaggio:", "Add to the message:", "Añadir al mensaje:"), FontSize = 11, Foreground = Brushes.Gray, VerticalAlignment = VerticalAlignment.Center });
            foreach (var (label, field) in new[] { (Lang.T("nominativo del corrispondente", "the other station's call", "indicativo del corresponsal"), AppSettings.CallField), (Lang.T("numero progressivo", "serial number", "número de serie"), AppSettings.SerialField) })
            {
                var b = new Button { Content = "+ " + label, FontSize = 11, Padding = new Thickness(6, 1) };
                b.Click += (_, _) =>
                {
                    var box = last ?? _texts[0];
                    int at = Math.Clamp(box.CaretIndex, 0, (box.Text ?? "").Length);
                    string txt = box.Text ?? "";
                    string ins = (at > 0 && txt[at - 1] != ' ' ? " " : "") + field + " ";
                    box.Text = txt.Insert(at, ins);
                    box.CaretIndex = at + ins.Length;
                    box.Focus();
                };
                bar.Children.Add(b);
            }
            var help = new TextBlock
            {
                TextWrapping = TextWrapping.Wrap, FontSize = 10, Foreground = Brushes.Gray, Margin = new Thickness(0, 4, 0, 0),
                Text = Lang.T($"Scrivi i messaggi come li trasmetti: il tuo nominativo, il nome e le zone sono già quelli di ⚙. Solo {AppSettings.CallField} (la casella in basso) e {AppSettings.SerialField} (001, 002…, con il tasto Contest) cambiano a ogni QSO. ", $"Write the messages as you send them: your call, name and zones are already those in ⚙. Only {AppSettings.CallField} (the box at the bottom) and {AppSettings.SerialField} (001, 002…, with the Contest button) change every QSO. ", $"Escribe los mensajes tal como los transmites: tu indicativo, nombre y zonas ya son los de ⚙. Solo {AppSettings.CallField} (la casilla de abajo) y {AppSettings.SerialField} (001, 002…, con el botón Contest) cambian en cada QSO. ") +
                       Lang.T("⇧F1–⇧F8: secondo banco, con Maiusc + F1…F8 o Maiusc + clic sul tasto. ", "⇧F1–⇧F8: second bank, with Shift + F1…F8 or Shift + click on the key. ", "⇧F1–⇧F8: segundo banco, con Mayús + F1…F8 o Mayús + clic en la tecla. ") +
                       Lang.T("|SK| |KN| |AR| |BT| abbreviazioni unite; > alza e < abbassa la velocità di 2 WPM da quel punto (5NN >TU<).", "|SK| |KN| |AR| |BT| joined prosigns; > raises and < lowers the speed by 2 WPM from that point (5NN >TU<).", "|SK| |KN| |AR| |BT| prosignos unidos; > sube y < baja la velocidad 2 WPM desde ese punto (5NN >TU<).")
            };
            var save = new Button { Content = Lang.T("Salva", "Save", "Guardar"), Padding = new Thickness(14, 4), FontSize = 13 };
            var cancel = new Button { Content = Lang.T("Annulla", "Cancel", "Cancelar"), Padding = new Thickness(14, 4), FontSize = 13 };
            save.Click += (_, _) => Done?.Invoke(true);
            cancel.Click += (_, _) =>
            {
                if (_saved.Length == AppSettings.MacroCount)
                    for (int i = 0; i < AppSettings.MacroCount; i++) { _s.Macros[i].Name = _saved[i].name; _s.Macros[i].Text = _saved[i].text; }
                Reload();
                Changed?.Invoke();
                Done?.Invoke(false);
            };
            var buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 6, 0, 6) };
            buttons.Children.Add(save); buttons.Children.Add(cancel);
            var root = new StackPanel();
            root.Children.AddRange(new Control[] { bar, g, help });
            var dock = new DockPanel();
            DockPanel.SetDock(buttons, Dock.Bottom);
            dock.Children.Add(buttons);
            dock.Children.Add(new ScrollViewer { Content = root });
            Content = dock;
        }
    }

    /// <summary>Log QSO: dati del collegamento da mandare al programma di log (Log4OM) in ADIF.</summary>
    /// <summary>Autori, licenza e componenti di terzi.</summary>
    public sealed class CreditsWindow : Window
    {
        /// <summary>Sostenitori del progetto, nell'ordine voluto da Ivan (il primo in cima).</summary>
        public static readonly string[] Supporters = { "Antonio I0NUM", "Claudio IK0ZIO", "Jabi EA2ARU" };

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
            p.Children.Add(SupportWindow.Header(this, ver));
            p.Children.Add(T(Lang.T("Decodificatore, skimmer e keyer CW per SunSDR (TCI), SunSDR MB1, FlexRadio serie 6000 e 8000 (API SmartSDR) e Icom IC-7610 / IC-7760 (USB)", "CW decoder, skimmer and keyer for SunSDR (TCI), SunSDR MB1, FlexRadio 6000 and 8000 series (SmartSDR API) and Icom IC-7610 / IC-7760 (USB)", "Decodificador CW, skimmer y manipulador para SunSDR (TCI), SunSDR MB1, FlexRadio series 6000 y 8000 (API SmartSDR) e Icom IC-7610 / IC-7760 (USB)")));
            p.Children.Add(T(Lang.T("Sviluppato da IZ0JNY, con IC8TEM (Costantino Cerrotta) come co-sviluppatore: collegamento TCI, decodificatore, cascata e macro vengono dal suo IP-TRX-CTRL.", "Developed by IZ0JNY, with IC8TEM (Costantino Cerrotta) as co-developer: TCI link, decoder, waterfall and macros come from his IP-TRX-CTRL.", "Desarrollado por IZ0JNY, con IC8TEM (Costantino Cerrotta) como codesarrollador: el enlace TCI, el decodificador, la cascada y las macros proceden de su IP-TRX-CTRL."), 12, FontWeight.SemiBold));
            p.Children.Add(T(Lang.T("Sostenitori", "Donors", "Donantes"), 13, FontWeight.Bold));
            p.Children.Add(T(string.Join("\n", Supporters), 12, FontWeight.SemiBold));
            p.Children.Add(T(Lang.T("Software libero sotto licenza GNU General Public License 3.0 o successiva (GPL 3.0). Senza alcuna garanzia.\nCodice sorgente: https://github.com/IZ0JNY/CWKey", "Free software under the GNU General Public License 3.0 or later (GPL 3.0). No warranty.\nSource code: https://github.com/IZ0JNY/CWKey", "Software libre bajo la GNU General Public License 3.0 o posterior (GPL 3.0). Sin garantía.\nCódigo fuente: https://github.com/IZ0JNY/CWKey")));
            p.Children.Add(T(Lang.T("Componenti di terzi", "Third-party components", "Componentes de terceros"), 13, FontWeight.Bold));
            p.Children.Add(T("• IP-TRX-CTRL — IC8TEM: github.com/ic8tem/IP-TRX-CTRL\n" +
                             Lang.T("• DeepCW, rete neurale per il CW — e04, licenza MIT: github.com/e04/web-deep-cw-decoder e github.com/e04/deepcw-engine (modello model_narrow.onnx)\n", "• DeepCW, neural network for CW — e04, MIT license: github.com/e04/web-deep-cw-decoder and github.com/e04/deepcw-engine (model model_narrow.onnx)\n", "• DeepCW, red neuronal para CW — e04, licencia MIT: github.com/e04/web-deep-cw-decoder y github.com/e04/deepcw-engine (modelo model_narrow.onnx)\n") +
                             Lang.T("• cty.dat (prefissi DXCC) — AD1C, country-files.com\n", "• cty.dat (DXCC prefixes) — AD1C, country-files.com\n", "• cty.dat (prefijos DXCC) — AD1C, country-files.com\n") +
                             Lang.T("• Specifica TCI — Expert Electronics, MIT\n", "• TCI specification — Expert Electronics, MIT\n", "• Especificación TCI — Expert Electronics, MIT\n") +
                             Lang.T("• Avalonia UI, .NET, ONNX Runtime, Microsoft.Data.Sqlite — MIT; SQLite — pubblico dominio", "• Avalonia UI, .NET, ONNX Runtime, Microsoft.Data.Sqlite — MIT; SQLite — public domain", "• Avalonia UI, .NET, ONNX Runtime, Microsoft.Data.Sqlite — MIT; SQLite — dominio público"), 11, FontWeight.Normal, grey));
            var result = T("", 11, FontWeight.Normal, grey);
            var check = new Button { Content = Lang.T("Controlla aggiornamenti", "Check for updates", "Buscar actualizaciones") };
            var get = new Button { Content = Lang.T("Vai alla release", "Go to the release", "Ir a la versión"), IsVisible = false, Background = new SolidColorBrush(Color.FromRgb(40, 110, 60)) };
            var page = new Button { Content = Lang.T("Pagina del progetto", "Project page", "Página del proyecto") };
            page.Click += (_, _) => Open(this, "https://github.com/IZ0JNY/CWKey");
            string? url = null;
            get.Click += (_, _) => { if (url != null) Open(this, url); };
            check.Click += async (_, _) =>
            {
                result.Text = Lang.T("Controllo su GitHub…", "Checking GitHub…", "Consultando GitHub…"); check.IsEnabled = false;
                try
                {
                    var u = await HfSunSdr.Update.UpdateCheck.CheckAsync(AppVersion);
                    if (u == null) result.Text = Lang.T($"Hai già l'ultima versione ({ver}).", $"You already have the latest version ({ver}).", $"Ya tienes la última versión ({ver}).");
                    else { url = u.PageUrl; get.IsVisible = true; result.Text = Lang.T($"È uscita la versione {u.Version.ToString(3)}", $"Version {u.Version.ToString(3)} is out", $"Ha salido la versión {u.Version.ToString(3)}"); }
                }
                catch (Exception ex) { result.Text = Lang.T("GitHub non risponde: ", "GitHub is not answering: ", "GitHub no responde: ") + ex.Message; }
                check.IsEnabled = true;
            };
            var payPanel = SupportWindow.Panel(this);
            payPanel.Margin = new Thickness(0, 10, 0, 0);
            p.Children.Add(payPanel);
            var ok = new Button { Content = Lang.T("Chiudi", "Close", "Cerrar"), IsDefault = true, IsCancel = true };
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
            var call = Add(Lang.T("Nominativo", "Callsign", "Indicativo"), q.Call);
            var sent = Add(Lang.T("RST dato", "RST sent", "RST enviado"), q.RstSent);
            var rcvd = Add(Lang.T("RST ricevuto", "RST received", "RST recibido"), q.RstRcvd);
            var name = Add(Lang.T("Nome", "Name", "Nombre"), q.Name);
            var comment = Add(Lang.T("Note", "Notes", "Notas"), q.Comment);
            string qrg = (q.FrequencyHz / 1000.0).ToString("0.00", CultureInfo.InvariantCulture);
            string split = q.TxFrequencyHz > 0 && q.TxFrequencyHz != q.FrequencyHz ? $" (TX {(q.TxFrequencyHz / 1000.0).ToString("0.00", CultureInfo.InvariantCulture)})" : "";
            var info = new TextBlock
            {
                Text = Lang.T($"{qrg} kHz{split} {HfSunSdr.Logging.Adif.Band(q.TxFrequencyHz > 0 ? q.TxFrequencyHz : q.FrequencyHz)} {q.Mode} · inizio {q.StartUtc:HH:mm} UTC, fine {q.EndUtc:HH:mm} UTC", $"{qrg} kHz{split} {HfSunSdr.Logging.Adif.Band(q.TxFrequencyHz > 0 ? q.TxFrequencyHz : q.FrequencyHz)} {q.Mode} · start {q.StartUtc:HH:mm} UTC, end {q.EndUtc:HH:mm} UTC", $"{qrg} kHz{split} {HfSunSdr.Logging.Adif.Band(q.TxFrequencyHz > 0 ? q.TxFrequencyHz : q.FrequencyHz)} {q.Mode} · inicio {q.StartUtc:HH:mm} UTC, fin {q.EndUtc:HH:mm} UTC"),
                Foreground = Brushes.Gray, FontSize = 11, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(12, 0, 12, 8)
            };
            var ok = new Button { Content = "Log", IsDefault = true, Margin = new Thickness(0, 0, 6, 0) };
            var cancel = new Button { Content = Lang.T("Annulla", "Cancel", "Cancelar"), IsCancel = true };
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
    /// <summary>
    /// Prima apertura: il proprio nominativo, il nome e la radio, con le parole più semplici possibili. Si può cambiare
    /// tutto dopo in ⚙.
    /// </summary>
    public sealed class FirstRunWindow : Window
    {
        private static HfSunSdr.Morse.CtyDat? _cty;
        /// <summary>Zone CQ e ITU del nominativo (cty.dat interno); null se il prefisso non si riconosce.</summary>
        public static (string cq, string itu, string country)? Zones(string call)
        {
            try
            {
                _cty ??= HfSunSdr.Morse.CtyDat.Load();
                var e = call.Trim().Length >= 3 ? _cty.Lookup(call.Trim().ToUpperInvariant()) : null;
                return e == null ? null : (e.CqZone.ToString("D2", CultureInfo.InvariantCulture), e.ItuZone.ToString("D2", CultureInfo.InvariantCulture), e.Name);
            }
            catch { return null; }
        }

        public FirstRunWindow(AppSettings s)
        {
            Title = Lang.T($"Benvenuto in {HfSunSdr.Brand.Name}", $"Welcome to {HfSunSdr.Brand.Name}", $"Bienvenido a {HfSunSdr.Brand.Name}");
            Width = 500; SizeToContent = SizeToContent.Height;
            FontSize = 15;
            CanResize = false;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            var p = new StackPanel { Margin = new Thickness(16), Spacing = 6 };
            p.Children.Add(new TextBlock { Text = Lang.T("Prima di cominciare, due cose:", "Before you start, two things:", "Antes de empezar, dos cosas:"), FontWeight = FontWeight.SemiBold });
            p.Children.Add(new TextBlock { Text = Lang.T("1. Il tuo nominativo (va nelle macro e nel log)", "1. Your callsign (used in the macros and the log)", "1. Tu indicativo (se usa en las macros y en el log)") });
            var call = new TextBox { Text = s.MyCall, Watermark = Lang.T("per esempio IK0ABC", "for example IK0ABC", "por ejemplo EA4ABC"), FontFamily = new FontFamily("Cascadia Mono, Consolas, Menlo, DejaVu Sans Mono, monospace"), Width = 160, HorizontalAlignment = HorizontalAlignment.Left };
            p.Children.Add(call);
            var zones = new TextBlock { Foreground = Brushes.Gray, FontSize = 14 };
            void ShowZones()
            {
                var z = Zones(call.Text ?? "");
                zones.Text = z is { } v ? Lang.T($"{v.country} · zona CQ {v.cq} · zona ITU {v.itu} (riconosciute dal nominativo)", $"{v.country} · CQ zone {v.cq} · ITU zone {v.itu} (from the callsign)", $"{v.country} · zona CQ {v.cq} · zona ITU {v.itu} (según el indicativo)") : "";
            }
            call.TextChanged += (_, _) => ShowZones();
            ShowZones();
            p.Children.Add(zones);
            p.Children.Add(new TextBlock { Text = Lang.T("2. La tua radio", "2. Your radio", "2. Tu radio") });
            var radio = new ComboBox { ItemsSource = AppSettings.RadioNames, SelectedIndex = s.RadioIndex, MinWidth = 300 };
            p.Children.Add(radio);
            var help = new TextBlock { TextWrapping = TextWrapping.Wrap, Foreground = Brushes.Gray, FontSize = 14 };
            p.Children.Add(help);
            var portRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
            portRow.Children.Add(new TextBlock { Text = Lang.T("Porta TCI", "TCI port", "Puerto TCI"), VerticalAlignment = VerticalAlignment.Center });
            var port = new NumericUpDown { Value = s.TciPort, Minimum = 1, Maximum = 65535, Increment = 1, FormatString = "0", Width = 130 };
            portRow.Children.Add(port);
            p.Children.Add(portRow);
            void Help()
            {
                bool flex = radio.SelectedIndex == 2, mb1 = radio.SelectedIndex == 1, icom = radio.SelectedIndex == 3;
                portRow.IsVisible = !flex && !icom;
                help.Text = icom
                    ? Lang.T($"Collega il cavo USB alla presa [USB 1] dell'IC-7610 (sull'IC-7760: presa [USB B] del controller): {HfSunSdr.Brand.Name} trova da solo la porta e prende tutto dalla radio. Per lo skimmer collega anche il cavo USB 3.0 alla presa [USB 2] (IC-7760: presa [USB] del deck RF) e installa il driver Icom «USB I/Q Package» della tua radio.", $"Connect the USB cable to the IC-7610 [USB 1] socket (on the IC-7760: the controller [USB B] socket): {HfSunSdr.Brand.Name} finds the port by itself and takes everything from the radio. For the skimmer also connect the USB 3.0 cable to the [USB 2] socket (IC-7760: the RF deck [USB] socket) and install the Icom \"USB I/Q Package\" driver for your radio.", $"Conecta el cable USB a la toma [USB 1] del IC-7610 (en el IC-7760: la toma [USB B] del controlador): {HfSunSdr.Brand.Name} encuentra el puerto por sí solo y lo toma todo de la radio. Para el skimmer conecta también el cable USB 3.0 a la toma [USB 2] (IC-7760: la toma [USB] del módulo RF) e instala el controlador Icom «USB I/Q Package» de tu radio.")
                    : mb1
                    ? Lang.T($"Come per la SunSDR: in ExpertSDR3 vai in Opzioni › TCI e metti la spunta su «Enable» (porta di solito 40001). In più {HfSunSdr.Brand.Name} manda la frequenza all'amplificatore (per esempio SPE Expert) come una radio Kenwood, sulla COM1 a 4800 baud: porta e velocità si cambiano in ⚙ › Connessione.", $"As for the SunSDR: in ExpertSDR3 go to Options › TCI and tick \"Enable\" (port usually 40001). In addition {HfSunSdr.Brand.Name} sends the frequency to the amplifier (for example SPE Expert) like a Kenwood radio, on COM1 at 4800 baud: port and speed can be changed in ⚙ › Connection.", $"Como con la SunSDR: en ExpertSDR3 ve a Opciones › TCI y marca «Enable» (puerto normalmente 40001). Además {HfSunSdr.Brand.Name} envía la frecuencia al amplificador (por ejemplo SPE Expert) como una radio Kenwood, por COM1 a 4800 baudios: puerto y velocidad se cambian en ⚙ › Conexión.")
                    : flex
                    ? Lang.T($"Accendi il Flex e apri SmartSDR: {HfSunSdr.Brand.Name} trova la radio da solo in rete. Su Windows, se te lo chiede, consenti {HfSunSdr.Brand.Name} nel firewall per le reti private e pubbliche.", $"Switch on the Flex and open SmartSDR: {HfSunSdr.Brand.Name} finds the radio on the network by itself. On Windows, if asked, allow {HfSunSdr.Brand.Name} through the firewall for private and public networks.", $"Enciende la Flex y abre SmartSDR: {HfSunSdr.Brand.Name} encuentra la radio en la red por sí solo. En Windows, si se te pide, permite {HfSunSdr.Brand.Name} en el cortafuegos para redes privadas y públicas.")
                    : Lang.T("In ExpertSDR3 vai in Opzioni › TCI e metti la spunta su «Enable». La porta di solito è 40001: deve essere la stessa qui sotto.", "In ExpertSDR3 go to Options › TCI and tick \"Enable\". The port is usually 40001: it must be the same as below.", "En ExpertSDR3 ve a Opciones › TCI y marca «Enable». El puerto normalmente es 40001: debe ser el mismo que aquí abajo.");
            }
            radio.SelectionChanged += (_, _) => Help();
            Help();
            var err = new TextBlock { Foreground = Brushes.OrangeRed, IsVisible = false, Text = Lang.T("Scrivi il tuo nominativo", "Enter your callsign", "Introduce tu indicativo") };
            p.Children.Add(err);
            var ok = new Button { Content = Lang.T("Comincia", "Start", "Empezar"), IsDefault = true, HorizontalAlignment = HorizontalAlignment.Right, Padding = new Thickness(14, 4), Margin = new Thickness(0, 6, 0, 0) };
            ok.Click += (_, _) =>
            {
                string c = (call.Text ?? "").Trim().ToUpperInvariant();
                if (c.Length < 3) { err.IsVisible = true; call.Focus(); return; }
                s.MyCall = c;
                if (Zones(c) is { } z) { s.CqZone = z.cq; s.ItuZone = z.itu; }
                s.Radio = AppSettings.RadioKeys[Math.Max(0, radio.SelectedIndex)];
                if (s.IsMb1) s.CatEnabled = true;
                s.TciPort = (int)(port.Value ?? 40001);
                s.FirstRunDone = true;
                Close(true);
            };
            p.Children.Add(ok);
            p.Children.Add(new TextBlock { Text = Lang.T("Tutto si può cambiare dopo con il tasto ⚙.", "You can change everything later with the ⚙ button.", "Puedes cambiarlo todo más tarde con el botón ⚙."), Foreground = Brushes.Gray, FontSize = 13 });
            Content = p;
            Opened += (_, _) => call.Focus();
        }
    }

    /// <summary>
    /// Dopo 5 accensioni del modo contest o un mese di utilizzo: CWKey è gratuito, e chi lo trova utile può sostenerne lo sviluppo con PayPal
    /// (25 € in evidenza, gli altri importi facoltativi). Non blocca nulla: «Continua» chiude e il contest resta acceso; «Non mostrare più» la spegne per sempre.
    /// </summary>
    /// <summary>Hunt DX: il nominativo del DX da cercare (vuoto = nessuno).</summary>
    public sealed class HuntWindow : Window
    {
        public string Call { get; private set; } = "";

        public HuntWindow(string current)
        {
            Title = "DX Alert";
            Width = 340; SizeToContent = SizeToContent.Height;
            CanResize = false;
            FontSize = 14;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            var p = new StackPanel { Margin = new Thickness(16), Spacing = 8 };
            p.Children.Add(new TextBlock { Text = Lang.T("Nominativo del DX da cercare", "Callsign of the DX to hunt", "Indicativo del DX a cazar"), FontWeight = FontWeight.SemiBold });
            var box = new TextBox { Text = current, FontFamily = new FontFamily("Cascadia Mono, Consolas, Menlo, DejaVu Sans Mono, monospace"), FontSize = 16 };
            p.Children.Add(box);
            p.Children.Add(new TextBlock { Text = Lang.T("Quando lo skimmer lo decodifica, in qualunque punto del panorama, il tasto DX Alert lampeggia. Vuoto: nessun DX.", "When the skimmer decodes it anywhere in the panorama, the DX Alert button blinks. Empty: no DX.", "Cuando el skimmer lo decodifica en cualquier punto del panorama, el botón DX Alert parpadea. Vacío: ningún DX."), Foreground = Brushes.Gray, FontSize = 12, TextWrapping = TextWrapping.Wrap });
            var ok = new Button { Content = "OK", IsDefault = true, Padding = new Thickness(14, 4) };
            var cancel = new Button { Content = Lang.T("Annulla", "Cancel", "Cancelar"), IsCancel = true, Padding = new Thickness(14, 4) };
            ok.Click += (_, _) => { Call = (box.Text ?? "").Trim().ToUpperInvariant(); Close(true); };
            cancel.Click += (_, _) => Close(false);
            var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, HorizontalAlignment = HorizontalAlignment.Right };
            row.Children.Add(ok); row.Children.Add(cancel);
            p.Children.Add(row);
            Content = p;
            Opened += (_, _) => { box.Focus(); box.SelectAll(); };
        }
    }

    public sealed class SupportWindow : Window
    {
        /// <summary>Spuntato «Non mostrare più».</summary>
        public bool DontShowAgain { get; private set; }
        internal const string PayPal = "https://www.paypal.com/donate/?business=ivan.decesaris%40gmail.com&currency_code=EUR&item_name=" + HfSunSdr.Brand.Name;

        /// <summary>Intestazione grande: nome del programma, chi l'ha sviluppato e il sito (uguale nel contributo e nei credits).</summary>
        internal static StackPanel Header(Visual owner, string? version = null)
        {
            var h = new StackPanel { Spacing = 2 };
            h.Children.Add(new TextBlock { Text = HfSunSdr.Brand.Name + (version != null ? " " + version : ""), FontSize = 26, FontWeight = FontWeight.Bold });
            h.Children.Add(new TextBlock { Text = Lang.T("sviluppato da IZ0JNY", "developed by IZ0JNY", "desarrollado por IZ0JNY"), FontSize = 17, FontWeight = FontWeight.SemiBold });
            var site = new Button { Content = "www.iz0jny.it/cwkey", Padding = new Thickness(0), Background = Brushes.Transparent, BorderThickness = new Thickness(0), Foreground = Brushes.LightSkyBlue, FontSize = 14, Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand) };
            site.Click += (_, _) => CreditsWindow.Open(owner, "https://www.iz0jny.it/cwkey/");
            h.Children.Add(site);
            return h;
        }

        /// <summary>Testo e tasto PayPal del contributo (uguale nel contributo e nei credits).</summary>
        internal static StackPanel Panel(Visual owner)
        {
            var p = new StackPanel { Spacing = 8 };
            p.Children.Add(new TextBlock
            {
                TextWrapping = TextWrapping.Wrap, FontSize = 13,
                Text = Lang.T($"{HfSunSdr.Brand.Name} è gratuito e nasce dalla passione per il CW. Se ti piace e lo usi regolarmente, considera di mandare un piccolo contributo a chi lo ha sviluppato: anche un piccolo gesto aiuta a farlo crescere.",
                    $"{HfSunSdr.Brand.Name} is free and was born from a passion for CW. If you like it and use it regularly, please consider sending a small contribution to its developer: even a small gesture helps it grow.", $"{HfSunSdr.Brand.Name} es gratuito y nace de la pasión por el CW. Si te gusta y lo usas con regularidad, considera enviar una pequeña contribución a quien lo ha desarrollado: incluso un pequeño gesto ayuda a que crezca."),
            });
            var main = new Button
            {
                Content = Lang.T("Contributo con PayPal (a piacere)", "Contribute with PayPal (as you wish)", "Contribuir con PayPal (lo que quieras)"), HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Center,
                Padding = new Thickness(10, 7), FontSize = 14, FontWeight = FontWeight.SemiBold, Foreground = Brushes.Black, Background = new SolidColorBrush(Color.FromRgb(255, 196, 57)),
            };
            main.Click += (_, _) => CreditsWindow.Open(owner, PayPal);
            p.Children.Add(main);
            p.Children.Add(new TextBlock { Text = Lang.T("Pagamento PayPal a: ivan.decesaris@gmail.com", "PayPal payment to: ivan.decesaris@gmail.com", "Pago PayPal a: ivan.decesaris@gmail.com"), Foreground = Brushes.LightGray, FontSize = 12, HorizontalAlignment = HorizontalAlignment.Center });
            p.Children.Add(new TextBlock { Text = Lang.T("Grazie e buoni DX! 73 de IZ0JNY", "Thank you and good DX! 73 de IZ0JNY", "¡Gracias y buenos DX! 73 de IZ0JNY"), Foreground = Brushes.Gray, FontSize = 12 });
            return p;
        }

        public SupportWindow()
        {
            Title = Lang.T($"Contributo volontario per {HfSunSdr.Brand.Name}", $"Voluntary contribution to {HfSunSdr.Brand.Name}", $"Contribución voluntaria a {HfSunSdr.Brand.Name}");
            Width = 440; SizeToContent = SizeToContent.Height;
            CanResize = false;
            FontSize = 13;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            var p = new StackPanel { Margin = new Thickness(18), Spacing = 10 };
            p.Children.Add(Header(this));
            p.Children.Add(Panel(this));
            var donors = new StackPanel { Spacing = 2 };
            donors.Children.Add(new TextBlock { Text = Lang.T("Sostenitori", "Donors", "Donantes"), FontSize = 13, FontWeight = FontWeight.Bold });
            donors.Children.Add(new TextBlock { Text = string.Join("\n", CreditsWindow.Supporters), FontSize = 12, FontWeight = FontWeight.SemiBold, TextWrapping = TextWrapping.Wrap });
            p.Children.Add(donors);
            var never = new CheckBox { Content = Lang.T("Non mostrare più", "Don't show again", "No volver a mostrar"), FontSize = 12 };
            never.IsCheckedChanged += (_, _) => DontShowAgain = never.IsChecked == true;
            var cont = new Button { Content = Lang.T("Continua", "Continue", "Continuar"), IsDefault = true, IsCancel = true, HorizontalAlignment = HorizontalAlignment.Right, Padding = new Thickness(14, 4) };
            cont.Click += (_, _) => Close();
            var bottom = new DockPanel();
            DockPanel.SetDock(cont, Dock.Right);
            bottom.Children.Add(cont);
            bottom.Children.Add(never);
            p.Children.Add(bottom);
            Content = p;
        }
    }

    public sealed class SettingsWindow : Window
    {
        /// <summary>Colori proposti in ⚙ (testo e spot).</summary>
        private static readonly (string name, uint argb)[] BackPalette =
        {
            (Lang.T("Nero", "Black", "Negro"), 0xFF000000), (Lang.T("Grigio antracite", "Charcoal", "Carbón"), 0xFF0A0E14), (Lang.T("Grigio scuro", "Dark grey", "Gris oscuro"), 0xFF1E2126),
            (Lang.T("Grigio ardesia", "Slate grey", "Gris pizarra"), 0xFF2B3138), (Lang.T("Grigio medio", "Medium grey", "Gris medio"), 0xFF3A3F46),
            (Lang.T("Blu notte", "Midnight blue", "Azul medianoche"), 0xFF0A1428), (Lang.T("Blu scuro", "Dark blue", "Azul oscuro"), 0xFF0E2244), (Lang.T("Blu marino", "Navy blue", "Azul marino"), 0xFF14305A),
            (Lang.T("Petrolio", "Teal", "Verde azulado"), 0xFF0A2A30), (Lang.T("Verde scuro", "Dark green", "Verde oscuro"), 0xFF0A1E14), (Lang.T("Verde bosco", "Forest green", "Verde bosque"), 0xFF143820),
            (Lang.T("Viola scuro", "Dark purple", "Morado oscuro"), 0xFF1E1030), (Lang.T("Bordeaux scuro", "Dark burgundy", "Burdeos oscuro"), 0xFF22090E), (Lang.T("Marrone scuro", "Dark brown", "Marrón oscuro"), 0xFF2A1A0E),
        };
        private static readonly (string name, uint argb)[] Palette =
        {
            (Lang.T("Bianco", "White", "Blanco"), 0xFFFFFFFF), (Lang.T("Grigio chiaro", "Light grey", "Gris claro"), 0xFFC8C8C8), (Lang.T("Grigio", "Grey", "Gris"), 0xFF8A929A),
            (Lang.T("Verde", "Green", "Verde"), 0xFF22A447), (Lang.T("Verde chiaro", "Light green", "Verde claro"), 0xFF7CFC00),
            (Lang.T("Giallo", "Yellow", "Amarillo"), 0xFFFFE135), (Lang.T("Oro", "Gold", "Oro"), 0xFFFFD700),
            (Lang.T("Arancione", "Orange", "Naranja"), 0xFFFFAA28), (Lang.T("Rosso", "Red", "Rojo"), 0xFFFF4040),
            (Lang.T("Rosa", "Pink", "Rosa"), 0xFFFF77C8), (Lang.T("Viola", "Purple", "Morado"), 0xFFB070FF),
            (Lang.T("Blu", "Blue", "Azul"), 0xFF3C8CFF), (Lang.T("Azzurro", "Light blue", "Azul claro"), 0xFF87CEFA),
            (Lang.T("Ciano", "Cyan", "Cian"), 0xFF00E5FF), (Lang.T("Ambra", "Amber", "Ámbar"), 0xFFFFBF00),
        };

        /// <summary>Chiamata quando si sceglie un colore: la finestra principale lo mostra subito (Annulla torna indietro).</summary>
        public Action? LivePreview { get; set; }

        /// <summary>Finestra da aprire dopo la chiusura ("firstrun", "support" o vuoto).</summary>
        public string ShowAfter { get; private set; } = "";

        public SettingsWindow(AppSettings s)
        {
            Title = Lang.T("Impostazioni", "Settings", "Configuración");
            Width = 900; Height = 620;
            FontSize = 14;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            // schede: ogni gruppo di impostazioni ha la sua (Stazione, Connessione, Visualizzazione, Decodifica, Skimmer e spot, Log e aggiornamenti)
            var tabs = new TabControl { Margin = new Thickness(6, 4, 6, 0) };
            var grids = new Dictionary<string, (Grid grid, int row)>();
            foreach (var (key, title) in new[]
            {
                ("station", Lang.T("Stazione", "Station", "Estación")), ("radio", Lang.T("Connessione", "Connection", "Conexión")), ("look", Lang.T("Visualizzazione", "Display", "Visualización")),
                ("decode", Lang.T("Decodifica", "Decoding", "Decodificación")), ("skim", Lang.T("Skimmer e spot", "Skimmer & spots", "Skimmer y spots")), ("contest", "Contest"), ("log", Lang.T("Log e aggiornamenti", "Log & updates", "Log y actualizaciones")),
            })
            {
                var gr = new Grid { ColumnDefinitions = new ColumnDefinitions("220,*"), Margin = new Thickness(8, 8, 12, 8) };
                grids[key] = (gr, 0);
                tabs.Items.Add(new TabItem { Header = new TextBlock { Text = title, FontSize = 14 }, Content = new ScrollViewer { Content = gr, HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled } });
            }
            var g = grids["station"].grid;
            int row = 0;
            string curTab = "station";
            // da qui in poi Add e Head scrivono nella scheda scelta
            void Tab(string key)
            {
                grids[curTab] = (g, row);
                curTab = key;
                (g, row) = grids[key];
            }
            var labels = new System.Collections.Generic.Dictionary<Control, TextBlock>();
            T Add<T>(string label, T c) where T : Control
            {
                g.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
                var l = new TextBlock { Text = label, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 3, 8, 3) };
                Grid.SetRow(l, row); Grid.SetRow(c, row); Grid.SetColumn(c, 1);
                c.Margin = new Thickness(0, 2);
                g.Children.Add(l); g.Children.Add(c);
                labels[c] = l;
                row++;
                return c;
            }
            TextBlock Head(string text)
            {
                g.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
                var h = new TextBlock { Text = text, FontWeight = FontWeight.SemiBold, Margin = new Thickness(0, row == 0 ? 0 : 10, 0, 2), Foreground = Brushes.LightSkyBlue };
                Grid.SetRow(h, row); Grid.SetColumnSpan(h, 2);
                g.Children.Add(h);
                row++;
                return h;
            }
            // righe che si vedono solo per un tipo di radio (con la loro etichetta)
            void SetRowVisible(Control c, bool v)
            {
                c.IsVisible = v;
                if (labels.TryGetValue(c, out var l)) l.IsVisible = v;
            }
            NumericUpDown Num(double v, double min, double max, double inc, string fmt = "0") =>
                new() { Value = (decimal)v, Minimum = (decimal)min, Maximum = (decimal)max, Increment = (decimal)inc, FormatString = fmt };

            Head("Lingua / Language / Idioma");
            var lang = Add("Lingua / Language / Idioma", new ComboBox { ItemsSource = new[] { "Automatica / Automatic / Automático", "Italiano", "English", "Español" }, SelectedIndex = s.Language switch { "it" => 1, "en" => 2, "es" => 3, _ => 0 } });
            ToolTip.SetTip(lang, Lang.T($"La nuova lingua vale dal prossimo avvio di {HfSunSdr.Brand.Name}", $"The new language applies from the next start of {HfSunSdr.Brand.Name}", $"El nuevo idioma se aplica desde el próximo inicio de {HfSunSdr.Brand.Name}"));

            Tab("radio");
            Head(Lang.T("Radio", "Radio", "Radio"));
            var radio = Add(Lang.T("Tipo di radio", "Radio type", "Tipo de radio"), new ComboBox { ItemsSource = AppSettings.RadioNames, SelectedIndex = s.RadioIndex });
            ToolTip.SetTip(radio, Lang.T("SunSDR2 DX/PRO/QRP con ExpertSDR3 (collegamento TCI); MB1: come la SunSDR più la porta CAT Kenwood per l'amplificatore; oppure FLEX-6400/6500/6600/6700, FLEX-8400/8600 e Aurora con SmartSDR v3 o v4 (API in rete)", "SunSDR2 DX/PRO/QRP with ExpertSDR3 (TCI link); MB1: like the SunSDR plus the Kenwood CAT port for the amplifier; or FLEX-6400/6500/6600/6700, FLEX-8400/8600 and Aurora with SmartSDR v3 or v4 (network API)", "SunSDR2 DX/PRO/QRP con ExpertSDR3 (enlace TCI); MB1: como la SunSDR más el puerto CAT Kenwood para el amplificador; o FLEX-6400/6500/6600/6700, FLEX-8400/8600 y Aurora con SmartSDR v3 o v4 (API de red)"));

            var tciHead = Head(Lang.T("Collegamento TCI (ExpertSDR3 › Opzioni › TCI)", "TCI connection (ExpertSDR3 › Options › TCI)", "Conexión TCI (ExpertSDR3 › Opciones › TCI)"));
            var host = Add(Lang.T("Indirizzo", "Address", "Dirección"), new TextBox { Text = s.TciHost });
            var port = Add(Lang.T("Porta", "Port", "Puerto"), Num(s.TciPort, 1, 65535, 1));
            var rx = Add(Lang.T("Ricevitore (TRX)", "Receiver (TRX)", "Receptor (TRX)"), Num(s.Receiver, 0, 3, 1));

            var flexHead = Head(Lang.T("Collegamento SmartSDR (FlexRadio)", "SmartSDR connection (FlexRadio)", "Conexión SmartSDR (FlexRadio)"));
            var flexHost = Add(Lang.T("Indirizzo della radio", "Radio address", "Dirección de la radio"), new TextBox { Text = s.FlexHost, Watermark = Lang.T("vuoto = la trovo in rete", "empty = find it on the network", "vacío = buscarla en la red") });
            ToolTip.SetTip(flexHost, Lang.T($"Indirizzo IP del FlexRadio (lo vedi in SmartSDR nella finestra di scelta della radio). Vuoto: {HfSunSdr.Brand.Name} cerca la radio sulla rete locale", $"IP address of the FlexRadio (shown in SmartSDR's radio chooser). Empty: {HfSunSdr.Brand.Name} looks for the radio on the local network", $"Dirección IP de la FlexRadio (se ve en el selector de radio de SmartSDR). Vacío: {HfSunSdr.Brand.Name} busca la radio en la red local"));
            var flexPort = Add(Lang.T("Porta", "Port", "Puerto"), Num(s.FlexPort, 1, 65535, 1));
            var sliceNames = new[] { Lang.T("Automatica (slice TX)", "Automatic (TX slice)", "Automática (slice TX)"), "A", "B", "C", "D", "E", "F", "G", "H" };
            var slice = Add("Slice", new ComboBox { ItemsSource = sliceNames, SelectedIndex = Math.Clamp(s.FlexSlice, 0, 8) });
            ToolTip.SetTip(slice, Lang.T($"La slice che {HfSunSdr.Brand.Name} ascolta e accorda. Automatica: quella con la trasmissione (TX) in SmartSDR", $"The slice {HfSunSdr.Brand.Name} listens to and tunes. Automatic: the one with transmit (TX) in SmartSDR", $"La slice que {HfSunSdr.Brand.Name} escucha y sintoniza. Automática: la que tiene la transmisión (TX) en SmartSDR"));
            var dax = Add(Lang.T("Canale DAX", "DAX channel", "Canal DAX"), Num(Math.Clamp(s.DaxChannel, 1, 8), 1, 8, 1));
            ToolTip.SetTip(dax, Lang.T("Canale DAX per l'audio del decodificatore, se la slice non ne ha già uno (l'audio arriva in rete, non serve il programma DAX). Lo skimmer usa il DAX IQ con lo stesso numero (1–4)", "DAX channel for the decoder audio, if the slice has none yet (the audio comes over the network, the DAX program is not needed). The skimmer uses DAX IQ with the same number (1–4)", "Canal DAX para el audio del decodificador, si la slice aún no tiene uno (el audio llega por la red, no hace falta el programa DAX). El skimmer usa DAX IQ con el mismo número (1–4)"));

            // Icom IC-7610: tutto dalla radio, si sceglie solo la porta USB (Automatica = la trova da sola)
            var icomHead = Head(Lang.T("Collegamento Icom IC-7610 / IC-7760 (USB)", "Icom IC-7610 / IC-7760 connection (USB)", "Conexión Icom IC-7610 / IC-7760 (USB)"));
            var icomPorts = new System.Collections.Generic.List<string> { Lang.T("Automatica (la trovo io)", "Automatic (I find it)", "Automático (lo busco yo)") };
            foreach (var pn in CatSerial.Ports()) if (!System.Linq.Enumerable.Contains(icomPorts, pn, StringComparer.OrdinalIgnoreCase)) icomPorts.Add(pn);
            if (!string.IsNullOrWhiteSpace(s.IcomPort) && !System.Linq.Enumerable.Contains(icomPorts, s.IcomPort, StringComparer.OrdinalIgnoreCase)) icomPorts.Add(s.IcomPort);
            var icomPort = Add(Lang.T("Porta USB", "USB port", "Puerto USB"), new ComboBox { ItemsSource = icomPorts, SelectedIndex = string.IsNullOrWhiteSpace(s.IcomPort) ? 0 : Math.Max(0, icomPorts.FindIndex(x => string.Equals(x, s.IcomPort, StringComparison.OrdinalIgnoreCase))) });
            ToolTip.SetTip(icomPort, Lang.T("La porta COM del cavo USB della radio. Automatica: CWKey prova le porte e usa quella dove risponde la radio (indirizzo e velocità li prende dalla radio)", "The COM port of the radio's USB cable. Automatic: CWKey tries the ports and uses the one where the radio answers (address and speed are taken from the radio)", "El puerto COM del cable USB de la radio. Automático: CWKey prueba los puertos y usa aquel en el que responde la radio (dirección y velocidad se toman de la radio)"));
            var icomNote = new TextBlock
            {
                Text = Lang.T("Cavo USB normale sulla presa [USB 1] (IC-7760: [USB B] del controller): frequenza, modo e macro CW.\nPer lo skimmer: cavo USB 3.0 sulla presa [USB 2] (IC-7760: [USB] del deck RF) e driver Icom «USB I/Q Package».",
                              "Normal USB cable on the [USB 1] socket (IC-7760: controller [USB B]): frequency, mode and CW macros.\nFor the skimmer: USB 3.0 cable on the [USB 2] socket (IC-7760: RF deck [USB]) and the Icom \"USB I/Q Package\" driver.", "Cable USB normal en la toma [USB 1] (IC-7760: [USB B] del controlador): frecuencia, modo y macros CW.\nPara el skimmer: cable USB 3.0 en la toma [USB 2] (IC-7760: [USB] del módulo RF) y controlador Icom «USB I/Q Package»."),
                Foreground = Brushes.Gray, FontSize = 12, TextWrapping = TextWrapping.Wrap,
            };
            Add("", icomNote);

            var tciRows = new Control[] { tciHead, host, port, rx };
            var flexRows = new Control[] { flexHead, flexHost, flexPort, slice, dax };
            var icomRows = new Control[] { icomHead, icomPort, icomNote };
            void ShowRadio()
            {
                bool flex = radio.SelectedIndex == 2, icom = radio.SelectedIndex == 3;
                foreach (var c in tciRows) SetRowVisible(c, !flex && !icom);
                foreach (var c in flexRows) SetRowVisible(c, flex);
                foreach (var c in icomRows) SetRowVisible(c, icom);
            }
            radio.SelectionChanged += (_, _) => ShowRadio();
            ShowRadio();

            var catHead = Head(Lang.T("CAT Kenwood su porta COM (amplificatore, solo MB1)", "Kenwood CAT on COM port (amplifier, MB1 only)", "CAT Kenwood en puerto COM (amplificador, solo MB1)"));
            var catOn = Add(Lang.T("Porta CAT", "CAT port", "Puerto CAT"), new CheckBox { IsChecked = s.CatEnabled, Content = Lang.T("accesa (emula una radio Kenwood)", "on (emulates a Kenwood radio)", "activado (emula una radio Kenwood)") });
            ToolTip.SetTip(catOn, Lang.T("Per amplificatori come SPE Expert 1K / 1.5K: sull'ampli scegli CAT KENWOOD e la stessa velocità. La frequenza arriva da ExpertSDR3 via TCI", "For amplifiers such as SPE Expert 1K / 1.5K: on the amp choose CAT KENWOOD and the same speed. The frequency comes from ExpertSDR3 via TCI", "Para amplificadores como SPE Expert 1K / 1.5K: en el amplificador elige CAT KENWOOD y la misma velocidad. La frecuencia llega de ExpertSDR3 por TCI"));
            var ports = new System.Collections.Generic.List<string> { "COM1", "COM2", "COM3", "COM4" };
            foreach (var pn in CatSerial.Ports()) if (!System.Linq.Enumerable.Contains(ports, pn, StringComparer.OrdinalIgnoreCase)) ports.Add(pn);
            if (!string.IsNullOrWhiteSpace(s.CatPort) && !System.Linq.Enumerable.Contains(ports, s.CatPort, StringComparer.OrdinalIgnoreCase)) ports.Add(s.CatPort);
            var catPort = Add(Lang.T("Porta COM", "COM port", "Puerto COM"), new ComboBox { ItemsSource = ports, SelectedIndex = Math.Max(0, ports.FindIndex(x => string.Equals(x, s.CatPort, StringComparison.OrdinalIgnoreCase))) });
            int[] bauds = { 1200, 2400, 4800, 9600, 19200, 38400, 57600, 115200 };
            var catBaud = Add(Lang.T("Velocità (baud)", "Speed (baud)", "Velocidad (baudios)"), new ComboBox { ItemsSource = bauds, SelectedIndex = Math.Max(0, Array.IndexOf(bauds, s.CatBaud)) });
            if (catBaud.SelectedIndex == 0 && s.CatBaud != 1200) catBaud.SelectedIndex = 2;
            ToolTip.SetTip(catBaud, Lang.T("8 bit, nessuna parità, 1 bit di stop, senza controllo di flusso", "8 bits, no parity, 1 stop bit, no flow control", "8 bits, sin paridad, 1 bit de parada, sin control de flujo"));
            string[] ids = { "TS-2000 (ID019)", "TS-480 (ID020)", "TS-590S (ID021)", "TS-590SG (ID023)" };
            string[] idVals = { "019", "020", "021", "023" };
            var catId = Add(Lang.T("Radio emulata", "Emulated radio", "Radio emulada"), new ComboBox { ItemsSource = ids, SelectedIndex = Math.Max(0, Array.IndexOf(idVals, s.CatId)) });
            var catAuto = Add(Lang.T("Invio automatico", "Automatic send", "Envío automático"), new CheckBox { IsChecked = s.CatAutoSend, Content = Lang.T("manda la frequenza a ogni cambio", "send the frequency on every change", "enviar la frecuencia en cada cambio") });
            ToolTip.SetTip(catAuto, Lang.T("Oltre a rispondere quando l'ampli chiede (FA; IF;), manda IF; da solo quando cambi frequenza, modo o banda: serve agli apparati che ascoltano senza chiedere", "Besides answering when the amp asks (FA; IF;), sends IF; by itself when you change frequency, mode or band: needed by devices that listen without asking", "Además de responder cuando el amplificador pregunta (FA; IF;), envía IF; por sí mismo cuando cambias frecuencia, modo o banda: lo necesitan los aparatos que escuchan sin preguntar"));
            var catRows = new Control[] { catHead, catOn, catPort, catBaud, catId, catAuto };
            void ShowCat() { foreach (var c in catRows) SetRowVisible(c, radio.SelectedIndex == 1); }
            radio.SelectionChanged += (_, _) => { ShowCat(); if (radio.SelectedIndex == 1 && !s.IsMb1) catOn.IsChecked = true; };
            ShowCat();


            Tab("station");
            Head(Lang.T("Operatore", "Operator", "Operador"));
            var my = Add(Lang.T("Il mio nominativo", "My callsign", "Mi indicativo"), new TextBox { Text = s.MyCall });
            var zoneRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
            var cqz = new TextBox { Text = s.CqZone, Width = 44 };
            var ituz = new TextBox { Text = s.ItuZone, Width = 44 };
            zoneRow.Children.Add(new TextBlock { Text = "CQ", VerticalAlignment = VerticalAlignment.Center });
            zoneRow.Children.Add(cqz);
            zoneRow.Children.Add(new TextBlock { Text = "ITU", VerticalAlignment = VerticalAlignment.Center });
            zoneRow.Children.Add(ituz);
            Add(Lang.T("Le mie zone", "My zones", "Mis zonas"), zoneRow);
            ToolTip.SetTip(zoneRow, Lang.T("Si riconoscono da sole dal nominativo; correggile solo se sei in una zona diversa da quella del prefisso", "Detected automatically from the callsign; change them only if you are in a different zone from your prefix", "Se detectan automáticamente a partir del indicativo; cámbialas solo si estás en una zona distinta de la de tu prefijo"));
            if (s.CqZone.Length == 0 && FirstRunWindow.Zones(s.MyCall) is { } z0) { cqz.Text = z0.cq; ituz.Text = z0.itu; }
            my.TextChanged += (_, _) => { if (FirstRunWindow.Zones(my.Text ?? "") is { } z) { cqz.Text = z.cq; ituz.Text = z.itu; } };
            var name = Add(Lang.T("Il mio nome", "My name", "Mi nombre"), new TextBox { Text = s.Name });
            var rst = Add(Lang.T("Rapporto", "Report", "Reporte"), new TextBox { Text = s.Rst });
            Tab("contest");
            Head("Contest");
            var nr = Add(Lang.T("Numero progressivo", "Serial number", "Número de serie"), Num(s.Nr, 1, 99999, 1));
            ToolTip.SetTip(nr, Lang.T("Numero progressivo del contest, mandato con tre cifre: 001, 002… (dopo 999 diventa 1000). Sale di uno a ogni QSO registrato in modo contest", "Contest serial number, sent with three digits: 001, 002… (after 999 it becomes 1000). Goes up by one for every QSO logged in contest mode", "Número de serie del concurso, enviado con tres cifras: 001, 002… (después de 999 pasa a 1000). Sube en uno con cada QSO registrado en modo contest"));
            var nrReset = new Button { Content = Lang.T("Riporta a 001", "Reset to 001", "Volver a 001"), Padding = new Thickness(8, 2) };
            nrReset.Click += (_, _) => nr.Value = 1;
            Add(Lang.T("Nuovo contest", "New contest", "Nuevo concurso"), nrReset);
            var cut = Add(Lang.T("Numeri tagliati", "Cut numbers", "Números cortos"), new CheckBox { IsChecked = s.CutNumbers, Content = Lang.T("nel progressivo 0 → T e 9 → N (007 → TT7)", "in the serial 0 → T and 9 → N (007 → TT7)", "en el número 0 → T y 9 → N (007 → TT7)") });
            ToolTip.SetTip(cut, Lang.T("Vale solo per {NR} con il tasto Contest acceso; il rapporto 599 diventa comunque 5NN solo se lo scrivi così nella macro", "Only for {NR} with the Contest button on; the 599 report becomes 5NN only if you write it that way in the macro", "Solo para {NR} con el botón Contest activado; el reporte 599 se convierte en 5NN solo si lo escribes así en la macro"));
            // macro del contest: con il tasto Contest acceso prendono il posto di F1–F8 e ⇧F1–⇧F8
            Head(Lang.T("Macro del contest (al posto di quelle normali con il tasto Contest acceso)", "Contest macros (replace the normal ones with the Contest button on)", "Macros de concurso (sustituyen a las normales con el botón Contest activado)"));
            var cNames = new TextBox[AppSettings.MacroCount];
            var cTexts = new TextBox[AppSettings.MacroCount];
            TextBox? cLast = null;
            var cMono = new FontFamily("Cascadia Mono, Consolas, Menlo, DejaVu Sans Mono, monospace");
            var insRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4 };
            foreach (var (label, field) in new[] { (Lang.T("nominativo del corrispondente", "the other station's call", "indicativo del corresponsal"), AppSettings.CallField), (Lang.T("numero progressivo", "serial number", "número de serie"), AppSettings.SerialField) })
            {
                var b = new Button { Content = "+ " + label, Padding = new Thickness(6, 1), FontSize = 12 };
                b.Click += (_, _) =>
                {
                    var box = cLast ?? cTexts[0];
                    int at = Math.Clamp(box.CaretIndex, 0, (box.Text ?? "").Length);
                    string txt = box.Text ?? "";
                    string ins = (at > 0 && txt[at - 1] != ' ' ? " " : "") + field + " ";
                    box.Text = txt.Insert(at, ins);
                    box.CaretIndex = at + ins.Length;
                    box.Focus();
                };
                insRow.Children.Add(b);
            }
            Add(Lang.T("Aggiungi nel messaggio", "Add to the message", "Añadir al mensaje"), insRow);
            // due colonne: F1–F8 a sinistra, ⇧F1–⇧F8 a destra, così la scheda non scorre
            var mg = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,84,*,14,Auto,84,*"), Margin = new Thickness(0, 4, 0, 0) };
            for (int r = 0; r < 8; r++) mg.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            for (int i = 0; i < AppSettings.MacroCount; i++)
            {
                var m = s.ContestMacros[i];
                int col = i < 8 ? 0 : 4, r = i % 8;
                var key = new TextBlock { Text = i < 8 ? $"F{i + 1}" : $"⇧F{i - 7}", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 6, 0), Foreground = i < 8 ? Brushes.White : Brushes.LightSkyBlue };
                var n = cNames[i] = new TextBox { Text = s.ToFriendly(m.Name), FontFamily = cMono, FontSize = 13, Padding = new Thickness(4, 1), MinHeight = 24, Margin = new Thickness(0, 2, 4, 2) };
                var t = cTexts[i] = new TextBox { Text = s.ToFriendly(m.Text), FontFamily = cMono, FontSize = 13, Padding = new Thickness(4, 1), MinHeight = 24, Margin = new Thickness(0, 2) };
                t.GotFocus += (_, _) => cLast = t;
                Grid.SetRow(key, r); Grid.SetRow(n, r); Grid.SetRow(t, r);
                Grid.SetColumn(key, col); Grid.SetColumn(n, col + 1); Grid.SetColumn(t, col + 2);
                mg.Children.Add(key); mg.Children.Add(n); mg.Children.Add(t);
            }
            g.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            Grid.SetRow(mg, row); Grid.SetColumnSpan(mg, 2);
            g.Children.Add(mg);
            row++;
            g.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            var enterNote = new TextBlock { Text = Lang.T("Invio con il Contest acceso: F1 CQ, poi F2 scambio, poi F3 TU e registra il QSO.", "Enter with Contest on: F1 CQ, then F2 exchange, then F3 TU and log the QSO.", "Intro con Contest activado: F1 CQ, después F2 intercambio, después F3 TU y registra el QSO."), Foreground = Brushes.Gray, FontSize = 12, Margin = new Thickness(0, 6, 0, 0), TextWrapping = TextWrapping.Wrap };
            Grid.SetRow(enterNote, row); Grid.SetColumnSpan(enterNote, 2);
            g.Children.Add(enterNote);
            row++;
            Tab("radio");
            Head(Lang.T("Trasmissione CW", "CW transmit", "Transmisión CW"));
            var ptt = Add(Lang.T("Ritardo PTT → CW (ms)", "PTT → CW delay (ms)", "Retardo PTT → CW (ms)"), Num(s.PttDelayMs, 0, 1000, 5));

            Tab("log");
            Head("Log QSO (Log4OM)");
            var logUdp = Add(Lang.T("Invio UDP", "UDP send", "Envío UDP"), new CheckBox { IsChecked = s.LogUdpOn, Content = Lang.T("manda il QSO al programma di log", "send the QSO to the logging program", "enviar el QSO al programa de log") });
            var logFmt = Add(Lang.T("Formato", "Format", "Formato"), new ComboBox { ItemsSource = new[] { Lang.T("come WSJT-X/JTDX (Logged ADIF)", "like WSJT-X/JTDX (Logged ADIF)", "como WSJT-X/JTDX (Logged ADIF)"), Lang.T("come WSJT-X (QSO Logged)", "like WSJT-X (QSO Logged)", "como WSJT-X (QSO Logged)"), Lang.T("ADIF in testo", "plain ADIF text", "texto ADIF simple") }, SelectedIndex = s.LogFormat });
            ToolTip.SetTip(logFmt, Lang.T("Come WSJT-X/JTDX: va bene la connessione UDP in ingresso di Log4OM che già usi per JTDX (tipo JT_MESSAGE, di solito porta 2237). ", "Like WSJT-X/JTDX: works with the Log4OM inbound UDP connection you already use for JTDX (type JT_MESSAGE, usually port 2237). ", "Como WSJT-X/JTDX: funciona con la conexión UDP de entrada de Log4OM que ya usas para JTDX (tipo JT_MESSAGE, normalmente puerto 2237). ") +
                Lang.T("ADIF in testo: serve una connessione di tipo ADIF_MESSAGE (per esempio sulla porta 2333)", "Plain ADIF text: needs a connection of type ADIF_MESSAGE (for example on port 2333)", "Texto ADIF simple: necesita una conexión de tipo ADIF_MESSAGE (por ejemplo en el puerto 2333)"));
            var logHost = Add(Lang.T("Indirizzo", "Address", "Dirección"), new TextBox { Text = s.LogUdpHost });
            var logPort = Add(Lang.T("Porta UDP", "UDP port", "Puerto UDP"), Num(s.LogUdpPort, 1, 65535, 1));
            var logFile = Add(Lang.T("File ADIF", "ADIF file", "Archivo ADIF"), new TextBox { Text = s.LogFile, Watermark = Lang.T($"Documenti › {HfSunSdr.Brand.Name} › {HfSunSdr.Brand.AdiFile}", $"Documents › {HfSunSdr.Brand.Name} › {HfSunSdr.Brand.AdiFile}", $"Documentos › {HfSunSdr.Brand.Name} › {HfSunSdr.Brand.AdiFile}") });
            ToolTip.SetTip(logFile, Lang.T("Ogni QSO si aggiunge anche a questo file: si importa in qualunque log se l'invio UDP non è arrivato", "Every QSO is also appended to this file: any logger can import it if the UDP send did not arrive", "Cada QSO se añade también a este archivo: cualquier programa de log puede importarlo si el envío UDP no ha llegado"));
            ToolTip.SetTip(ptt, Lang.T("Attesa tra il passaggio in trasmissione e il primo segno CW, per dare tempo ai relè di amplificatore e antenna (" + (s.IsFlex ? "su un Flex si regola in SmartSDR: Settings › Radio Setup › TX › TX Delay" : "CW_MACROS_DELAY di ExpertSDR3") + ")", "Wait between switching to transmit and the first CW element, to give amplifier and antenna relays time (" + (s.IsFlex ? "on a Flex it is set in SmartSDR: Settings › Radio Setup › TX › TX Delay" : "ExpertSDR3 CW_MACROS_DELAY") + ")", "Espera entre el paso a transmisión y el primer signo CW, para dar tiempo a los relés del amplificador y de la antena (" + (s.IsFlex ? "en una Flex se ajusta en SmartSDR: Settings › Radio Setup › TX › TX Delay" : "CW_MACROS_DELAY de ExpertSDR3") + ")"));

            Tab("decode");
            Head(Lang.T("Decodificatore", "Decoder", "Decodificador"));
            var deep = Add(Lang.T("Motore", "Engine", "Motor"), new CheckBox { IsChecked = s.UseDeep, Content = Lang.T("DeepCW, rete neurale (se no: classico)", "DeepCW neural network (otherwise: classic)", "Red neuronal DeepCW (si no: clásico)") });
            ToolTip.SetTip(deep, Lang.T("DeepCW sbaglia molto meno con rumore, QSB e stazioni vicine; il testo arriva con circa 2 secondi di ritardo", "DeepCW makes far fewer errors with noise, QSB and nearby stations; the text arrives about 2 seconds late", "DeepCW comete muchos menos errores con ruido, QSB y estaciones cercanas; el texto llega unos 2 segundos más tarde"));
            var autoPitch = Add(Lang.T("Pitch dalla radio", "Pitch from the radio", "Tono desde la radio"), new CheckBox { IsChecked = s.AutoPitch, Content = s.IsFlex ? Lang.T("dal pitch CW di SmartSDR", "from the SmartSDR CW pitch", "del tono CW de SmartSDR") : Lang.T("dal filtro di ricezione di ExpertSDR3", "from the ExpertSDR3 receive filter", "del filtro de recepción de ExpertSDR3") });
            var pitch = Add("Pitch CW (Hz)", Num(s.PitchHz, 200, 1500, 10));
            var track = Add(Lang.T("Aggancio automatico", "Automatic lock", "Enganche automático"), new CheckBox { IsChecked = s.AutoTrack, Content = Lang.T("segue il segnale vicino al pitch", "follows the signal near the pitch", "sigue la señal cerca del tono") });
            var thr = Add(Lang.T("Soglia (classico, 0,25–0,75)", "Threshold (classic, 0.25–0.75)", "Umbral (clásico, 0,25–0,75)"), Num(s.Threshold, 0.25, 0.75, 0.05, "0.00"));
            var afc = Add(Lang.T("Autocentratura (AFC)", "Auto-centering (AFC)", "Centrado automático (AFC)"), new CheckBox { IsChecked = s.AutoCenter, Content = Lang.T("sposta il VFO per tenere il segnale sul pitch (spenta: il decodificatore insegue da solo)", "moves the VFO to keep the signal on the pitch (off: the decoder follows by itself)", "mueve el VFO para mantener la señal en el tono (desactivado: el decodificador la sigue por sí solo)") });
            var wpm = Add(Lang.T("Velocità RX fissa (classico)", "Fixed RX speed (classic)", "Velocidad RX fija (clásico)"), Num(s.FixedRxWpm, 0, 60, 1));
            ToolTip.SetTip(wpm, Lang.T("Solo per il decodificatore classico; 0 = automatica. DeepCW trova la velocità da solo", "Classic decoder only; 0 = automatic. DeepCW finds the speed by itself", "Solo decodificador clásico; 0 = automático. DeepCW encuentra la velocidad por sí solo"));
            Tab("look");
            Head(Lang.T("Cascata e zoom", "Waterfall and zoom", "Cascada y zoom"));
            var inten = Add(Lang.T("Intensità cascata", "Waterfall intensity", "Intensidad de la cascada"), new Slider { Minimum = 0, Maximum = 100, Value = s.Intensity });
            ToolTip.SetTip(inten, Lang.T("Anche con Ctrl + rotella sulla cascata; la rotella da sola cambia la velocità", "Also with Ctrl + wheel on the waterfall; the wheel alone changes the speed", "También con Ctrl + rueda sobre la cascada; la rueda sola cambia la velocidad"));
            var white = Add(Lang.T("Bianco dei segnali forti", "White of strong signals", "Blanco de las señales fuertes"), new Slider { Minimum = 0, Maximum = 100, Value = s.WaterfallWhite });
            ToolTip.SetTip(white, Lang.T("A sinistra i segnali fortissimi restano verdi e non abbagliano; anche con Maiusc + rotella sulla cascata", "To the left very strong signals stay green and do not dazzle; also with Shift + wheel on the waterfall", "Hacia la izquierda las señales muy fuertes se quedan verdes y no deslumbran; también con Mayús + rueda sobre la cascada"));
            var zoom = Add(Lang.T("Zoom interfaccia", "Interface zoom", "Zoom de la interfaz"), new ComboBox { ItemsSource = new[] { Lang.T("Automatico", "Automatic", "Automático"), "100 %", "125 %", "150 %", "175 %", "200 %", "250 %" }, SelectedIndex = s.UiScale switch { <= 0 => 0, < 1.13 => 1, < 1.38 => 2, < 1.63 => 3, < 1.88 => 4, < 2.25 => 5, _ => 6 } });
            ToolTip.SetTip(zoom, Lang.T("Per gli schermi grandi ad alta risoluzione; anche con Ctrl + «+», Ctrl + «−» e Ctrl + 0", "For large high-resolution screens; also with Ctrl + \"+\", Ctrl + \"−\" and Ctrl + 0", "Para pantallas grandes de alta resolución; también con Ctrl + «+», Ctrl + «−» y Ctrl + 0"));

            // colori a scelta: un quadratino del colore e il nome; un colore fuori elenco resta come «attuale»
            ComboBox ColorBox(uint current, (string name, uint argb)[]? palette = null)
            {
                var list = new List<(string name, uint argb)>(palette ?? Palette);
                int idx = list.FindIndex(x => (x.argb | 0xFF000000u) == (current | 0xFF000000u));
                if (idx < 0) { list.Add((Lang.T("attuale", "current", "actual"), current)); idx = list.Count - 1; }
                var items = new List<Control>();
                foreach (var (name, argb) in list)
                {
                    var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, Tag = argb };
                    row.Children.Add(new Border { Width = 14, Height = 14, CornerRadius = new CornerRadius(2), Background = new SolidColorBrush(Color.FromUInt32(argb | 0xFF000000u)), BorderBrush = Brushes.Gray, BorderThickness = new Thickness(1) });
                    row.Children.Add(new TextBlock { Text = name, VerticalAlignment = VerticalAlignment.Center });
                    items.Add(row);
                }
                return new ComboBox { ItemsSource = items, SelectedIndex = idx, MinWidth = 170 };
            }
            static uint ColorOf(ComboBox c, uint fallback) => c.SelectedItem is Control { Tag: uint v } ? v : fallback;

            Head(Lang.T("Aspetto del testo", "Text appearance", "Aspecto del texto"));
            var fonts = new List<string> { Lang.T("Predefinito (monospazio)", "Default (monospace)", "Predeterminada (monoespaciada)") };
            try { foreach (var ff in Avalonia.Media.FontManager.Current.SystemFonts) fonts.Add(ff.Name); } catch { }
            fonts = fonts.Take(1).Concat(fonts.Skip(1).Distinct().OrderBy(x => x, StringComparer.OrdinalIgnoreCase)).ToList();
            int fi = string.IsNullOrWhiteSpace(s.TextFont) ? 0 : fonts.FindIndex(x => string.Equals(x, s.TextFont, StringComparison.OrdinalIgnoreCase));
            if (fi < 0) { fonts.Add(s.TextFont); fi = fonts.Count - 1; }
            var font = Add(Lang.T("Carattere", "Font", "Fuente"), new ComboBox { ItemsSource = fonts, SelectedIndex = fi, MaxDropDownHeight = 400 });
            ToolTip.SetTip(font, Lang.T("Per il testo decodificato, l'elenco dello skimmer, i tasti delle macro e la casella di trasmissione. Un carattere monospazio tiene allineate le colonne", "For the decoded text, the skimmer list, the macro buttons and the transmit box. A monospaced font keeps the columns aligned", "Para el texto decodificado, la lista del skimmer, los botones de las macros y la casilla de transmisión. Una fuente monoespaciada mantiene las columnas alineadas"));
            var decSize = Add(Lang.T("Dimensione decodifica", "Decode size", "Tamaño decodificación"), Num(s.DecodeFontSize, 8, 48, 1));
            var skimSize = Add(Lang.T("Dimensione skimmer", "Skimmer size", "Tamaño skimmer"), Num(s.SkimFontSize, 8, 36, 1));
            var macroSize = Add(Lang.T("Dimensione tasti macro", "Macro button size", "Tamaño botones macro"), Num(s.MacroFontSize, 8, 28, 1));
            var textColor = Add(Lang.T("Colore del testo", "Text colour", "Color del texto"), ColorBox(s.TextColor));
            ToolTip.SetTip(textColor, Lang.T("Testo decodificato e testo dell'elenco dello skimmer", "Decoded text and the text in the skimmer list", "Texto decodificado y texto de la lista del skimmer"));
            var bgColor = Add(Lang.T("Colore dello sfondo", "Background colour", "Color de fondo"), ColorBox(s.BackgroundColor, BackPalette));
            ToolTip.SetTip(bgColor, Lang.T("Sfondo della finestra quando è opaca (di serie nero). Con il tasto ◐ lo sfondo diventa trasparente", "Window background when it is opaque (black by default). With the ◐ button the background becomes transparent", "Fondo de la ventana cuando es opaca (negro por defecto). Con el botón ◐ el fondo se vuelve transparente"));
            var bigText = Add(Lang.T("Testo grande", "Large text", "Texto grande"), new CheckBox { IsChecked = s.BigText, Content = Lang.T("testo, lettere e nominativi più grandi", "larger text, letters and callsigns", "texto, letras e indicativos más grandes") });
            ToolTip.SetTip(bigText, Lang.T("Una sola scelta per chi vede poco o tiene il monitor lontano: lettere sotto la cascata e nominativi più grandi (in grassetto), cascata più alta, testo decodificato almeno a 22 punti e skimmer almeno a 16. Toglila per tornare alle dimensioni scelte sopra", "One switch for those who see poorly or sit far from the monitor: larger letters under the waterfall and larger callsigns (bold), taller waterfall, decoded text at least 22 points and skimmer at least 16. Untick it to go back to the sizes chosen above", "Un solo interruptor para quien ve poco o está lejos del monitor: letras más grandes bajo la cascada e indicativos más grandes (en negrita), cascada más alta, texto decodificado de al menos 22 puntos y skimmer de al menos 16. Desmárcalo para volver a los tamaños elegidos arriba"));

            Head(Lang.T("Nominativi già collegati", "Callsigns already worked", "Indicativos ya trabajados"));
            var workedOn = Add(Lang.T("Colori dal mio log", "Colours from my log", "Colores según mi log"), new CheckBox { IsChecked = s.WorkedColorsOn, Content = Lang.T($"usa {HfSunSdr.Brand.AdiFile}", $"use {HfSunSdr.Brand.AdiFile}", $"usar {HfSunSdr.Brand.AdiFile}") });
            ToolTip.SetTip(workedOn, Lang.T($"{HfSunSdr.Brand.Name} legge una volta sola, all'avvio, il suo file dei QSO ({HfSunSdr.Brand.AdiFile}, quello di Log QSO) e lo tiene in memoria; ogni QSO registrato si aggiunge subito. Non legge i log di altri programmi e non rallenta la decodifica", $"{HfSunSdr.Brand.Name} reads its own QSO file ({HfSunSdr.Brand.AdiFile}, the Log QSO one) once at startup and keeps it in memory; every QSO you log is added at once. It does not read other programs' logs and does not slow down decoding", $"{HfSunSdr.Brand.Name} lee su propio archivo de QSO ({HfSunSdr.Brand.AdiFile}, el de Log QSO) una vez al arrancar y lo mantiene en memoria; cada QSO que registras se añade enseguida. No lee los logs de otros programas y no ralentiza la decodificación"));
            var newColor = Add(Lang.T("Mai collegato", "Never worked", "Nunca trabajado"), ColorBox(s.WorkedNewColor));
            var bandColor = Add(Lang.T("Collegato su altra banda", "Worked on another band", "Trabajado en otra banda"), ColorBox(s.WorkedBandColor));
            var dupeColor = Add(Lang.T("Doppio (questa banda)", "Dupe (this band)", "Duplicado (esta banda)"), ColorBox(s.WorkedDupeColor));
            // i colori si vedono subito sulla finestra principale; Annulla (o la chiusura senza Salva) rimette quelli di prima
            var origColors = (s.TextColor, s.BackgroundColor, s.WorkedNewColor, s.WorkedBandColor, s.WorkedDupeColor);
            void Live()
            {
                s.TextColor = ColorOf(textColor, s.TextColor);
                s.BackgroundColor = ColorOf(bgColor, s.BackgroundColor);
                s.WorkedNewColor = ColorOf(newColor, s.WorkedNewColor);
                s.WorkedBandColor = ColorOf(bandColor, s.WorkedBandColor);
                s.WorkedDupeColor = ColorOf(dupeColor, s.WorkedDupeColor);
                LivePreview?.Invoke();
            }
            foreach (var cb in new[] { textColor, bgColor, newColor, bandColor, dupeColor }) cb.SelectionChanged += (_, _) => Live();
            bool saved = false;
            Closed += (_, _) =>
            {
                if (saved) return;
                (s.TextColor, s.BackgroundColor, s.WorkedNewColor, s.WorkedBandColor, s.WorkedDupeColor) = origColors;
                LivePreview?.Invoke();
            };

            Tab("skim");
            Head(Lang.T("Skimmer (flusso IQ)", "Skimmer (IQ stream)", "Skimmer (flujo IQ)"));
            var iq = Add(Lang.T("Larghezza di banda", "Bandwidth", "Ancho de banda"), new ComboBox { ItemsSource = new[] { "48 kHz", "96 kHz", "192 kHz" }, SelectedIndex = s.IqRate switch { 48000 => 0, 192000 => 2, _ => 1 } });
            var det = Add(Lang.T("Soglia di rilevamento (dB)", "Detection threshold (dB)", "Umbral de detección (dB)"), Num(s.SkimmerDetectDb, 4, 20, 1));
            var deepN = Add(Lang.T("Segnali con DeepCW", "Signals with DeepCW", "Señales con DeepCW"), Num(s.SkimmerDeepChannels, 0, 200, 4));
            ToolTip.SetTip(deepN, Lang.T("I segnali più forti dello skimmer decodificati con la rete neurale; ognuno costa circa lo 0,6 % di un core (i calcoli si dividono sui core del PC)", "The strongest skimmer signals decoded with the neural network; each costs about 0.6 % of one core (the work is spread over the PC cores)", "Las señales más fuertes del skimmer decodificadas con la red neuronal; cada una cuesta alrededor del 0,6 % de un núcleo (el trabajo se reparte entre los núcleos del PC)"));
            var mir = Add(Lang.T("Spettro rovesciato", "Inverted spectrum", "Espectro invertido"), new CheckBox { IsChecked = s.SkimmerMirror, Content = Lang.T("scambia I e Q", "swap I and Q", "intercambiar I y Q") });
            string[] where = { Lang.T($"solo su {HfSunSdr.Brand.Name}", $"on {HfSunSdr.Brand.Name} only", $"solo en {HfSunSdr.Brand.Name}"), Lang.T($"solo su {HfSunSdr.Brand.RadioApp}", $"on {HfSunSdr.Brand.RadioApp} only", $"solo en {HfSunSdr.Brand.RadioApp}"), Lang.T($"su {HfSunSdr.Brand.Name} ed {HfSunSdr.Brand.RadioApp}", $"on {HfSunSdr.Brand.Name} and {HfSunSdr.Brand.RadioApp}", $"en {HfSunSdr.Brand.Name} y {HfSunSdr.Brand.RadioApp}") };
            var spotsWhere = Add(Lang.T("Nominativi decodificati", "Decoded callsigns", "Indicativos decodificados"), new ComboBox { ItemsSource = where, SelectedIndex = s.SpotsWhere });
            ToolTip.SetTip(spotsWhere, Lang.T($"{HfSunSdr.Brand.Name}: in verde sulla cascata. {HfSunSdr.Brand.RadioApp}: spot verdi sul panorama della radio (via {HfSunSdr.Brand.Link})", $"{HfSunSdr.Brand.Name}: in green on the waterfall. {HfSunSdr.Brand.RadioApp}: green spots on the radio panorama (via {HfSunSdr.Brand.Link})", $"{HfSunSdr.Brand.Name}: en verde sobre la cascada. {HfSunSdr.Brand.RadioApp}: spots verdes en el panorama de la radio (vía {HfSunSdr.Brand.Link})"));
            var where599 = Add(Lang.T("Ultimo e penultimo 599", "Last and previous 599", "Último y penúltimo 599"), new ComboBox { ItemsSource = where, SelectedIndex = s.Where599 });
            ToolTip.SetTip(where599, Lang.T($"{HfSunSdr.Brand.Name}: frecce rossa e arancione nello skimmer. {HfSunSdr.Brand.RadioApp}: spot «599-NOMINATIVO» rosso e arancione sul panorama", $"{HfSunSdr.Brand.Name}: red and orange arrows in the skimmer. {HfSunSdr.Brand.RadioApp}: red and orange \"599-CALL\" spots on the panorama", $"{HfSunSdr.Brand.Name}: flechas roja y naranja en el skimmer. {HfSunSdr.Brand.RadioApp}: spots «599-INDICATIVO» rojo y naranja en el panorama"));
            var spotColor = Add(Lang.T($"Colore spot su {HfSunSdr.Brand.RadioApp}", $"Spot colour on {HfSunSdr.Brand.RadioApp}", $"Color de los spots en {HfSunSdr.Brand.RadioApp}"), ColorBox(s.SpotColor));
            ToolTip.SetTip(spotColor, Lang.T($"Colore dei nominativi decodificati sul panorama di {HfSunSdr.Brand.RadioApp}. Carattere e dimensione li decide {HfSunSdr.Brand.RadioApp}", $"Colour of the decoded callsigns on the {HfSunSdr.Brand.RadioApp} panorama. Font and size are set by {HfSunSdr.Brand.RadioApp}", $"Color de los indicativos decodificados en el panorama de {HfSunSdr.Brand.RadioApp}. Fuente y tamaño los decide {HfSunSdr.Brand.RadioApp}"));
            var last599Color = Add(Lang.T("Colore ultimo 599", "Last 599 colour", "Color último 599"), ColorBox(s.Spot599LastColor));
            var prev599Color = Add(Lang.T("Colore penultimo 599", "Previous 599 colour", "Color penúltimo 599"), ColorBox(s.Spot599PrevColor));
            var spotOn = Add(Lang.T("Spot ai programmi di log", "Spots to logging programs", "Spots a los programas de log"), new CheckBox { IsChecked = s.SpotServerOn, Content = Lang.T("server Telnet su localhost", "Telnet server on localhost", "Servidor telnet en localhost") });
            var spotPort = Add(Lang.T("Porta Telnet", "Telnet port", "Puerto telnet"), Num(s.SpotServerPort, 1, 65535, 1));
            Head(Lang.T("DX cluster (nominativi sulla cascata)", "DX cluster (callsigns on the waterfall)", "DX cluster (indicativos en la cascada)"));
            var clOn = Add("Cluster", new CheckBox { IsChecked = s.ClusterOn, Content = Lang.T("mostra gli spot del cluster", "show the cluster spots", "mostrar los spots del cluster") });
            var clHost = Add(Lang.T("Indirizzo", "Address", "Dirección"), new TextBox { Text = s.ClusterHost, Watermark = Lang.T("127.0.0.1 = Log4OM su questo PC", "127.0.0.1 = Log4OM on this PC", "127.0.0.1 = Log4OM en este PC") });
            var clPort = Add(Lang.T("Porta Telnet", "Telnet port", "Puerto telnet"), Num(s.ClusterPort, 1, 65535, 1));
            ToolTip.SetTip(clHost, Lang.T("In Log4OM: Impostazioni › Cluster › attiva il «Cluster server» interno (rimanda gli spot che Log4OM riceve) e scrivi qui la sua porta. Va bene anche un DX cluster qualunque (host e porta telnet): il login è il tuo nominativo", "In Log4OM: Settings › Cluster › enable the internal \"Cluster server\" (it forwards the spots Log4OM receives) and enter its port here. Any DX cluster works too (telnet host and port): the login is your callsign", "En Log4OM: Ajustes › Cluster › activa el «Cluster server» interno (reenvía los spots que recibe Log4OM) y escribe aquí su puerto. También vale cualquier DX cluster (host y puerto telnet): el login es tu indicativo"));
            Tab("decode");
            Head(Lang.T("Altro", "Other", "Otros"));
            var qsyClear = Add(Lang.T("Cambio di frequenza", "Frequency change", "Cambio de frecuencia"), new CheckBox { IsChecked = s.ClearOnQsy, Content = Lang.T("pulisci lo schermo di decodifica", "clear the decode screen", "borrar la pantalla de decodificación") });
            ToolTip.SetTip(qsyClear, Lang.T("Quando giri la manopola o cambi banda (spostamenti da 300 Hz in su, a manopola ferma) il testo decodificato si cancella. Non vale per i clic sulla cascata e per il doppio clic nello skimmer", "When you turn the knob or change band (moves of 300 Hz or more, once the knob stops) the decoded text is cleared. Clicks on the waterfall and skimmer double-clicks do not count", "Cuando giras el mando o cambias de banda (movimientos de 300 Hz o más, una vez parado el mando) el texto decodificado se borra. Los clics en la cascada y los dobles clics en el skimmer no cuentan"));
            Tab("log");
            Head(Lang.T("Aggiornamenti e registro", "Updates and log file", "Actualizaciones y archivo de log"));
            var upd = Add(Lang.T("Aggiornamenti", "Updates", "Actualizaciones"), new CheckBox { IsChecked = s.CheckUpdates, Content = Lang.T("controlla su GitHub all'avvio e ogni 2 ore", "check GitHub at startup and every 2 hours", "consultar GitHub al arrancar y cada 2 horas") });
            var logBtn = new Button { Content = Lang.T("Apri la cartella del registro", "Open the log folder", "Abrir la carpeta del log"), Padding = new Thickness(8, 2) };
            ToolTip.SetTip(logBtn, Lang.T($"Se qualcosa non va, manda allo sviluppatore il file {System.IO.Path.GetFileName(Engine.LogPath)} che trovi in questa cartella ({Engine.LogFolder})", $"If something goes wrong, send the developer the file {System.IO.Path.GetFileName(Engine.LogPath)} found in this folder ({Engine.LogFolder})", $"Si algo va mal, envía al desarrollador el archivo {System.IO.Path.GetFileName(Engine.LogPath)} que está en esta carpeta ({Engine.LogFolder})"));
            logBtn.Click += (_, _) =>
            {
                try
                {
                    System.IO.Directory.CreateDirectory(Engine.LogFolder);
                    _ = Avalonia.Platform.Storage.LauncherExtensions.LaunchDirectoryInfoAsync(Launcher, new System.IO.DirectoryInfo(Engine.LogFolder));
                }
                catch { }
            };
            var copyBtn = new Button { Content = Lang.T("Copia rapporto", "Copy report", "Copiar informe"), Padding = new Thickness(8, 2), Margin = new Thickness(6, 0, 0, 0) };
            ToolTip.SetTip(copyBtn, Lang.T("Copia negli appunti versione, sistema, radio e ultime righe del registro: incollale in un messaggio o in una e-mail allo sviluppatore (Ctrl + V)", "Copies version, system, radio and the last log lines to the clipboard: paste them into a message or e-mail to the developer (Ctrl + V)", "Copia versión, sistema, radio y las últimas líneas del log al portapapeles: pégalos en un mensaje o correo al desarrollador (Ctrl + V)"));
            copyBtn.Click += async (_, _) =>
            {
                try
                {
                    if (Clipboard != null) await Clipboard.SetTextAsync(Engine.Report(s));
                    copyBtn.Content = Lang.T("Copiato ✓", "Copied ✓", "Copiado ✓");
                }
                catch { copyBtn.Content = Lang.T("Non riuscito", "Failed", "Error"); }
            };
            var logRow = new StackPanel { Orientation = Orientation.Horizontal };
            logRow.Children.Add(logBtn); logRow.Children.Add(copyBtn);
            Add(Lang.T("Registro per lo sviluppatore", "Log for the developer", "Log para el desarrollador"), logRow);
            // per rivedere le finestre che compaiono da sole una volta sola (prima apertura, contributo)
            var firstBtn = new Button { Content = Lang.T("Configurazione iniziale…", "First-run setup…", "Configuración inicial…"), Padding = new Thickness(8, 2) };
            firstBtn.Click += (_, _) => { ShowAfter = "firstrun"; Close(false); };
            var supBtn = new Button { Content = Lang.T("Finestra contributo…", "Contribution window…", "Ventana de contribución…"), Padding = new Thickness(8, 2), Margin = new Thickness(6, 0, 0, 0) };
            supBtn.Click += (_, _) => { ShowAfter = "support"; Close(false); };
            var againRow = new StackPanel { Orientation = Orientation.Horizontal };
            againRow.Children.Add(firstBtn); againRow.Children.Add(supBtn);
            Add(Lang.T("Rivedi le finestre", "Show again", "Mostrar de nuevo"), againRow);
            Tab("decode");
            var scp = Add(Lang.T("Database nominativi", "Callsign database", "Base de datos de indicativos"), new TextBox { Text = s.ScpPath, Watermark = Lang.T("SCP.DB o MASTER.SCP (vuoto: accanto al programma)", "SCP.DB or MASTER.SCP (empty: next to the program)", "SCP.DB o MASTER.SCP (vacío: junto al programa)") });
            ToolTip.SetTip(scp, Lang.T("Percorso del file SCP.DB (SQLite) o MASTER.SCP: lo skimmer preferisce i nominativi noti e corregge quelli quasi giusti", "Path of the SCP.DB (SQLite) or MASTER.SCP file: the skimmer prefers known callsigns and fixes nearly-right ones", "Ruta del archivo SCP.DB (SQLite) o MASTER.SCP: el skimmer prefiere los indicativos conocidos y corrige los casi correctos"));

            var ok = new Button { Content = Lang.T("Salva", "Save", "Guardar"), IsDefault = true, Margin = new Thickness(0, 0, 6, 0) };
            var cancel = new Button { Content = Lang.T("Annulla", "Cancel", "Cancelar"), IsCancel = true };
            ok.Click += (_, _) =>
            {
                s.Radio = AppSettings.RadioKeys[Math.Max(0, radio.SelectedIndex)];
                s.TciHost = (host.Text ?? "127.0.0.1").Trim();
                s.TciPort = (int)(port.Value ?? 40001);
                s.Receiver = (int)(rx.Value ?? 0);
                s.FlexHost = (flexHost.Text ?? "").Trim();
                s.FlexPort = (int)(flexPort.Value ?? 4992);
                s.FlexSlice = Math.Max(0, slice.SelectedIndex);
                s.DaxChannel = (int)(dax.Value ?? 1);
                s.IcomPort = icomPort.SelectedIndex <= 0 ? "" : icomPort.SelectedItem as string ?? "";
                s.CatEnabled = catOn.IsChecked == true;
                s.CatPort = catPort.SelectedItem as string ?? "COM1";
                s.CatBaud = catBaud.SelectedItem is int b ? b : 4800;
                s.CatId = idVals[Math.Max(0, catId.SelectedIndex)];
                s.CatAutoSend = catAuto.IsChecked == true;
                s.MyCall = (my.Text ?? "").Trim().ToUpperInvariant();
                if (s.MyCall.Length > 0) s.FirstRunDone = true;
                s.CqZone = (cqz.Text ?? "").Trim();
                s.ItuZone = (ituz.Text ?? "").Trim();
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
                s.SpotsWhere = Math.Max(0, spotsWhere.SelectedIndex);
                s.Where599 = Math.Max(0, where599.SelectedIndex);
                s.SpotServerOn = spotOn.IsChecked == true;
                s.SpotServerPort = (int)(spotPort.Value ?? 7300);
                s.ClusterOn = clOn.IsChecked == true;
                s.CheckUpdates = upd.IsChecked == true;
                s.ClearOnQsy = qsyClear.IsChecked == true;
                s.Language = lang.SelectedIndex switch { 1 => "it", 2 => "en", 3 => "es", _ => "" };
                s.ClusterHost = string.IsNullOrWhiteSpace(clHost.Text) ? "127.0.0.1" : clHost.Text.Trim();
                s.ClusterPort = (int)(clPort.Value ?? 7373);
                s.TextFont = font.SelectedIndex <= 0 ? "" : font.SelectedItem as string ?? "";
                s.DecodeFontSize = (double)(decSize.Value ?? 15);
                s.SkimFontSize = (double)(skimSize.Value ?? 12);
                s.MacroFontSize = (double)(macroSize.Value ?? 11);
                s.TextColor = ColorOf(textColor, s.TextColor);
                s.BackgroundColor = ColorOf(bgColor, s.BackgroundColor);
                s.SpotColor = ColorOf(spotColor, s.SpotColor);
                s.Spot599LastColor = ColorOf(last599Color, s.Spot599LastColor);
                s.Spot599PrevColor = ColorOf(prev599Color, s.Spot599PrevColor);
                s.BigText = bigText.IsChecked == true;
                s.WorkedColorsOn = workedOn.IsChecked == true;
                s.WorkedNewColor = ColorOf(newColor, s.WorkedNewColor);
                s.WorkedBandColor = ColorOf(bandColor, s.WorkedBandColor);
                s.WorkedDupeColor = ColorOf(dupeColor, s.WorkedDupeColor);
                s.CutNumbers = cut.IsChecked == true;
                for (int i = 0; i < AppSettings.MacroCount; i++)
                {
                    s.ContestMacros[i].Name = s.FromFriendly(cNames[i].Text ?? "").Trim();
                    s.ContestMacros[i].Text = s.FromFriendly(cTexts[i].Text ?? "");
                }
                saved = true;
                Close(true);
            };
            cancel.Click += (_, _) => Close(false);
            var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(12, 0, 12, 12) };
            buttons.Children.Add(ok); buttons.Children.Add(cancel);
            buttons.Margin = new Thickness(12, 8, 12, 12);
            var root = new DockPanel();
            DockPanel.SetDock(buttons, Dock.Bottom);
            root.Children.Add(buttons);
            root.Children.Add(tabs);
            Content = root;
            // altezza fissa, presa dalla scheda più lunga (Connessione con le righe dell'MB1): nessuna scheda scorre
            Opened += (_, _) =>
            {
                int selTab = tabs.SelectedIndex, selRadio = radio.SelectedIndex;
                bool catWas = catOn.IsChecked == true;
                radio.SelectedIndex = 1;
                double need = 0;
                for (int i = 0; i < tabs.ItemCount; i++)
                {
                    tabs.SelectedIndex = i;
                    tabs.UpdateLayout();
                    if (tabs.Items[i] is TabItem { Content: ScrollViewer sv }) need = Math.Max(need, sv.Extent.Height - sv.Viewport.Height);
                }
                radio.SelectedIndex = selRadio; catOn.IsChecked = catWas;
                tabs.SelectedIndex = selTab;
                if (need > 0)
                {
                    double max = (Screens.ScreenFromWindow(this) ?? Screens.Primary) is { } sc ? sc.WorkingArea.Height / sc.Scaling - 40 : 1000;
                    Height = Math.Min(max, Height + need + 8);
                }
            };
        }
    }
}
