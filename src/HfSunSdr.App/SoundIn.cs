// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;

namespace HfSunSdr.App
{
    /// <summary>
    /// Audio di ricezione dalla scheda audio USB della radio («USB Audio CODEC» dell'IC-7300), mono 16 bit a 48 kHz.
    /// Windows: winmm (waveIn), nessuna libreria in più. Linux: arecord (ALSA). Per le prove senza radio:
    /// variabile d'ambiente CWKEY_TEST_AUDIO con un file .wav che viene letto in tempo reale, in ciclo.
    /// </summary>
    public sealed class SoundIn : IDisposable
    {
        public const int Rate = 48000;
        private const int Block = 2400;   // 50 ms
        private readonly CancellationTokenSource _cts = new();
        private Thread? _thread;

        /// <summary>Campioni mono −1…1, quanti.</summary>
        public event Action<float[], int>? Samples;
        public event Action<string>? Log;
        /// <summary>Nome della scheda audio aperta.</summary>
        public string DeviceName { get; private set; } = "";
        /// <summary>Parte del nome da cercare fra le schede audio.</summary>
        public string Match { get; init; } = "CODEC";

        public void Start()
        {
            _thread = new Thread(Run) { IsBackground = true, Name = "SoundIn" };
            _thread.Start();
        }

        private void Say(string s) { try { Log?.Invoke(s); } catch { } }

        private void Run()
        {
            var ct = _cts.Token;
            string last = "";
            while (!ct.IsCancellationRequested)
            {
                try
                {
                    string? test = Environment.GetEnvironmentVariable("CWKEY_TEST_AUDIO");
                    if (!string.IsNullOrWhiteSpace(test)) RunWav(test, ct);
                    else if (OperatingSystem.IsWindows()) RunWinMm(ct);
                    else if (OperatingSystem.IsLinux()) RunArecord(ct);
                    else { Say(Lang.T("audio dalla scheda USB della radio non ancora disponibile su questo sistema", "audio from the radio USB sound card not available yet on this system")); return; }
                }
                catch (OperationCanceledException) { break; }
                catch (Exception ex)
                {
                    if (ex.Message != last) { last = ex.Message; Say(ex.Message); }
                }
                DeviceName = "";
                ct.WaitHandle.WaitOne(3000);
            }
        }

        private void Emit(short[] pcm, int n)
        {
            var f = new float[n];
            for (int i = 0; i < n; i++) f[i] = pcm[i] / 32768f;
            try { Samples?.Invoke(f, n); } catch { }
        }

        // ---------------------------------------------------------------- file .wav per le prove

        private void RunWav(string path, CancellationToken ct)
        {
            var (x, rate) = HfSunSdr.Dsp.WavFile.ReadMono(path);
            if (rate != Rate) throw new Exception($"CWKEY_TEST_AUDIO: {rate} Hz, serve {Rate}");
            DeviceName = "test: " + System.IO.Path.GetFileName(path);
            Say(Lang.T($"audio di prova da {DeviceName}", $"test audio from {DeviceName}"));
            var sw = Stopwatch.StartNew();
            long sent = 0;
            int pos = 0;
            while (!ct.IsCancellationRequested)
            {
                long due = sw.ElapsedMilliseconds * Rate / 1000;
                while (sent + Block <= due)
                {
                    var b = new float[Block];
                    for (int i = 0; i < Block; i++) { b[i] = x[pos]; if (++pos >= x.Length) pos = 0; }
                    try { Samples?.Invoke(b, Block); } catch { }
                    sent += Block;
                }
                ct.WaitHandle.WaitOne(20);
            }
        }

        // ---------------------------------------------------------------- Linux: arecord

