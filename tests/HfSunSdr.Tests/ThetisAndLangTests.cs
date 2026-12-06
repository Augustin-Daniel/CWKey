using System;
using HfSunSdr.Settings;
using HfSunSdr.Tci;
using Xunit;

namespace HfSunSdr.Tests
{
    /// <summary>Lingua romena e server TCI diversi da ExpertSDR3 (Thetis per Hermes Lite 2, ANAN, Red Pitaya).</summary>
    [Collection("Lang")]
    public class ThetisAndLangTests
    {
        [Fact]
        public void Romanian_text_is_chosen_and_falls_back_to_english()
        {
            string old = Lang.Code;
            try
            {
                Lang.Init("ro");
                Assert.True(Lang.Romanian);
                Assert.False(Lang.English);
                Assert.Equal("Setări", Lang.T("Impostazioni", "Settings", "Setări"));
                Assert.Equal("Settings", Lang.T("Impostazioni", "Settings"));
                Lang.Init("en");
                Assert.Equal("Settings", Lang.T("Impostazioni", "Settings", "Setări"));
                Lang.Init("it");
                Assert.Equal("Impostazioni", Lang.T("Impostazioni", "Settings", "Setări"));
            }
            finally { Lang.Code = old; }
        }

        [Theory]
        [InlineData("ro_RO.UTF-8", "ro")]
        [InlineData("it_IT", "it")]
        [InlineData("en-US", "en")]
        [InlineData("de_DE", "en")]
        public void Locale_maps_to_a_known_language(string locale, string code)
        {
            Assert.Equal(code, Lang.FromLocale(locale));
        }

        [Fact]
        public void Radio_kind_and_default_port_come_from_the_settings()
        {
            Assert.Equal(RadioKind.SunSdr, new AppSettings().Kind);
            Assert.Equal(RadioKind.Thetis, new AppSettings { Radio = "thetis" }.Kind);
            Assert.Equal(RadioKind.OtherTci, new AppSettings { Radio = "tci" }.Kind);
            Assert.Equal(RadioKind.Flex, new AppSettings { Radio = "flex" }.Kind);
            Assert.Equal(40001, AppSettings.DefaultTciPort(RadioKind.SunSdr));
            Assert.Equal(50001, AppSettings.DefaultTciPort(RadioKind.Thetis));
        }

        [Fact]
        public void Iq_without_dds_uses_the_vfo_as_centre()
        {
            var c = new TciClient("127.0.0.1", 50001);
            c.OnText("vfo:0,0,14025000;modulation:0,cw;");
            long centre = 0;
            c.IqData += (_, _, _, ctr) => centre = ctr;
            var block = TciClient.BuildIqBlock(0, 48000, new float[256]);
            c.OnBinary(block, block.Length);
            Assert.Equal(14025000, centre);

            c.OnText("dds:0,14030000;");
            c.OnBinary(block, block.Length);
            Assert.Equal(14030000, centre);
        }

        [Fact]
        public void Int16_stereo_audio_is_read_as_mono()
        {
            var c = new TciClient("127.0.0.1", 50001);
            float first = 0; int got = 0, rate = 0;
            c.RxAudio += (x, n, r) => { first = x[1]; got = n; rate = r; };
            int frames = 100;
            var d = new byte[64 + frames * 2 * 2];
            BitConverter.TryWriteBytes(d.AsSpan(4), 48000u);   // frequenza
            BitConverter.TryWriteBytes(d.AsSpan(8), 0u);       // int16
            BitConverter.TryWriteBytes(d.AsSpan(24), 1u);      // RX_AUDIO_STREAM
            BitConverter.TryWriteBytes(d.AsSpan(28), 2u);      // stereo
            BitConverter.TryWriteBytes(d.AsSpan(64 + 4), (short)16384);   // frame 1, canale sinistro
            c.OnBinary(d, d.Length);
            Assert.Equal(frames, got);
            Assert.Equal(48000, rate);
            Assert.Equal(0.5f, first, 3);
        }
    }
}
