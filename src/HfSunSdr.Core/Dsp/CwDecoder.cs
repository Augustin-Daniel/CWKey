// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// Derivato da IP-TRX-CTRL (Audio/Cw.cs, CwDecoder), Copyright (C) 2026 Costantino Cerrotta IC8TEM
// SPDX-License-Identifier: AGPL-3.0-or-later

using System;
using System.Text;
using HfSunSdr.Morse;

namespace HfSunSdr.Dsp
{
    /// <summary>
    /// Decodificatore CW: demodulazione I/Q sul pitch (equivale a un Goertzel scorrevole), filtro a media
    /// mobile largo quanto la banda scelta, soglia adattiva sul rumore con isteresi (rumore e segnale divisi
    /// con il metodo di Otsu sugli ultimi 6 secondi), misura di punti, linee e pause con stima continua della velocità (5–60 WPM), che segue
    /// anche la manipolazione a mano.
    /// </summary>
    public sealed class CwDecoder
    {
        public int SampleRate { get; }
        private readonly int _tick;           // campioni per passo di analisi = 5 ms
        private readonly double _tickMs;

        private double _freq, _dphase;
        private int _avgLen;
        private double[] _iBuf = new double[1], _qBuf = new double[1];
        private int _pos;
        private double _iSum, _qSum;
        private int _tickCount;

        private double _noise = 1, _peak = 1;
        private bool _on;
        private double _stateMs;
        private double _dotMs = 60;           // 20 WPM all'inizio
        private int _marks;
        private readonly StringBuilder _sym = new();
        private bool _charDone = true, _wordDone = true;

        /// <summary>Soglia tra rumore e picco (0,25…0,75).</summary>
        public double ThresholdFactor { get; set; } = 0.45;
        /// <summary>Velocità fissa in WPM; 0 = automatica.</summary>
        public int FixedWpm { get; set; }
        /// <summary>Testo decodificato: un carattere, «&lt;SK&gt;», « » tra le parole, «*» per un simbolo sconosciuto.</summary>
        public event Action<string>? Text;
        /// <summary>Livello 0..1 tra rumore e picco.</summary>
        public double Level { get; private set; }
        /// <summary>Rapporto segnale/rumore stimato in dB.</summary>
        public double SnrDb => 20 * Math.Log10(Math.Max(1e-9, _peak) / Math.Max(1e-9, _noise));
        /// <summary>Tono acceso (tasto giù) in questo momento.</summary>
        public bool KeyDown => _on;
        public double Wpm => FixedWpm > 0 ? FixedWpm : 1200.0 / Dot;
        public double FrequencyHz => _freq;
        public double WidthHz => _avgLen > 0 ? (double)SampleRate / _avgLen : 0;

        public CwDecoder(double freqHz, double widthHz, int sampleRate = 8000)
        {
            SampleRate = sampleRate;
            _tick = Math.Max(1, sampleRate / 200);
            _tickMs = 1000.0 * _tick / sampleRate;
            Configure(freqHz, widthHz);
        }

        /// <summary>
        /// Decodificatore senza filtro proprio, alimentato con l'inviluppo già calcolato (uno skimmer che divide
        /// la banda con una FFT): un valore ogni <paramref name="tickMs"/> con <see cref="PushEnvelope"/>.
        /// </summary>
        public CwDecoder(double tickMs)
        {
            SampleRate = 0;
            _tick = 1;
            _tickMs = tickMs;
        }

        /// <summary>Un valore dell'inviluppo (ampiezza del tono) per passo di analisi.</summary>
        public void PushEnvelope(double m) => Step(m);

        public void Configure(double freqHz, double widthHz)
        {
            _freq = Math.Clamp(freqHz, 50, Math.Min(3500, SampleRate * 0.45));
            _dphase = 2 * Math.PI * _freq / SampleRate;
            _rc = Math.Cos(_dphase); _rs = Math.Sin(_dphase);
            int len = Math.Clamp((int)Math.Round(SampleRate / Math.Clamp(widthHz, 25, 400)), 10, 4000);
            if (len != _avgLen)
            {
                _avgLen = len;
                _iBuf = new double[len]; _qBuf = new double[len];
                _pos = 0; _iSum = 0; _qSum = 0;
            }
        }

        /// <summary>Riporta la velocità stimata a 20 WPM e svuota il simbolo in corso.</summary>
        public void Reset()
        {
            _dotMs = 60; _dashMs = 180; _marks = 0; _recentCount = 0; _recentPos = 0; _locked = 0; _anomalyBits = 0; _sym.Clear(); _charDone = _wordDone = true;
            _histCount = 0; _histPos = 0; _on = false; _stateMs = 0; _pendMs = 0;
        }

