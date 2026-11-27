using System;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using HfSunSdr.Dsp;
using HfSunSdr.Settings;
using HfSunSdr.Tci;
using Xunit;
using Xunit.Abstractions;

namespace HfSunSdr.Tests
{
    public class TciTests
    {
        private readonly ITestOutputHelper _out;
        public TciTests(ITestOutputHelper o) { _out = o; }

        [Fact]
        public void Escapes_reserved_characters_as_the_spec_says()
        {
            Assert.Equal("TU~ 5NN* QTH^ ROMA", TciClient.EscapeCw("tu, 5nn; qth: roma"));
            Assert.Equal("CQ |SK| >FAST", TciClient.EscapeCw(" cq |sk| >fast\n"));
        }

        [Fact]
        public void Parses_state_commands()
        {
            var c = new TciClient("127.0.0.1", 40001);
            c.OnText("protocol:ExpertSDR3,2.1;device:SunSDR2DX;vfo:0,0,7025500;vfo:0,1,7030000;vfo:1,0,14000000;modulation:0,CW;trx:0,true;cw_macros_speed:28;rx_sensors:0,-73.5;");
            Assert.Equal("SunSDR2DX", c.Device);
            Assert.Equal(7025500, c.FreqA);
            Assert.Equal(7030000, c.FreqB);
            Assert.Equal("cw", c.Modulation);
            Assert.True(c.IsCw);
            Assert.True(c.Trx);
            Assert.Equal(28, c.CwMacrosSpeed);
            Assert.Equal(-73.5f, c.RxDbm);
            c.OnText("modulation:0,cwl;");
            Assert.True(c.IsCwLower);
        }

        [Fact]
        public void Reads_audio_block_header()
        {
            var c = new TciClient("127.0.0.1", 40001);
            float[]? got = null; int rate = 0;
            c.RxAudio += (x, n, r) => { got = x[..n]; rate = r; };
            var samples = new float[] { 0.1f, -0.2f, 0.3f };
            c.OnBinary(TciClient.BuildAudioBlock(0, 12000, samples, channels: 2), 64 + 3 * 2 * 4);
            Assert.Equal(12000, rate);
            Assert.Equal(samples, got);
        }

        [Fact]
        public void Macro_variables_are_expanded()
        {
            var s = new AppSettings { MyCall = "iz0jny", Call = "ik0abc", Rst = "579", Nr = 7, Name = "Ivan" };
            Assert.Equal("IK0ABC DE IZ0JNY 579 007 IVAN", s.Expand("{CALL} de {MYCALL} {RST} {NR} {name}"));
        }

        [Fact]
        public async Task End_to_end_with_simulated_radio()
        {
            int port = 40500 + Random.Shared.Next(400);
            using var sim = new TciSimulator(port) { Text = "CQ DE IK0ABC IK0ABC K", Wpm = 30, SnrDb = 20, PitchHz = 600 };
            sim.Start();
            using var client = new TciClient("127.0.0.1", port);
            var rx = new CwReceiver(600, 100) { AutoTrack = false };
            var text = new StringBuilder();
            var mon = new StringBuilder();
            bool empty = false;
            rx.Decoder.Text += s => { lock (text) text.Append(s); };
            client.RxAudio += (x, n, r) => rx.Process(x, n, r);
            client.CwMonitor += s => { lock (mon) mon.Append(s); };
            client.CwQueueEmpty += () => empty = true;
            client.Start();

            var until = DateTime.UtcNow.AddSeconds(15);
            while (DateTime.UtcNow < until && !Helpers.Normalize(text.ToString()).Contains("IK0ABC IK0ABC K")) await Task.Delay(100);
            _out.WriteLine(text.ToString());
            Assert.Equal("SunSDR2DX", client.Device);
            Assert.Equal(7_025_000, client.FreqA);
            Assert.Contains("IK0ABC IK0ABC K", Helpers.Normalize(text.ToString()));

            Assert.True(await client.SetCwMacrosSpeedAsync(25));
            Assert.True(await client.SendCwAsync("TU, 73"));
            until = DateTime.UtcNow.AddSeconds(5);
            while (DateTime.UtcNow < until && !empty) await Task.Delay(50);
            Assert.True(empty);
            Assert.Equal("TU, 73", mon.ToString());
            Assert.Contains("cw_macros:0,TU~ 73", sim.Received);
            Assert.Contains("audio_start:0", sim.Received);
            Assert.Contains("cw_macros_speed:25", sim.Received);
        }
    }
}
