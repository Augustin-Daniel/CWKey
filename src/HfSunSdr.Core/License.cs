// CWKey dalla 1.0: demo senza trasmissione finché non si inserisce il codice di sblocco legato al nominativo.
// PROTOTIPO per le anteprime: il metodo di verifica definitivo è ancora da scegliere con Ivan.
using System;
using System.Security.Cryptography;
using System.Text;

namespace HfSunSdr
{
    public static class License
    {
        private const string Alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        /// <summary>Segreto di prova, solo per le anteprime.</summary>
        private static readonly byte[] Secret = Encoding.UTF8.GetBytes("prova-anteprima");

        public static string Normalize(string call) => (call ?? "").Trim().ToUpperInvariant();

        /// <summary>Codice di 16 caratteri (XXXX-XXXX-XXXX-XXXX) per un nominativo.</summary>
        public static string Make(string call)
        {
            byte[] h = HMACSHA256.HashData(Secret, Encoding.UTF8.GetBytes(Normalize(call)));
            var sb = new StringBuilder();
            for (int i = 0; i < 16; i++)
            {
                if (i > 0 && i % 4 == 0) sb.Append('-');
                sb.Append(Alphabet[h[i] & 31]);
            }
            return sb.ToString();
        }

        public static bool Check(string call, string code)
        {
            string a = Make(call).Replace("-", ""), b = (code ?? "").Trim().ToUpperInvariant().Replace("-", "").Replace(" ", "");
            return Normalize(call).Length > 0 && a == b;
        }
    }
}