        public void Process(float[] x, int count)
        {
            for (int n = 0; n < count; n++) Sample(x[n]);
        }

        public void Process(short[] x, int count)
        {
            for (int n = 0; n < count; n++) Sample(x[n] / 32768.0);
        }

        // oscillatore a fasore rotante (niente seno e coseno per campione), rinormalizzato a ogni passo
        private double _oc = 1, _os, _rc = 1, _rs;

        private void Sample(double v)
        {
            double i = v * _oc, q = v * _os;
            double nc = _oc * _rc - _os * _rs;
            _os = _oc * _rs + _os * _rc; _oc = nc;
            _iSum += i - _iBuf[_pos]; _qSum += q - _qBuf[_pos];
            _iBuf[_pos] = i; _qBuf[_pos] = q;
            if (++_pos >= _avgLen) _pos = 0;
            if (++_tickCount >= _tick)
            {
                _tickCount = 0;
                double g = 1.0 / Math.Sqrt(_oc * _oc + _os * _os);
                _oc *= g; _os *= g;
                Step(Math.Sqrt(_iSum * _iSum + _qSum * _qSum) / _avgLen);
            }
        }

        // inviluppo degli ultimi 6 s: due gruppi (rumore e segnale) divisi con il metodo di Otsu, così la soglia
        // regge anche quando il tasto resta giù per gran parte del tempo (linee lente, «0», «J»)
        private readonly double[] _hist = new double[1200];
        private readonly double[] _sorted = new double[1200];
        private int _histCount, _histPos, _sinceSort;

        private void Step(double m)
        {
            _hist[_histPos] = m;
            _histPos = (_histPos + 1) % _hist.Length;
            if (_histCount < _hist.Length) _histCount++;
            if (++_sinceSort >= 10 || _histCount < 50)
            {
                _sinceSort = 0;
                Levels();
            }
            double thr = _noise + (_peak - _noise) * ThresholdFactor;
            bool snrOk = _histCount >= 100 && _peak > _noise * 4;
            Level = Math.Clamp((m - _noise) / Math.Max(1e-9, _peak - _noise), 0, 1);

            bool on = snrOk && (_on ? m > thr * 0.8 : m > thr);
            _stateMs += _tickMs;
            // antirimbalzo: un cambio vale solo se dura almeno un quarto di punto (5–40 ms); così i picchi
            // del rumore non diventano punti e un buco breve dentro una linea non la spezza
            if (on != _on)
            {
                _pendMs += _tickMs;
                double deb = Math.Clamp(0.25 * Dot, 5, 40);
                if (_pendMs >= deb)
                {
                    double prev = _stateMs - _pendMs;
                    if (_on) EndMark(prev);
                    _on = on;
                    _stateMs = _pendMs;
                    _pendMs = 0;
                    if (on) { _charDone = false; _wordDone = false; }
                }
            }
            else _pendMs = 0;
            if (!_on) CheckSpace(_stateMs);
        }

        private double _pendMs;

        /// <summary>Rumore e segnale: mediane dei due gruppi trovati con Otsu sul logaritmo dell'inviluppo.</summary>
        private void Levels()
        {
            int n = _histCount;
            Array.Copy(_hist, _sorted, n);
            Array.Sort(_sorted, 0, n);
            double total = 0;
            for (int i = 0; i < n; i++) total += Math.Log(_sorted[i] + 1e-9);
            double sumLo = 0, best = -1;
            int split = n / 2;
            int minClass = Math.Max(5, n / 50);   // ogni gruppo almeno il 2 %
            for (int k = 1; k < n; k++)
            {
                sumLo += Math.Log(_sorted[k - 1] + 1e-9);
                if (k < minClass || n - k < minClass) continue;
                double mLo = sumLo / k, mHi = (total - sumLo) / (n - k);
                double between = (double)k * (n - k) * (mHi - mLo) * (mHi - mLo);
                if (between > best) { best = between; split = k; }
            }
            _noise = _sorted[split / 2];
            _peak = _sorted[Math.Min(n - 1, split + (n - split) / 2)];
        }

        // durata del punto per le pause: media tra il punto misurato e un terzo della linea misurata
        private double Dot => FixedWpm > 0 ? 1200.0 / FixedWpm : (_dotMs + _dashMs / 3) / 2;
        private double _dashMs = 180;

