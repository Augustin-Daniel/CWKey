// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// Derivato da IP-TRX-CTRL (Audio/Cw.cs, Spectrum), Copyright (C) 2026 Costantino Cerrotta IC8TEM
// SPDX-License-Identifier: AGPL-3.0-or-later

using System;

namespace HfSunSdr.Dsp
{
    /// <summary>
    /// Spettro per la cascata a 8 kHz: finestra di Hann di 512 campioni (64 ms) completata con zeri fino a
    /// 1024 punti, una riga ogni 171 campioni (21 ms), da 0 a 2000 Hz in 256 righe da 7,8 Hz.
    /// </summary>
    public sealed class Spectrum
    {
        public const int SampleRate = 8000;
        public const int N = 1024, W = 512, Hop = 171;
        public const double MaxHz = 2000;
        public static readonly int Bins = (int)(MaxHz * N / SampleRate);   // 256
        public static double BinHz => (double)SampleRate / N;
        private readonly double[] _buf = new double[W];
        private int _fill;
        private readonly double[] _win = new double[W];
        private readonly double[] _re = new double[N], _im = new double[N];

        /// <summary>Riga di potenze in dB (Bins valori, da 0 Hz a MaxHz).</summary>
        public event Action<float[]>? Row;

        public Spectrum()
        {
            for (int i = 0; i < W; i++) _win[i] = 0.5 - 0.5 * Math.Cos(2 * Math.PI * i / (W - 1));
        }

        public void Process(float[] x, int count)
        {
            for (int n = 0; n < count; n++)
            {
                _buf[_fill++] = x[n];
                if (_fill == W)
                {
                    Compute();
                    Array.Copy(_buf, Hop, _buf, 0, W - Hop);
                    _fill = W - Hop;
                }
            }
        }

        private void Compute()
        {
            for (int i = 0; i < N; i++) { _re[i] = i < W ? _buf[i] * _win[i] : 0; _im[i] = 0; }
            Fft(_re, _im);
            var row = new float[Bins];
            for (int k = 0; k < Bins; k++)
            {
                double p = _re[k] * _re[k] + _im[k] * _im[k];
                row[k] = (float)(10 * Math.Log10(p + 1e-12));
            }
            Row?.Invoke(row);
        }

        private static void Fft(double[] re, double[] im)
        {
            int n = re.Length;
            for (int i = 1, j = 0; i < n; i++)
            {
                int bit = n >> 1;
                for (; (j & bit) != 0; bit >>= 1) j ^= bit;
                j ^= bit;
                if (i < j) { (re[i], re[j]) = (re[j], re[i]); (im[i], im[j]) = (im[j], im[i]); }
            }
            for (int len = 2; len <= n; len <<= 1)
            {
                double ang = -2 * Math.PI / len;
                double wr = Math.Cos(ang), wi = Math.Sin(ang);
                for (int i = 0; i < n; i += len)
                {
                    double cr = 1, ci = 0;
                    for (int k = 0; k < len / 2; k++)
                    {
                        int a = i + k, b = i + k + len / 2;
                        double tr = re[b] * cr - im[b] * ci, ti = re[b] * ci + im[b] * cr;
                        re[b] = re[a] - tr; im[b] = im[a] - ti;
                        re[a] += tr; im[a] += ti;
                        double nr = cr * wr - ci * wi;
                        ci = cr * wi + ci * wr; cr = nr;
                    }
                }
            }
        }
    }

    /// <summary>
    /// Aggancio automatico del pitch: cerca il segnale più forte attorno al pitch nelle righe dello spettro,
    /// con una media lenta, così il decodificatore resta sul segnale anche se il pitch della radio è diverso.
    /// </summary>
    public sealed class PitchTracker
    {
        private readonly float[] _avg = new float[Spectrum.Bins];
        private int _rows;
        public double SearchHz { get; set; } = 200;

        /// <summary>Aggiunge una riga; restituisce il centro del segnale più forte entro ±SearchHz da <paramref name="centerHz"/>, o NaN.</summary>
        public double Update(float[] row, double centerHz)
        {
            const float a = 0.08f;
            for (int k = 0; k < _avg.Length && k < row.Length; k++)
            {
                float p = (float)Math.Pow(10, row[k] / 10);
                _avg[k] = _rows == 0 ? p : _avg[k] + (p - _avg[k]) * a;
            }
            _rows++;
            if (_rows < 20) return double.NaN;
            double bin = Spectrum.BinHz;
            int lo = Math.Max(2, (int)((centerHz - SearchHz) / bin)), hi = Math.Min(_avg.Length - 3, (int)((centerHz + SearchHz) / bin));
            if (hi <= lo) return double.NaN;
            int best = -1; float bestP = 0;
            for (int k = lo; k <= hi; k++) if (_avg[k] > bestP) { bestP = _avg[k]; best = k; }
            if (best < 0) return double.NaN;
            // il picco deve stare 8 dB sopra la mediana della zona
            var zone = new float[hi - lo + 1];
            Array.Copy(_avg, lo, zone, 0, zone.Length);
            Array.Sort(zone);
            if (bestP < zone[zone.Length / 2] * 6.3f) return double.NaN;
            // interpolazione parabolica sul massimo
            double y0 = Math.Log(_avg[best - 1] + 1e-20), y1 = Math.Log(_avg[best] + 1e-20), y2 = Math.Log(_avg[best + 1] + 1e-20);
            double den = y0 - 2 * y1 + y2;
            double off = Math.Abs(den) < 1e-12 ? 0 : 0.5 * (y0 - y2) / den;
            return (best + Math.Clamp(off, -0.5, 0.5)) * bin;
        }
    }
}
