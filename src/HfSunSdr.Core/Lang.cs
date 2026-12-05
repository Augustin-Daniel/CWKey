// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;

namespace HfSunSdr
{
    /// <summary>
    /// Lingua dell'interfaccia: italiano, inglese o spagnolo. Si sceglie in ⚙, con l'installer di Windows (file «language.ini»
    /// accanto al programma) o, se nessuno dei due la indica, dalla lingua del sistema.
    /// </summary>
    public static class Lang
    {
        /// <summary>Codice della lingua: «it», «en» o «es».</summary>
        public static string Code { get; set; } = "it";
        public static bool English { get => Code == "en"; set => Code = value ? "en" : "it"; }
        public static bool Spanish => Code == "es";

        /// <summary>Il testo nella lingua scelta (spagnolo: se manca, inglese).</summary>
        public static string T(string it, string en, string? es = null) => Code switch { "en" => en, "es" => es ?? en, _ => it };

        private static bool Known(string c) => c is "it" or "en" or "es";

        /// <summary>Imposta la lingua: «it», «en», «es» o vuoto (installer, poi sistema).</summary>
        public static void Init(string? setting)
        {
            string code = (setting ?? "").Trim().ToLowerInvariant();
            if (!Known(code)) code = FromInstaller() ?? FromSystem();
            Code = Known(code) ? code : "en";
        }

        /// <summary>language.ini scritto dall'installer accanto all'eseguibile: una riga «it», «en» o «es» (anche «language=en»).</summary>
        public static string? FromInstaller()
        {
            try
            {
                string f = Path.Combine(AppContext.BaseDirectory, "language.ini");
                if (!File.Exists(f)) return null;
                foreach (var raw in File.ReadAllLines(f))
                {
                    string l = raw.Trim().ToLowerInvariant();
                    int eq = l.IndexOf('=');
                    if (eq >= 0) l = l[(eq + 1)..].Trim();
                    if (Known(l)) return l;
                }
            }
            catch { }
            return null;
        }

        [DllImport("kernel32.dll")]
        private static extern ushort GetUserDefaultUILanguage();

        /// <summary>Lingua del sistema: italiano o spagnolo se è quella, altrimenti inglese.</summary>
        public static string FromSystem()
        {
            try
            {
                if (OperatingSystem.IsWindows()) return (GetUserDefaultUILanguage() & 0x3FF) switch { 0x10 => "it", 0x0A => "es", _ => "en" };
                string env = Environment.GetEnvironmentVariable("LC_ALL") ?? Environment.GetEnvironmentVariable("LC_MESSAGES") ?? Environment.GetEnvironmentVariable("LANG") ?? "";
                if (env.Length >= 2 && !env.StartsWith("C", StringComparison.Ordinal) && !env.StartsWith("POSIX", StringComparison.Ordinal))
                    return Pick(env);
                if (OperatingSystem.IsMacOS())
                {
                    var p = Process.Start(new ProcessStartInfo("defaults", "read -g AppleLocale") { RedirectStandardOutput = true, UseShellExecute = false });
                    string o = p?.StandardOutput.ReadToEnd() ?? "";
                    p?.WaitForExit(2000);
                    if (o.Trim().Length >= 2) return Pick(o.Trim());
                }
            }
            catch { }
            return "it";
        }

        private static string Pick(string locale) =>
            locale.StartsWith("it", StringComparison.OrdinalIgnoreCase) ? "it" : locale.StartsWith("es", StringComparison.OrdinalIgnoreCase) ? "es" : "en";
    }
}
