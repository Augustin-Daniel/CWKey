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
    /// Lingua dell'interfaccia: italiano, inglese o romeno. Si sceglie in ⚙, con l'installer di Windows (file «language.ini»
    /// accanto al programma) o, se nessuno dei due la indica, dalla lingua del sistema.
    /// </summary>
    public static class Lang
    {
        /// <summary>Lingue disponibili (codice ISO 639-1).</summary>
        public static readonly string[] Codes = { "it", "en", "ro" };

        /// <summary>Codice della lingua scelta: «it», «en» o «ro».</summary>
        public static string Code { get; set; } = "it";

        public static bool English
        {
            get => Code == "en";
            set => Code = value ? "en" : "it";
        }

        public static bool Romanian
        {
            get => Code == "ro";
            set => Code = value ? "ro" : "it";
        }

        public static bool IsKnown(string? code) => Array.IndexOf(Codes, code) >= 0;

        /// <summary>Il testo nella lingua scelta. Il romeno, se manca, ricade sull'inglese.</summary>
        public static string T(string it, string en, string? ro = null) => Code switch
        {
            "en" => en,
            "ro" => ro ?? en,
            _ => it,
        };

        /// <summary>Imposta la lingua: «it», «en», «ro» o vuoto (installer, poi sistema).</summary>
        public static void Init(string? setting)
        {
            string code = (setting ?? "").Trim().ToLowerInvariant();
            if (!IsKnown(code)) code = FromInstaller() ?? FromSystem();
            Code = code;
        }

        /// <summary>language.ini scritto dall'installer accanto all'eseguibile: una riga «it», «en» o «ro» (anche «language=ro»).</summary>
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
                    if (IsKnown(l)) return l;
                }
            }
            catch { }
            return null;
        }

        [DllImport("kernel32.dll")]
        private static extern ushort GetUserDefaultUILanguage();

        /// <summary>Lingua del sistema: italiano o romeno se il sistema è in quella lingua, altrimenti inglese.</summary>
        public static string FromSystem()
        {
            try
            {
                if (OperatingSystem.IsWindows()) return (GetUserDefaultUILanguage() & 0x3FF) switch { 0x10 => "it", 0x18 => "ro", _ => "en" };
                string env = Environment.GetEnvironmentVariable("LC_ALL") ?? Environment.GetEnvironmentVariable("LC_MESSAGES") ?? Environment.GetEnvironmentVariable("LANG") ?? "";
                if (env.Length >= 2 && !env.StartsWith("C", StringComparison.Ordinal) && !env.StartsWith("POSIX", StringComparison.Ordinal))
                    return FromLocale(env);
                if (OperatingSystem.IsMacOS())
                {
                    var p = Process.Start(new ProcessStartInfo("defaults", "read -g AppleLocale") { RedirectStandardOutput = true, UseShellExecute = false });
                    string o = p?.StandardOutput.ReadToEnd() ?? "";
                    p?.WaitForExit(2000);
                    if (o.Trim().Length >= 2) return FromLocale(o.Trim());
                }
            }
            catch { }
            return "it";
        }

        /// <summary>«it_IT.UTF-8», «ro_RO», «en-US»… → «it», «ro» o «en».</summary>
        public static string FromLocale(string locale)
        {
            string l = locale.Trim().ToLowerInvariant();
            if (l.StartsWith("it", StringComparison.Ordinal)) return "it";
            if (l.StartsWith("ro", StringComparison.Ordinal)) return "ro";
            return "en";
        }
    }
}
