// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace HfSunSdr.Spots
{
    /// <summary>Un pile-up riconosciuto: il DX, da che parte ascolta e chi ha appena collegato.</summary>
    public sealed record PileupInfo(long DxHz, string DxCall, bool Up, int Callers, string LastWorked);

    /// <summary>
    /// Riconosce un pile-up dai segnali dello skimmer: una stazione che dice UP (o DOWN/DWN) oppure fa QSO brevi
    /// (5NN … TU) e, appena sopra (o sotto) di lei, tante stazioni che chiamano. Serve ad accendere da solo il tasto Pile Up.
    /// </summary>
    public static class PileupDetector
    {
        /// <summary>Quante stazioni devono chiamare dalla stessa parte perché sia un pile-up.</summary>
        public const int MinCallers = 3;
        /// <summary>Dove si cercano i chiamanti: da 300 Hz a 15 kHz dal DX.</summary>
        public const long NearHz = 300, FarHz = 15_000;

        private static readonly Regex UpWord = new(@"(?<![A-Z0-9])(UP|U P)(?![A-Z0-9])", RegexOptions.Compiled);
        private static readonly Regex DownWord = new(@"(?<![A-Z0-9])(DOWN|DWN)(?![A-Z0-9])", RegexOptions.Compiled);
        private static readonly Regex Report = new(@"(?<![A-Z0-9])(5NN|599)(?![A-Z0-9])", RegexOptions.Compiled);
        private static readonly Regex Tu = new(@"(?<![A-Z0-9])(TU|TNX)(?![A-Z0-9])", RegexOptions.Compiled);
        private static readonly Regex BeforeUp = new(@"(?<![A-Z0-9/])([A-Z0-9]{1,3}[0-9][A-Z0-9/]{1,6})\s+(UP|DOWN|DWN)(?![A-Z0-9])", RegexOptions.Compiled);
        private static readonly Regex Worked = new(@"(?<![A-Z0-9/])([A-Z0-9]{1,3}[0-9][A-Z0-9/]{1,6})\s+(5NN|599)(?![A-Z0-9])", RegexOptions.Compiled);

        /// <summary>Il pile-up più grosso tra i segnali (frequenza, testo decodificato, nominativo), o null.</summary>
        public static PileupInfo? Detect(IReadOnlyList<(long hz, string text, string? call)> chans)
        {
            PileupInfo? best = null;
            foreach (var c in chans)
            {
                string t = c.text.Length > 120 ? c.text[^120..] : c.text;
                bool up = UpWord.IsMatch(t), down = DownWord.IsMatch(t);
                bool shortQsos = Report.Matches(t).Count >= 2 && Tu.IsMatch(t);
                if (!up && !down && !shortQsos) continue;
                int above = 0, below = 0;
                foreach (var o in chans)
                {
                    long d = o.hz - c.hz;
                    if (d > NearHz && d <= FarHz) above++;
                    else if (-d > NearHz && -d <= FarHz) below++;
                }
                bool isUp = up || (!down && above >= below);
                int callers = isUp ? above : below;
                if (callers < MinCallers) continue;
                // il DX è il nominativo che dice UP (o DOWN); chi è passato è quello prima del 5NN
                string dx = c.call ?? "";
                var bu = BeforeUp.Matches(t);
                if (bu.Count > 0) dx = bu[^1].Groups[1].Value;
                string worked = "";
                var ms = Worked.Matches(t);
                if (ms.Count > 0) worked = ms[^1].Groups[1].Value;
                if (worked == dx) worked = "";
                if (best == null || callers > best.Callers) best = new PileupInfo(c.hz, dx, isUp, callers, worked);
            }
            return best;
        }
    }
}
