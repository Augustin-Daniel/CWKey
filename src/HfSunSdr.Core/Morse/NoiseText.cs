// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;

namespace HfSunSdr.Morse
{
    /// <summary>
    /// Riconosce il «testo» che il decodificatore tira fuori dal rumore o dai disturbi: righe fatte quasi solo di segni
    /// brevissimi (E I T S A N M), tipo «I EI EEE EE IE EE». Queste righe non si mostrano nello skimmer.
    /// </summary>
    public static class NoiseText
    {
        private const string Short = "EITSANM";

        public static bool IsNoise(string? text)
        {
            if (string.IsNullOrWhiteSpace(text)) return true;
            int chars = 0, shortChars = 0, words = 0;
            bool inWord = false;
            foreach (char ch in text)
            {
                if (char.IsWhiteSpace(ch)) { inWord = false; continue; }
                if (!inWord) { words++; inWord = true; }
                chars++;
                if (Short.IndexOf(char.ToUpperInvariant(ch)) >= 0) shortChars++;
            }
            if (chars < 3) return true;
            double avgWord = (double)chars / Math.Max(1, words);
            return shortChars >= chars * 0.75 && avgWord <= 2.6;
        }
    }
}
