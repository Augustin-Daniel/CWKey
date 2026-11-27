// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: AGPL-3.0-or-later

using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace HfSunSdr.Morse
{
    /// <summary>Riconosce i nominativi nel testo decodificato (per l'elenco dello skimmer e gli spot).</summary>
    public static class Callsign
    {
        // prefisso (1-3 caratteri con almeno una lettera), una cifra, suffisso di 1-4 lettere; /P /M /QRP ammessi
        private static readonly Regex Rx = new(@"\b(?:[A-Z0-9]{1,3}/)?([A-Z]{1,2}|[0-9][A-Z]{1,2}|[A-Z][0-9])[0-9][A-Z]{1,4}(?:/[A-Z0-9]{1,3})?\b", RegexOptions.Compiled);
        private static readonly HashSet<string> NotCalls = new() { "5NN", "599", "73", "88", "TU", "CQ", "DE", "QRZ", "TEST" };

        /// <summary>Il nominativo più probabile: preferisce quello dopo «DE» o ripetuto più volte; null se nessuno.</summary>
        public static string? Find(string text)
        {
            if (string.IsNullOrEmpty(text)) return null;
            var counts = new Dictionary<string, int>();
            string? afterDe = null;
            foreach (Match m in Rx.Matches(text))
            {
                string c = m.Value;
                if (NotCalls.Contains(c) || c.Length < 3) continue;
                // l'ultima parola può essere ancora in arrivo (EA4Z… di EA4ZZ): conta solo se l'ha già vista intera
                if (m.Index + m.Length == text.Length && counts.Count > 0 && !counts.ContainsKey(c)) continue;
                counts[c] = counts.TryGetValue(c, out int k) ? k + 1 : 1;
                int i = m.Index;
                if (i >= 3 && text.Substring(i - 3, 3) == "DE ") afterDe = c;
            }
            string? best = null; int bestN = 0;
            foreach (var kv in counts)
            {
                int score = kv.Value * 2 + (kv.Key == afterDe ? 3 : 0);
                if (score > bestN) { bestN = score; best = kv.Key; }
            }
            // un nominativo visto una volta sola e non dopo DE può essere un errore di decodifica
            return best != null && (counts[best] >= 2 || best == afterDe) ? best : null;
        }
    }
}
