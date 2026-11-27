// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: AGPL-3.0-or-later

using System;

namespace HfSunSdr.Dsp
{
    /// <summary>
    /// Catena di ricezione: audio a qualunque frequenza di campionamento → 8 kHz → decodificatore,
    /// spettro per la cascata e, se acceso, aggancio automatico del pitch.
    /// </summary>
    public sealed class CwReceiver
    {
        public const int Rate = 8000;
        private StreamResampler? _rs;
        private readonly PitchTracker _tracker = new();
        private double _pitch;
        private double _width;

        public CwDecoder Decoder { get; }
        public Spectrum Spectrum { get; } = new();
        /// <summary>Riga dello spettro, già calcolata (thread dell'audio).</summary>
        public event Action<float[]>? SpectrumRow;
        /// <summary>Il decodificatore si è spostato su un'altra frequenza audio (aggancio automatico).</summary>
        public event Action<double>? PitchMoved;

        /// <summary>Aggancio automatico: il decodificatore segue il segnale più forte entro ±SearchHz dal pitch.</summary>
        public bool AutoTrack { get; set; } = true;
        /// <summary>Banda del filtro adattata alla velocità (media mobile lunga mezzo punto, da 30 a 200 Hz).</summary>
        public bool AutoWidth { get; set; } = true;
        /// <summary>Banda = WidthFactor × WPM / 1,2 (media mobile di circa 0,4 punti); tarata con «hfsun-cw bench».</summary>
        public static double WidthFactor = 2.5;
        /// <summary>Banda minima finché la velocità non è agganciata.</summary>
        public static double UnlockedWidth = 70;
        public double SearchHz { get => _tracker.SearchHz; set => _tracker.SearchHz = value; }
        /// <summary>Pitch impostato (Hz audio).</summary>
        public double PitchHz => _pitch;
        /// <summary>Frequenza audio su cui lavora il decodificatore (diversa dal pitch con l'aggancio automatico).</summary>
        public double DecodeHz => Decoder.FrequencyHz;

        public CwReceiver(double pitchHz = 600, double widthHz = 100)
        {
            _pitch = pitchHz; _width = widthHz;
            Decoder = new CwDecoder(pitchHz, widthHz, Rate);
            Spectrum.Row += OnRow;
        }

        public void SetPitch(double hz)
        {
            _pitch = Math.Clamp(hz, 200, 1500);
            Decoder.Configure(_pitch, AutoWidth ? Decoder.WidthHz : _width);
        }

        public void SetWidth(double hz)
        {
            _width = Math.Clamp(hz, 25, 400);
            if (!AutoWidth) Decoder.Configure(Decoder.FrequencyHz, _width);
        }

        public void Process(float[] x, int count, int rate)
        {
            float[] y;
            if (rate == Rate) y = count == x.Length ? x : x[..count];
            else
            {
                if (_rs == null || _rs.InRate != rate) _rs = new StreamResampler(rate, Rate);
                y = _rs.Process(x, count);
            }
            Decoder.Process(y, y.Length);
            Spectrum.Process(y, y.Length);
        }

        private void OnRow(float[] row)
        {
            if (AutoWidth)
            {
                // finché la velocità non è agganciata il filtro resta largo, così anche i 50 WPM si separano
                double target = Math.Clamp(WidthFactor * Decoder.Wpm * 1000 / 1200, 30, 200);
                if (!Decoder.SpeedLocked) target = Math.Max(target, UnlockedWidth);
                if (Math.Abs(target - Decoder.WidthHz) / Decoder.WidthHz > 0.15) Decoder.Configure(Decoder.FrequencyHz, target);
            }
            if (AutoTrack)
            {
                double f = _tracker.Update(row, _pitch);
                // si sposta solo se il segnale è ad almeno 10 Hz dalla frequenza attuale (niente saltelli)
                if (!double.IsNaN(f) && Math.Abs(f - Decoder.FrequencyHz) > 10)
                {
                    Decoder.Configure(f, AutoWidth ? Decoder.WidthHz : _width);
                    try { PitchMoved?.Invoke(f); } catch { }
                }
            }
            else _tracker.Update(row, _pitch);
            try { SpectrumRow?.Invoke(row); } catch { }
        }
    }
}
