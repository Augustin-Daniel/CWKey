// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// Tavolozza e adattamento al rumore derivati da IP-TRX-CTRL (UI/Waterfall.cs), Copyright (C) 2026 Costantino Cerrotta IC8TEM
// SPDX-License-Identifier: AGPL-3.0-or-later

using System;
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
    /// Cascata compatta dell'audio: frequenza in orizzontale (da MinHz a MaxHz), tempo che scende.
    /// Segna il pitch (verde) e la frequenza su cui lavora il decodificatore (giallo); un clic sposta il pitch.
    /// </summary>
    public sealed class MiniWaterfall : Control
    {
        public const double MinHz = 150, MaxHz = 1500;
        private const int Rows = 80;
        private readonly int _b0 = (int)(MinHz / Spectrum.BinHz), _b1 = (int)(MaxHz / Spectrum.BinHz);
        private int Cols => _b1 - _b0;
        private readonly int[] _pixels;
        private int _head;
        private WriteableBitmap? _bmp;
        private readonly int[] _palette = BuildPalette();
        private double _floor = -100;

        public double PitchHz { get; set; } = 600;
        public double DecodeHz { get; set; } = 600;
        public double Intensity { get; set; } = 50;
        /// <summary>Opacità dell'immagine della cascata (segue la trasparenza della finestra).</summary>
        public double BitmapOpacity { get; set; } = 1;
        public event Action<double>? FrequencyClicked;

        public MiniWaterfall()
        {
            _pixels = new int[Cols * Rows];
            Array.Fill(_pixels, _palette[0]);
            ClipToBounds = true;
            Cursor = new Cursor(StandardCursorType.Cross);
        }

        private static int[] BuildPalette()
        {
            var stops = new (double p, byte r, byte g, byte b)[] { (0, 6, 20, 34), (0.45, 18, 92, 110), (0.7, 70, 190, 210), (0.88, 142, 235, 245), (1, 255, 255, 255) };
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

        /// <summary>Aggiunge una riga dello spettro (thread dell'interfaccia).</summary>
        public void Add(float[] row)
        {
            var seg = new float[Cols];
            Array.Copy(row, _b0, seg, 0, Cols);
            var copy = (float[])seg.Clone();
            Array.Sort(copy);
            _floor += (copy[copy.Length / 2] - _floor) * 0.02;
            double offset = 12 - Intensity * 0.24;
            int line = _head * Cols;
            for (int x = 0; x < Cols; x++)
            {
                double v = (seg[x] - _floor - offset) / 30.0;
                _pixels[line + x] = _palette[(int)Math.Clamp(v * 255, 0, 255)];
            }
            _head = (_head + 1) % Rows;
        }

        private double X(double hz, double w) => (hz - MinHz) / (MaxHz - MinHz) * w;

        public override void Render(DrawingContext ctx)
        {
            double w = Bounds.Width, h = Bounds.Height;
            if (w < 20 || h < 10) return;
            _bmp ??= new WriteableBitmap(new PixelSize(Cols, Rows), new Vector(96, 96), PixelFormat.Bgra8888, AlphaFormat.Premul);
            using (var fb = _bmp.Lock())
            {
                // la riga più nuova in alto
                for (int y = 0; y < Rows; y++)
                {
                    int src = ((_head - 1 - y) % Rows + Rows) % Rows;
                    Marshal.Copy(_pixels, src * Cols, fb.Address + y * fb.RowBytes, Cols);
                }
            }
            using (ctx.PushOpacity(BitmapOpacity))
                ctx.DrawImage(_bmp, new Rect(0, 0, Cols, Rows), new Rect(0, 0, w, h));
            var green = new Pen(new SolidColorBrush(Color.FromArgb(220, 60, 210, 100)), 1.5);
            var yellow = new Pen(new SolidColorBrush(Color.FromArgb(200, 250, 210, 60)), 1, new DashStyle(new double[] { 3, 3 }, 0));
            double xp = X(PitchHz, w), xd = X(DecodeHz, w);
            ctx.DrawLine(green, new Point(xp, 0), new Point(xp, 6));
            ctx.DrawLine(green, new Point(xp, h - 6), new Point(xp, h));
            if (Math.Abs(xd - xp) > 2) ctx.DrawLine(yellow, new Point(xd, 0), new Point(xd, h));
            var tf = new Typeface("Consolas, Menlo, DejaVu Sans Mono, monospace");
            foreach (int f in new[] { 300, 600, 900, 1200 })
            {
                var ft = new FormattedText(f.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture, FlowDirection.LeftToRight, tf, 9, new SolidColorBrush(Color.FromArgb(150, 255, 255, 255)));
                ctx.DrawText(ft, new Point(X(f, w) - ft.Width / 2, h - ft.Height));
            }
        }

        protected override void OnPointerPressed(PointerPressedEventArgs e)
        {
            base.OnPointerPressed(e);
            double hz = MinHz + e.GetPosition(this).X / Bounds.Width * (MaxHz - MinHz);
            FrequencyClicked?.Invoke(Math.Round(hz / 5) * 5);
        }
    }
}
