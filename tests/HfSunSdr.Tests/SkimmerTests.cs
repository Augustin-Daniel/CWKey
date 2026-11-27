using System;
using System.Linq;
using HfSunSdr.Dsp;
using HfSunSdr.Morse;
using Xunit;
using Xunit.Abstractions;

namespace HfSunSdr.Tests
{
    public class SkimmerTests
    {
        private readonly ITestOutputHelper _out;
        public SkimmerTests(ITestOutputHelper o) { _out = o; }

        [Fact]
        public void Fft_matches_a_tone()
        {
            var f = new Fft(64);
            var re = new float[64]; var im = new float[64];
            for (int i = 0; i < 64; i++) { re[i] = (float)Math.Cos(2 * Math.PI * 5 * i / 64); im[i] = (float)Math.Sin(2 * Math.PI * 5 * i / 64); }
            f.Forward(re, im);
            Assert.InRange(re[5], 63.9f, 64.1f);
            Assert.InRange(Math.Abs(re[6]) + Math.Abs(im[6]), 0, 0.01f);
        }

        [Fact]
        public void Decodes_many_stations_at_once()
        {
            const int rate = 48000;
            const double seconds = 22;
            var iq = new float[(int)(rate * seconds) * 2];
            var stations = new (double off, double wpm, string text)[]
            {
                (-15000, 18, "CQ DE IK0ABC IK0ABC K"),
                (-9100, 25, "CQ TEST DL1XYZ DL1XYZ"),
                (-3400, 32, "TEST OH2BH OH2BH"),
                (1210, 14, "CQ CQ DE I0JX K"),
                (6000, 22, "UA3AAA 5NN 001"),
                (6130, 28, "CQ DE EA4ZZ EA4ZZ K"),   // a 130 Hz dalla precedente
                (12345, 40, "CQ TEST F5XX F5XX"),
                (19000, 20, "QRL? DE G4AAA"),
            };
            int seed = 1;
            foreach (var s in stations)
                new MorseSynth { SampleRate = rate, Wpm = s.wpm, Amplitude = 0.1, Seed = seed++, LeadInMs = 300 }
                    .AddToIq(iq, "VVV " + s.text + " " + s.text, s.off, 200 * seed);
            MorseSynth.AddNoise(iq, rate, 0.1, 10);

            var sk = new Skimmer(rate) { CenterHz = 7_020_000 };
            var sw = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < iq.Length / 2; i += 960) sk.Process(iq.AsSpan(2 * i, 2 * Math.Min(960, iq.Length / 2 - i)), Math.Min(960, iq.Length / 2 - i));
            sw.Stop();
            _out.WriteLine($"{seconds} s di IQ a 48 kHz in {sw.ElapsedMilliseconds} ms, FFT {sk.FftSize}, righe {sk.BinHz:0.0} Hz, canali {sk.ChannelCount}");
            var chans = sk.Channels;
            foreach (var c in chans.Where(c => c.CharCount > 3)) _out.WriteLine($"{c.FrequencyHz,10} {c.OffsetHz,8:0} {c.Wpm,4:0} WPM  {c.Text}");
            foreach (var s in stations)
            {
                string call = s.text.Split(' ').First(w => w.Any(char.IsDigit));
                var best = chans.OrderBy(c => Math.Abs(c.OffsetHz - s.off)).First();
                Assert.True(Math.Abs(best.OffsetHz - s.off) < 60, $"nessun canale vicino a {s.off}");
                Assert.True(chans.Any(c => Math.Abs(c.OffsetHz - s.off) < 60 && c.Text.Contains(call)), $"{call} non decodificato a {s.off}: «{best.Text}»");
            }
        }
    }
}
