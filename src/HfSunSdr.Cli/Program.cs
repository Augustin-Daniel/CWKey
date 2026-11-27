// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: AGPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading;
using HfSunSdr.Dsp;
using HfSunSdr.Morse;
using HfSunSdr.Tci;

namespace HfSunSdr.Cli
{
    /// <summary>Strumenti a riga di comando: decodifica di file WAV, generatore di CW, radio simulata, prova di qualità.</summary>
    public static class Program
    {
        private const string Help = @"hfsun-cw — strumenti del decodificatore CW di HF-Sun-SDR

  hfsun-cw decode <file.wav> [--pitch 600] [--width 100] [--no-track] [--wpm 0]
      decodifica una registrazione (qualunque frequenza di campionamento, mono o stereo)

  hfsun-cw synth <file.wav> ""TESTO"" [--wpm 20] [--pitch 600] [--snr 10] [--jitter 0] [--rate 8000] [--seed 1]
      genera un file WAV di prova con il CW del testo, con rumore e irregolarità a scelta

  hfsun-cw simulate [--port 40001] [--text ""CQ DE IK0ABC K""] [--wpm 20] [--pitch 620] [--snr 15]
      radio finta TCI su questo PC, per provare il programma senza la SunSDR

  hfsun-cw bench
      prova di qualità: errore sui caratteri a varie velocità, rumore e manipolazione a mano

  hfsun-cw bench-skimmer [--rate 192000] [--stations 100] [--seconds 20] [--snr 10]
      prova di velocità dello skimmer: stazioni sintetiche su tutta la banda IQ, tempo di calcolo
      rispetto al tempo reale e quante stazioni sono state decodificate";

        public static int Main(string[] args)
        {
            if (args.Length == 0) { Console.WriteLine(Help); return 0; }
            var opt = Options(args);
            try
            {
                switch (args[0])
                {
                    case "decode": return Decode(args[1], opt);
                    case "synth": return Synth(args[1], args[2], opt);
                    case "simulate": return Simulate(opt);
                    case "bench": return Bench();
                    case "bench-skimmer": return BenchSkimmer(opt);
                    default: Console.WriteLine(Help); return 1;
                }
            }
            catch (IndexOutOfRangeException) { Console.WriteLine(Help); return 1; }
            catch (Exception ex) { Console.Error.WriteLine("Errore: " + ex.Message); return 2; }
        }

        private static Dictionary<string, string> Options(string[] args)
        {
            var d = new Dictionary<string, string>();
            for (int i = 1; i < args.Length; i++)
                if (args[i].StartsWith("--"))
                {
                    string k = args[i][2..];
                    d[k] = i + 1 < args.Length && !args[i + 1].StartsWith("--") ? args[++i] : "true";
                }
            return d;
        }

        private static double D(Dictionary<string, string> o, string k, double def) =>
            o.TryGetValue(k, out var v) && double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out double x) ? x : def;

        private static int Decode(string path, Dictionary<string, string> o)
        {
            var (x, rate) = WavFile.ReadMono(path);
            var rx = new CwReceiver(D(o, "pitch", 600), D(o, "width", 100)) { AutoTrack = !o.ContainsKey("no-track") };
            rx.Decoder.FixedWpm = (int)D(o, "wpm", 0);
            rx.Decoder.Text += s => Console.Write(s);
            rx.PitchMoved += f => Console.Error.WriteLine($"[aggancio a {f:0} Hz]");
            int block = Math.Max(1, rate / 50);
            for (int i = 0; i < x.Length; i += block)
            {
                int n = Math.Min(block, x.Length - i);
                rx.Process(x[i..(i + n)], n, rate);
            }
            Console.WriteLine();
            Console.Error.WriteLine($"[{x.Length / (double)rate:0.0} s a {rate} Hz, ultima velocità {rx.Decoder.Wpm:0} WPM, tono {rx.DecodeHz:0} Hz]");
            return 0;
        }

        private static int Synth(string path, string text, Dictionary<string, string> o)
        {
            var s = new MorseSynth
            {
                Wpm = D(o, "wpm", 20), PitchHz = D(o, "pitch", 600), SnrDb = D(o, "snr", double.PositiveInfinity),
                Jitter = D(o, "jitter", 0), SampleRate = (int)D(o, "rate", 8000), Seed = (int)D(o, "seed", 1)
            };
            var x = s.Generate(text);
            WavFile.WriteMono16(path, x, s.SampleRate);
            Console.WriteLine($"Scritto {path}: {x.Length / (double)s.SampleRate:0.0} s");
            return 0;
        }

        private static int Simulate(Dictionary<string, string> o)
        {
            int port = (int)D(o, "port", 40001);
            using var sim = new TciSimulator(port)
            {
                Text = o.TryGetValue("text", out var t) ? t : "CQ CQ DE IK0ABC IK0ABC K",
                Wpm = D(o, "wpm", 20), PitchHz = D(o, "pitch", 620), SnrDb = D(o, "snr", 15)
            };
            sim.CommandReceived += c => Console.WriteLine("← " + c);
            sim.Start();
            Console.WriteLine($"Radio simulata TCI su ws://127.0.0.1:{port} (Ctrl+C per uscire)");
            var done = new ManualResetEventSlim();
            Console.CancelKeyPress += (_, e) => { e.Cancel = true; done.Set(); };
            done.Wait();
            return 0;
        }

