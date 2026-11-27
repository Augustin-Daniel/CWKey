// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// Tavolozza e adattamento al rumore derivati da IP-TRX-CTRL (UI/Waterfall.cs), Copyright (C) 2026 Costantino Cerrotta IC8TEM
// SPDX-License-Identifier: AGPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using HfSunSdr.Dsp;

namespace HfSunSdr.App
{
    /// <summary>
    /// Cascata orizzontale dell'audio: il tempo scorre da sinistra a destra (il presente a destra), la frequenza
    /// è in verticale. La fascia del segnale decodificato è evidenziata e sotto la cascata compaiono le lettere
    /// decodificate, allineate ai segni che le hanno prodotte. Un clic su una traccia sposta lì il decodificatore.
    /// </summary>
    public sealed class HWaterfall : Control
    {
        public const double MinHz = 200, MaxHz = 1400;
        private const int Cap = 1000;              // colonne tenute (circa 21 s)
        private const double LabelH = 20;
        private readonly int _b0 = (int)(MinHz / Spectrum.BinHz), _b1 = (int)(MaxHz / Spectrum.BinHz);
        private int Bins => _b1 - _b0;
        private readonly int[] _pixels;            // colonna per colonna: [col * Bins + bin]
        private readonly double[] _times = new double[Cap];
        private int _head, _count;
        private WriteableBitmap? _bmp;
        private int _bmpCols;
        private readonly int[] _palette = BuildPalette();
        private double _floor = -100;
        private readonly List<(string text, double t)> _chars = new();

        public double PitchHz { get; set; } = 600;
        public double DecodeHz { get; set; } = 600;
        public double Intensity { get; set; } = 50;
        /// <summary>Secondi visibili.</summary>
        public double Seconds { get; set; } = 12;
        public double BitmapOpacity { get; set; } = 1;
        public event Action<double>? FrequencyClicked;

        public HWaterfall()
        {
            _pixels = new int[Cap * Bins];
            Array.Fill(_pixels, _palette[0]);
            ClipToBounds = true;
            Cursor = new Cursor(StandardCursorType.Cross);
        }

        private static int[] BuildPalette()
        {
            // blu notte → verde → giallo, come le cascate dei ricevitori
            var stops = new (double p, byte r, byte g, byte b)[] { (0, 4, 10, 60), (0.4, 10, 40, 140), (0.62, 20, 150, 120), (0.8, 60, 230, 60), (0.93, 230, 240, 70), (1, 255, 255, 255) };
            var pal = new int[256];
            for (int i = 0; i < 256; i++)
            {
                double x = i / 255.0;
                int k = 0;
                while (k < stops.Length - 2 && x > stops[k + 1].p) k++;
                var a = stops[k]; var b = stops[k + 1];
                double t = Math.Clamp((x - a.p) / (b.p - a.p), 0, 1);
                byte r = (byte)(a.r + (b.r - a.r) * t), g = (byte)(a.g + (b.g - a.g) * t), bl = (byte)(a.b + (b.b - a.b) * t);
                pal[i] = unchecked((int)0xFF000000) | (r << 16) | (g << 8) | bl;
            }
            return pal;
        }

        /// <summary>Aggiunge una riga dello spettro con il suo istante (thread dell'interfaccia).</summary>
        public void Add(float[] row, double seconds)
        {
            var seg = new float[Bins];
            Array.Copy(row, _b0, seg, 0, Bins);
            var copy = (float[])seg.Clone();
            Array.Sort(copy);
            _floor = _count == 0 ? copy[copy.Length / 2] : _floor + (copy[copy.Length / 2] - _floor) * 0.02;
            double offset = 12 - Intensity * 0.24;
            int col = _head * Bins;
            for (int k = 0; k < Bins; k++)
            {
                double v = (seg[k] - _floor - offset) / 30.0;
                _pixels[col + k] = _palette[(int)Math.Clamp(v * 255, 0, 255)];
            }
            _times[_head] = seconds;
            _head = (_head + 1) % Cap;
            if (_count < Cap) _count++;
        }

        /// <summary>Lettere decodificate con il loro istante (secondi di audio).</summary>
        public void AddChars(IEnumerable<DeepCwChar> chars)
        {
            foreach (var c in chars) _chars.Add((c.Text, c.Seconds));
            if (_chars.Count > 400) _chars.RemoveRange(0, _chars.Count - 300);
        }

