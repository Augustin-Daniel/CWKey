// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: AGPL-3.0-or-later

using System;
using System.Collections.Concurrent;
using HfSunSdr.Dsp;
using HfSunSdr.Settings;
using HfSunSdr.Tci;

namespace HfSunSdr.App
{
    /// <summary>
    /// Collega il TCI alla catena di ricezione (decodificatore sul pitch e skimmer sul flusso IQ).
    /// L'audio arriva sul thread del WebSocket; l'interfaccia legge le code a ogni passo del suo timer.
    /// </summary>
    public sealed class Engine : IDisposable
    {
        public AppSettings Settings { get; }
        public TciClient? Tci { get; private set; }
        public CwReceiver Receiver { get; }
        public Skimmer? Skimmer { get; private set; }

        public readonly ConcurrentQueue<string> RxText = new();
        public readonly ConcurrentQueue<string> TxEcho = new();
        public readonly ConcurrentQueue<string> LogLines = new();
        public readonly ConcurrentQueue<float[]> Rows = new();
        public bool SkimmerOn { get; private set; }
        /// <summary>Rapporti 599 decodificati dallo skimmer: frequenza e nominativo del canale.</summary>
        public readonly ConcurrentQueue<(long hz, string call)> Reports = new();
        /// <summary>Ultima riga dello spettro dello skimmer (dB, da -Fs/2 a +Fs/2).</summary>
        public volatile float[]? LastSkimmerRow;
        public Spots.SpotServer? SpotServer { get; private set; }

        public void StartSpotServer()
        {
            SpotServer?.Dispose();
            SpotServer = null;
            if (!Settings.SpotServerOn) return;
            try
            {
                var srv = new Spots.SpotServer(Settings.SpotServerPort, Settings.MyCall);
                srv.Start();
                SpotServer = srv;
                LogLines.Enqueue($"{DateTime.Now:HH:mm:ss} Spot per i programmi di log su telnet://localhost:{Settings.SpotServerPort}");
            }
            catch (Exception ex) { LogLines.Enqueue($"{DateTime.Now:HH:mm:ss} Server degli spot non avviato: {ex.Message}"); }
        }
        public volatile bool TxQueueEmpty = true;

        public Engine(AppSettings s)
        {
            Settings = s;
            Receiver = new CwReceiver(s.PitchHz, s.FilterHz) { AutoTrack = s.AutoTrack };
            Receiver.Decoder.ThresholdFactor = s.Threshold;
            Receiver.Decoder.FixedWpm = s.FixedRxWpm;
            Receiver.Decoder.Text += t => RxText.Enqueue(t);
            Receiver.SpectrumRow += r => { if (Rows.Count < 64) Rows.Enqueue((float[])r.Clone()); };
        }

        public void Connect()
        {
            Tci?.Dispose();
            var t = new TciClient(Settings.TciHost, Settings.TciPort, Settings.Receiver)
            {
                AudioWanted = true,
                IqWanted = SkimmerOn ? Settings.IqRate : 0,
            };
            t.Log += l => LogLines.Enqueue($"{DateTime.Now:HH:mm:ss} {l}");
            t.RxAudio += (x, n, r) => Receiver.Process(x, n, r);
            t.IqData += OnIq;
            t.CwMonitor += c => TxEcho.Enqueue(c);
            t.CwQueueEmpty += () => TxQueueEmpty = true;
            Tci = t;
            t.Start();
        }

        private void OnIq(float[] iq, int pairs, int rate, long center)
        {
            if (!SkimmerOn) return;
            var sk = Skimmer;
            if (sk == null || sk.SampleRate != rate)
            {
                sk = new Skimmer(rate) { CenterHz = center, DetectDb = Settings.SkimmerDetectDb, Mirror = Settings.SkimmerMirror };
                sk.SpectrumRow += r => LastSkimmerRow = (float[])r.Clone();
                sk.Report599 += (ch, _) => Reports.Enqueue((ch.FrequencyHz, Morse.Callsign.Find(ch.Text) ?? ""));
                Skimmer = sk;
            }
            if (sk.CenterHz != center) { sk.Clear(); sk.SetCenter(center); }
            sk.Process(iq, pairs);
        }

        public async void SetSkimmer(bool on)
        {
            SkimmerOn = on;
            if (Tci == null) return;
            if (on) await Tci.StartIqAsync(Settings.IqRate);
            else { await Tci.StopIqAsync(); Skimmer = null; }
        }

        public void Dispose() { Tci?.Dispose(); SpotServer?.Dispose(); }
    }
}
