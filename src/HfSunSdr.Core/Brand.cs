// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

namespace HfSunSdr
{
    /// <summary>Tipo di radio e di programma a cui si collega CWKey.</summary>
    public enum RadioKind
    {
        /// <summary>SunSDR / MB1 con ExpertSDR3 (TCI).</summary>
        SunSdr,
        /// <summary>FlexRadio 6000/8000 con SmartSDR (API di rete).</summary>
        Flex,
        /// <summary>Thetis (TCI): Hermes Lite 2, ANAN, Red Pitaya e le altre radio OpenHPSDR.</summary>
        Thetis,
        /// <summary>Un altro programma con server TCI (deskHPSDR, piHPSDR, Quisk, AetherSDR…).</summary>
        OtherTci,
    }

    /// <summary>
    /// Nome dell'edizione: CWKey (normale, prima si chiamava SunKey) o SunKeyMB1 (per il PC interno dell'Expert Electronics MB1),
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
        public const string AdiFile = "sunkeymb1.adi";
#else
        public const string Name = "CWKey";
        public const bool IsMB1 = false;
        public const string TagPrefix = "v";
        /// <summary>Stessa cartella delle impostazioni di SunKey: chi aggiorna ritrova tutto.</summary>
        public const string SettingsFolder = "HF-Sun-SDR";
        public const string AdiFile = "cwkey.adi";
#endif
        /// <summary>Cartella in Documenti (registrazioni, log ADIF, MASTER.SCP scaricato).</summary>
        public const string DocsFolder = Name;
        /// <summary>Edizione con release proprie (tag con prefisso), che non sono la «latest» del repository.</summary>
        public const bool IsSideEdition = IsMB1;

        /// <summary>Tipo di radio scelto nelle impostazioni.</summary>
        public static volatile RadioKind Kind = RadioKind.SunSdr;
        /// <summary>La radio scelta nelle impostazioni è un FlexRadio (API SmartSDR) invece di una radio TCI.</summary>
        public static bool Flex
        {
            get => Kind == RadioKind.Flex;
            set => Kind = value ? RadioKind.Flex : (Kind == RadioKind.Flex ? RadioKind.SunSdr : Kind);
        }
        /// <summary>Il programma della radio su cui vanno gli spot: ExpertSDR3, Thetis, SmartSDR o un altro server TCI.</summary>
        public static string RadioApp => Kind switch
        {
            RadioKind.Flex => "SmartSDR",
            RadioKind.Thetis => "Thetis",
            RadioKind.OtherTci => Lang.T("il programma TCI", "the TCI program", "programul TCI"),
            _ => "ExpertSDR3",
        };
        /// <summary>Il collegamento con la radio: TCI o l'API di SmartSDR.</summary>
        public static string Link => Flex ? "SmartSDR" : "TCI";
    }
}