        private void EndMark(double ms)
        {
            if (ms < 8) return;   // disturbo
            bool dash;
            if (FixedWpm > 0) dash = ms > 2 * 1200.0 / FixedWpm;
            else
            {
                // punto e linea si stimano separatamente: il confine è a metà strada
                dash = ms > (_dotMs + _dashMs) / 2;
                _marks++;
                double a = _marks < 8 ? 0.5 : 0.25;
                if (dash) _dashMs += (ms - _dashMs) * a;
                else if (ms < 0.6 * _dotMs) _dotMs += (ms - _dotMs) * 0.6;   // la velocità è salita di colpo
                else _dotMs += (ms - _dotMs) * a;
                _dotMs = Math.Clamp(_dotMs, 20, 240);
                // rapporto linea/punto tra 2,5 e 4 (3 per il codice standard; la mano lo allarga o lo stringe)
                _dashMs = Math.Clamp(_dashMs, 2.5 * _dotMs, 4 * _dotMs);
                _dotMs = Math.Clamp(_dotMs, _dashMs / 4, _dashMs / 2.5);
                if (Relock(ms, dash)) { dash = ms > (_dotMs + _dashMs) / 2; _locked = 6; }
                else _locked++;
                // segno troppo lungo per una linea: filtro troppo stretto o stazione cambiata
                Anomaly(ms > 1.8 * _dashMs);
            }
            _sym.Append(dash ? '-' : '.');
            if (_sym.Length > 8) { _sym.Clear(); Emit("*"); }
        }

        public static bool UnknownIsAnomaly = false;
        private int _locked;
        private int _anomalyBits, _anomalyN;
        /// <summary>La velocità è agganciata (almeno 12 segni coerenti): il filtro si può stringere.</summary>
        public bool SpeedLocked => FixedWpm > 0 || _locked >= 12;

        /// <summary>Tre segni anomali sugli ultimi dieci: si torna al filtro largo e la velocità si riaggancia.</summary>
        private void Anomaly(bool bad)
        {
            _anomalyBits = ((_anomalyBits << 1) | (bad ? 1 : 0)) & 0x3FF;
            if (_anomalyN < 10) _anomalyN++;
            int count = System.Numerics.BitOperations.PopCount((uint)_anomalyBits);
            if (count >= 3) { _locked = 0; _anomalyBits = 0; _recentCount = 0; _recentPos = 0; }
        }

        // ultime durate dei segni e come sono state classificate
        private readonly double[] _recent = new double[10];
        private readonly bool[] _recentDash = new bool[10];
        private int _recentCount, _recentPos;

        /// <summary>
        /// Riaggancio della velocità: se gli ultimi 10 segni sono stati presi tutti per punti (o tutti per linee)
        /// ma hanno durate molto diverse, le stime sono sbagliate (partenza a velocità lontana dai 20 WPM o
        /// cambio brusco di stazione): punti e linee si ricalcolano dividendo le durate nel punto di salto più grande.
        /// </summary>
        private bool Relock(double ms, bool dash)
        {
            _recent[_recentPos] = ms; _recentDash[_recentPos] = dash;
            _recentPos = (_recentPos + 1) % _recent.Length;
            if (_recentCount < _recent.Length) { _recentCount++; if (_recentCount < 6) return false; }
            int n = _recentCount;
            bool allSame = true;
            for (int i = 1; i < n; i++) if (_recentDash[i] != _recentDash[0]) { allSame = false; break; }
            if (!allSame) return false;
            var d = new double[n];
            Array.Copy(_recent, d, n);
            Array.Sort(d);
            if (d[n - 1] < 2.2 * d[0]) return false;
            int split = 1; double bestRatio = 0;
            for (int i = 1; i < n; i++)
            {
                double r = d[i] / d[i - 1];
                if (r > bestRatio) { bestRatio = r; split = i; }
            }
            if (bestRatio < 1.6) return false;
            double lo = d[(split - 1) / 2], hi = d[split + (n - split - 1) / 2];
            if (hi / lo < 2 || hi / lo > 5) return false;
            _dotMs = Math.Clamp(lo, 20, 240);
            _dashMs = Math.Clamp(hi, 2.5 * _dotMs, 4 * _dotMs);
            _recentCount = 0; _recentPos = 0;
            return true;
        }

        private void CheckSpace(double ms)
        {
            double dot = Dot;
            // confini a metà strada: 2 punti tra elemento (1) e carattere (3), 5 tra carattere (3) e parola (7)
            if (!_charDone && ms > 2.0 * dot)
            {
                _charDone = true;
                if (_sym.Length > 0)
                {
                    bool known = MorseCode.Decode.TryGetValue(_sym.ToString(), out var c);
                    if (!known && FixedWpm == 0 && UnknownIsAnomaly) Anomaly(true);
                    Emit(known ? c! : "*");
                    _sym.Clear();
                }
            }
            if (!_wordDone && ms > 5.0 * dot)
            {
                _wordDone = true;
                Emit(" ");
            }
        }

        private void Emit(string s) => Text?.Invoke(s);
    }
}