        public void ClearChars() => _chars.Clear();

        private double Y(double hz, double h) => (MaxHz - hz) / (MaxHz - MinHz) * h;

        public override void Render(DrawingContext ctx)
        {
            double w = Bounds.Width, h = Bounds.Height - LabelH;
            if (w < 20 || h < 10) return;
            ctx.FillRectangle(new SolidColorBrush(Color.FromArgb((byte)(200 * BitmapOpacity), 2, 6, 30)), new Rect(0, 0, w, h));
            if (_count == 0) return;
            double now = _times[(_head - 1 + Cap) % Cap];
            double dt = _count > 1 ? Math.Max(0.005, (now - _times[(_head - _count + Cap) % Cap]) / (_count - 1)) : 0.0214;
            int cols = (int)Math.Min(_count, Math.Ceiling(Seconds / dt));
            if (_bmp == null || _bmpCols != cols)
            {
                _bmp?.Dispose();
                _bmp = new WriteableBitmap(new PixelSize(cols, Bins), new Vector(96, 96), PixelFormat.Bgra8888, AlphaFormat.Premul);
                _bmpCols = cols;
            }
            using (var fb = _bmp.Lock())
            {
                // riga y del bitmap = frequenza (alta in alto), colonna x = tempo (presente a destra)
                var line = new int[cols];
                for (int y = 0; y < Bins; y++)
                {
                    int k = Bins - 1 - y;
                    for (int x = 0; x < cols; x++)
                    {
                        int c = (_head - cols + x + Cap) % Cap;
                        line[x] = _pixels[c * Bins + k];
                    }
                    Marshal.Copy(line, 0, fb.Address + y * fb.RowBytes, cols);
                }
            }
            double span = cols * dt;
            double wImg = Math.Min(w, w * span / Seconds);   // all'avvio la cascata riempie la finestra da destra
            using (ctx.PushOpacity(BitmapOpacity))
                ctx.DrawImage(_bmp, new Rect(0, 0, cols, Bins), new Rect(w - wImg, 0, wImg, h));
            // fascia del decodificatore (±18 Hz, quanto guarda DeepCW) e segno del pitch della radio
            double yd = Y(DecodeHz, h), band = Math.Max(3, 36 / (MaxHz - MinHz) * h);
            ctx.FillRectangle(new SolidColorBrush(Color.FromArgb(60, 120, 170, 255)), new Rect(0, yd - band / 2, w, band));
            var green = new Pen(new SolidColorBrush(Color.FromArgb(230, 60, 210, 100)), 2);
            double yp = Y(PitchHz, h);
            ctx.DrawLine(green, new Point(0, yp), new Point(7, yp));
            ctx.DrawLine(green, new Point(w - 7, yp), new Point(w, yp));
            var tf = new Typeface("Consolas, Menlo, DejaVu Sans Mono, monospace");
            var mut = new SolidColorBrush(Color.FromArgb(140, 255, 255, 255));
            foreach (int f in new[] { 400, 600, 800, 1000, 1200 })
            {
                var ft = new FormattedText(f.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture, FlowDirection.LeftToRight, tf, 9, mut);
                ctx.DrawText(ft, new Point(2, Y(f, h) - ft.Height / 2));
            }
            // lettere sotto la cascata, alla loro posizione nel tempo
            ctx.FillRectangle(new SolidColorBrush(Color.FromArgb((byte)(220 * BitmapOpacity), 12, 16, 24)), new Rect(0, h, w, LabelH));
            var white = Brushes.White;
            double t0 = now - Seconds;
            foreach (var (text, t) in _chars)
            {
                if (t < t0) continue;
                double x = (t - t0) / Seconds * w;
                var ft = new FormattedText(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(tf.FontFamily, FontStyle.Normal, FontWeight.Bold), 14, white);
                ctx.DrawText(ft, new Point(Math.Clamp(x - ft.Width / 2, 0, w - ft.Width), h + (LabelH - ft.Height) / 2));
            }
        }

        protected override void OnPointerPressed(PointerPressedEventArgs e)
        {
            base.OnPointerPressed(e);
            double h = Bounds.Height - LabelH;
            double y = e.GetPosition(this).Y;
            if (y > h) return;
            double hz = MaxHz - y / h * (MaxHz - MinHz);
            FrequencyClicked?.Invoke(Math.Round(hz));
        }
    }
}
