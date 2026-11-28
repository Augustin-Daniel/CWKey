// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace HfSunSdr.Update
{
    /// <summary>Una versione più nuova pubblicata su GitHub.</summary>
    public sealed record UpdateInfo(Version Version, string Tag, string DownloadUrl, string PageUrl, string FileName);

    /// <summary>
    /// Controllo degli aggiornamenti con l'API delle release di GitHub (repository pubblico, nessun dato inviato
    /// oltre alla richiesta): confronta la versione del programma con l'ultima release e sceglie il file per il sistema.
    /// </summary>
    public static class UpdateCheck
    {
        public const string Repo = "IZ0JNY/HF-Sun-SDR";
        public const string LatestApi = "https://api.github.com/repos/" + Repo + "/releases/latest";
        public const string ReleasesPage = "https://github.com/" + Repo + "/releases/latest";

        /// <summary>Versione da un tag come «v0.4.0» o «v0.3.2-beta»; null se non si legge.</summary>
        public static Version? ParseTag(string? tag)
        {
            if (string.IsNullOrWhiteSpace(tag)) return null;
            string s = tag.Trim().TrimStart('v', 'V');
            int dash = s.IndexOfAny(new[] { '-', '+' });
            if (dash >= 0) s = s[..dash];
            return Version.TryParse(s, out var v) ? new Version(v.Major, v.Minor, Math.Max(0, v.Build)) : null;
        }

        /// <summary>Nome del file da scaricare per questo sistema.</summary>
        public static string AssetFor(OSPlatform? os = null, Architecture? arch = null)
        {
            arch ??= RuntimeInformation.OSArchitecture;
            if (os == OSPlatform.Linux || (os == null && OperatingSystem.IsLinux())) return "SunKey-x86_64.AppImage";
            if (os == OSPlatform.OSX || (os == null && OperatingSystem.IsMacOS()))
                return arch == Architecture.Arm64 ? "SunKey-macOS-AppleSilicon.zip" : "SunKey-macOS-Intel.zip";
            return "SunKey.exe";
        }

        /// <summary>Legge la risposta di «releases/latest»: null se non è più nuova di <paramref name="current"/>.</summary>
        public static UpdateInfo? Parse(string json, Version current, string asset)
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            if (root.TryGetProperty("draft", out var d) && d.ValueKind == JsonValueKind.True) return null;
            string tag = root.TryGetProperty("tag_name", out var t) ? t.GetString() ?? "" : "";
            var v = ParseTag(tag);
            var cur = new Version(current.Major, current.Minor, Math.Max(0, current.Build));
            if (v == null || v <= cur) return null;
            string page = root.TryGetProperty("html_url", out var h) ? h.GetString() ?? ReleasesPage : ReleasesPage;
            string url = page, file = "";
            if (root.TryGetProperty("assets", out var assets) && assets.ValueKind == JsonValueKind.Array)
                foreach (var a in assets.EnumerateArray())
                    if (a.TryGetProperty("name", out var n) && string.Equals(n.GetString(), asset, StringComparison.OrdinalIgnoreCase)
                        && a.TryGetProperty("browser_download_url", out var u))
                    { url = u.GetString() ?? page; file = asset; break; }
            return new UpdateInfo(v, tag, url, page, file);
        }

        /// <summary>Chiede a GitHub l'ultima release; null se non c'è niente di nuovo o la rete non risponde.</summary>
        public static async Task<UpdateInfo?> CheckAsync(Version current, CancellationToken ct = default)
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
            http.DefaultRequestHeaders.UserAgent.ParseAdd($"SunKey/{current.ToString(3)}");
            http.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
            string json = await http.GetStringAsync(LatestApi, ct);
            return Parse(json, current, AssetFor());
        }
    }
}
