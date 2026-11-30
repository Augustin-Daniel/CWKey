// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

namespace HfSunSdr
{
    /// <summary>
    /// Nome dell'edizione: SunKey (normale) o SunKeyMB1 (per il PC interno dell'Expert Electronics MB1),
    /// scelto alla compilazione con «-p:Edition=MB1». Tutto ciò che porta il nome del programma passa da qui.
    /// </summary>
    public static class Brand
    {
#if MB1
        public const string Name = "SunKeyMB1";
        public const bool IsMB1 = true;
        /// <summary>Le release di SunKeyMB1 hanno tag «mb1-v0.5.6», così non si mescolano a quelle di SunKey.</summary>
        public const string TagPrefix = "mb1-v";
        /// <summary>Impostazioni in %APPDATA%: cartella propria, SunKey e SunKeyMB1 possono stare sullo stesso PC.</summary>
        public const string SettingsFolder = "SunKeyMB1";
#else
        public const string Name = "SunKey";
        public const bool IsMB1 = false;
        public const string TagPrefix = "v";
        public const string SettingsFolder = "HF-Sun-SDR";
#endif
        /// <summary>Cartella in Documenti (registrazioni, log ADIF, MASTER.SCP scaricato).</summary>
        public const string DocsFolder = Name;
        /// <summary>Log ADIF predefinito in Documenti › <see cref="DocsFolder"/>.</summary>
        public const string AdiFile = IsMB1 ? "sunkeymb1.adi" : "sunkey.adi";
    }
}