        private void RunArecord(CancellationToken ct)
        {
            string dev = Environment.GetEnvironmentVariable("CWKEY_ALSA_DEVICE") ?? "plughw:CARD=CODEC,DEV=0";
            var psi = new ProcessStartInfo("arecord", $"-q -D {dev} -f S16_LE -r {Rate} -c 1 -t raw") { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
            using var p = Process.Start(psi) ?? throw new Exception("arecord non parte");
            DeviceName = dev;
            Say(Lang.T($"audio della radio da {dev}", $"radio audio from {dev}"));
            var s = p.StandardOutput.BaseStream;
            var buf = new byte[Block * 2];
            var pcm = new short[Block];
            int have = 0;
            using var reg = ct.Register(() => { try { p.Kill(); } catch { } });
            while (!ct.IsCancellationRequested)
            {
                int n = s.Read(buf, have, buf.Length - have);
                if (n <= 0) break;
                have += n;
                if (have < buf.Length) continue;
                Buffer.BlockCopy(buf, 0, pcm, 0, buf.Length);
                Emit(pcm, Block);
                have = 0;
            }
            string err = "";
            try { err = p.StandardError.ReadToEnd().Trim(); } catch { }
            throw new Exception(Lang.T($"scheda audio {dev} non disponibile {err}", $"sound card {dev} not available {err}").Trim());
        }

        // ---------------------------------------------------------------- Windows: winmm waveIn

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct WaveInCaps
        {
            public ushort wMid, wPid;
            public uint vDriverVersion;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string szPname;
            public uint dwFormats;
            public ushort wChannels, wReserved1;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct WaveFormatEx
        {
            public ushort wFormatTag, nChannels;
            public uint nSamplesPerSec, nAvgBytesPerSec;
            public ushort nBlockAlign, wBitsPerSample, cbSize;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct WaveHdr
        {
            public IntPtr lpData;
            public uint dwBufferLength, dwBytesRecorded;
            public IntPtr dwUser;
            public uint dwFlags, dwLoops;
            public IntPtr lpNext, reserved;
        }

        [DllImport("winmm.dll")] private static extern uint waveInGetNumDevs();
        [DllImport("winmm.dll", CharSet = CharSet.Unicode)] private static extern int waveInGetDevCapsW(IntPtr id, out WaveInCaps caps, uint size);
        [DllImport("winmm.dll")] private static extern int waveInOpen(out IntPtr h, uint id, ref WaveFormatEx fmt, IntPtr cb, IntPtr inst, uint flags);
        [DllImport("winmm.dll")] private static extern int waveInPrepareHeader(IntPtr h, IntPtr hdr, uint size);
        [DllImport("winmm.dll")] private static extern int waveInUnprepareHeader(IntPtr h, IntPtr hdr, uint size);
        [DllImport("winmm.dll")] private static extern int waveInAddBuffer(IntPtr h, IntPtr hdr, uint size);
        [DllImport("winmm.dll")] private static extern int waveInStart(IntPtr h);
        [DllImport("winmm.dll")] private static extern int waveInReset(IntPtr h);
        [DllImport("winmm.dll")] private static extern int waveInClose(IntPtr h);

        private const uint CallbackEvent = 0x00050000, WhdrDone = 1;

        /// <summary>Schede audio di registrazione di Windows (numero e nome).</summary>
        public static List<(uint id, string name)> WindowsDevices()
        {
            var l = new List<(uint, string)>();
            if (!OperatingSystem.IsWindows()) return l;
            uint n = waveInGetNumDevs();
            for (uint i = 0; i < n; i++)
                if (waveInGetDevCapsW((IntPtr)i, out var c, (uint)Marshal.SizeOf<WaveInCaps>()) == 0) l.Add((i, c.szPname ?? ""));
            return l;
        }

        private void RunWinMm(CancellationToken ct)
        {
            var devs = WindowsDevices();
            int idx = devs.FindIndex(d => d.name.Contains(Match, StringComparison.OrdinalIgnoreCase));
            if (idx < 0)
                throw new Exception(Lang.T($"scheda audio «USB Audio CODEC» della radio non trovata (schede: {string.Join(", ", devs.ConvertAll(d => d.name))})", $"radio \"USB Audio CODEC\" sound card not found (cards: {string.Join(", ", devs.ConvertAll(d => d.name))})"));
            var (id, name) = devs[idx];
            var fmt = new WaveFormatEx { wFormatTag = 1, nChannels = 1, nSamplesPerSec = Rate, wBitsPerSample = 16, nBlockAlign = 2, nAvgBytesPerSec = Rate * 2, cbSize = 0 };
            using var ev = new AutoResetEvent(false);
            int r = waveInOpen(out IntPtr h, id, ref fmt, ev.SafeWaitHandle.DangerousGetHandle(), IntPtr.Zero, CallbackEvent);
            if (r != 0) throw new Exception(Lang.T($"non riesco ad aprire la scheda audio «{name}» (errore {r})", $"cannot open the sound card \"{name}\" (error {r})"));
            const int NBuf = 8;
            uint hsz = (uint)Marshal.SizeOf<WaveHdr>();
            var hdrs = new IntPtr[NBuf];
            var data = new IntPtr[NBuf];
            try
            {
                for (int i = 0; i < NBuf; i++)
                {
                    data[i] = Marshal.AllocHGlobal(Block * 2);
                    hdrs[i] = Marshal.AllocHGlobal((int)hsz);
                    Marshal.StructureToPtr(new WaveHdr { lpData = data[i], dwBufferLength = Block * 2 }, hdrs[i], false);
                    waveInPrepareHeader(h, hdrs[i], hsz);
                    waveInAddBuffer(h, hdrs[i], hsz);
                }
                if (waveInStart(h) != 0) throw new Exception(Lang.T($"la scheda audio «{name}» non parte", $"the sound card \"{name}\" does not start"));
                DeviceName = name;
                Say(Lang.T($"audio della radio da «{name}» (48 kHz)", $"radio audio from \"{name}\" (48 kHz)"));
                var pcm = new short[Block];
                int next = 0;
                var lastData = DateTime.UtcNow;
                while (!ct.IsCancellationRequested)
                {
                    ev.WaitOne(200);
                    while (true)
                    {
                        var hd = Marshal.PtrToStructure<WaveHdr>(hdrs[next]);
                        if ((hd.dwFlags & WhdrDone) == 0) break;
                        int n = (int)hd.dwBytesRecorded / 2;
                        if (n > 0) { Marshal.Copy(data[next], pcm, 0, n); Emit(pcm, n); lastData = DateTime.UtcNow; }
                        waveInUnprepareHeader(h, hdrs[next], hsz);
                        Marshal.StructureToPtr(new WaveHdr { lpData = data[next], dwBufferLength = Block * 2 }, hdrs[next], false);
                        waveInPrepareHeader(h, hdrs[next], hsz);
                        waveInAddBuffer(h, hdrs[next], hsz);
                        next = (next + 1) % NBuf;
                    }
                    if ((DateTime.UtcNow - lastData).TotalSeconds > 5) throw new Exception(Lang.T($"la scheda audio «{name}» non manda più audio", $"the sound card \"{name}\" stopped sending audio"));
                }
            }
            finally
            {
                waveInReset(h);
                for (int i = 0; i < NBuf; i++) if (hdrs[i] != IntPtr.Zero) waveInUnprepareHeader(h, hdrs[i], hsz);
                waveInClose(h);
                for (int i = 0; i < NBuf; i++) { if (hdrs[i] != IntPtr.Zero) Marshal.FreeHGlobal(hdrs[i]); if (data[i] != IntPtr.Zero) Marshal.FreeHGlobal(data[i]); }
            }
        }

        public void Dispose()
        {
            _cts.Cancel();
            try { _thread?.Join(1500); } catch { }
        }
    }
}