        private static int Bench()
        {
            const string msg = "CQ CQ DE IZ0JNY IZ0JNY PSE K = UR RST 599 5NN QTH ROMA = 73 TU";
            Console.WriteLine("WPM   SNR(dB) jitter  errore");
            foreach (double wpm in new[] { 8.0, 15, 25, 35, 45, 55 })
                foreach (double snr in new[] { 99.0, 10, 6, 3 })
                    foreach (double jit in new[] { 0.0, 0.10 })
                    {
                        double err = 0;
                        for (int seed = 1; seed <= 3; seed++)
                        {
                            var x = new MorseSynth { Wpm = wpm, SnrDb = snr >= 99 ? double.PositiveInfinity : snr, Jitter = jit, Seed = seed, PitchHz = 600 }.Generate("VVV " + msg);
                            var rx = new CwReceiver(600, 100) { AutoTrack = true, AutoWidth = true };
                            var sb = new StringBuilder();
                            rx.Decoder.Text += s => sb.Append(s);
                            for (int i = 0; i < x.Length; i += 160) { int n = Math.Min(160, x.Length - i); rx.Process(x[i..(i + n)], n, 8000); }
                            string got = string.Join(' ', sb.ToString().Split(' ', StringSplitOptions.RemoveEmptyEntries));
                            int k = got.IndexOf("CQ", StringComparison.Ordinal);
                            err += Cer(msg, k >= 0 ? got[k..] : got);
                        }
                        Console.WriteLine($"{wpm,3}   {(snr >= 99 ? "∞" : snr.ToString(CultureInfo.InvariantCulture)),5}   {jit,5:0.00}   {err / 3 * 100,5:0.0} %");
                    }
            return 0;
        }

        private static int BenchSkimmer(Dictionary<string, string> o)
        {
            int rate = (int)D(o, "rate", 192000), count = (int)D(o, "stations", 100);
            double seconds = D(o, "seconds", 20), snr = D(o, "snr", 10);
            var rnd = new Random(5);
            var iq = new float[(int)(rate * seconds) * 2];
            var calls = new List<(double off, string call)>();
            double span = rate * 0.9, step = span / count;
            Console.Write($"Genero {count} stazioni a {rate / 1000} kHz per {seconds} s… ");
            for (int i = 0; i < count; i++)
            {
                double off = -span / 2 + step * (i + 0.5) + rnd.Next(-20, 20);
                if (Math.Abs(off) < 150) off += 300;
                string call = $"{(char)('A' + rnd.Next(26))}{(char)('A' + rnd.Next(26))}{rnd.Next(10)}{(char)('A' + rnd.Next(26))}{(char)('A' + rnd.Next(26))}{(char)('A' + rnd.Next(26))}";
                calls.Add((off, call));
                new MorseSynth { SampleRate = rate, Wpm = 14 + rnd.Next(30), Amplitude = 0.02, Seed = i + 1, Jitter = 0.03 }
                    .AddToIq(iq, $"VVV CQ DE {call} {call} CQ DE {call} {call} K", off, rnd.Next(1500));
            }
            MorseSynth.AddNoise(iq, rate, 0.02, snr);
            Console.WriteLine("fatto.");
            var sk = new Skimmer(rate);
            int block = rate / 50;
            var sw = System.Diagnostics.Stopwatch.StartNew();
            var cpu0 = System.Diagnostics.Process.GetCurrentProcess().TotalProcessorTime;
            for (int i = 0; i < iq.Length / 2; i += block)
            {
                int n = Math.Min(block, iq.Length / 2 - i);
                sk.Process(iq.AsSpan(2 * i, 2 * n), n);
            }
            sw.Stop();
            var cpu = System.Diagnostics.Process.GetCurrentProcess().TotalProcessorTime - cpu0;
            var chans = sk.Channels;
            int ok = 0;
            foreach (var (off, call) in calls)
                if (chans.Exists(c => Math.Abs(c.OffsetHz - off) < 60 && c.Text.Contains(call))) ok++;
            Console.WriteLine($"FFT {sk.FftSize} punti, righe {sk.BinHz:0.0} Hz, una ogni {Skimmer.TickMs} ms");
            Console.WriteLine($"Calcolo: {sw.Elapsed.TotalSeconds:0.00} s per {seconds} s di segnale = {seconds / sw.Elapsed.TotalSeconds:0.0} volte il tempo reale (CPU {cpu.TotalSeconds:0.00} s, {cpu.TotalSeconds / seconds * 100:0.0} % di un core)");
            Console.WriteLine($"Canali aperti: {chans.Count}; stazioni decodificate con il nominativo giusto: {ok} su {count}");
            return 0;
        }

        private static double Cer(string a, string b)
        {
            var d = new int[a.Length + 1, b.Length + 1];
            for (int i = 0; i <= a.Length; i++) d[i, 0] = i;
            for (int j = 0; j <= b.Length; j++) d[0, j] = j;
            for (int i = 1; i <= a.Length; i++)
                for (int j = 1; j <= b.Length; j++)
                    d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + (a[i - 1] == b[j - 1] ? 0 : 1));
            return (double)d[a.Length, b.Length] / a.Length;
        }
    }
}
