using System.Globalization;
using Muzeu.Backend.Exceptions;

namespace Muzeu.WPF.Infrastructura
{
    /// <summary>Citirea sumelor scrise de utilizator. Acceptă și 12,50 și 12.50.</summary>
    public static class Numere
    {
        private static readonly CultureInfo Romana = CultureInfo.GetCultureInfo("ro-RO");

        /// <summary>Întoarce null dacă textul e gol; aruncă MuzeuException dacă nu e un număr.</summary>
        public static decimal? Citeste(string text, string numeCamp)
        {
            if (string.IsNullOrWhiteSpace(text))
                return null;

            const NumberStyles stil = NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign;
            if (decimal.TryParse(text.Trim().Replace('.', ','), stil, Romana, out decimal valoare))
                return valoare;

            throw new MuzeuException($"{numeCamp}: „{text}” nu este un număr valid. Exemplu: 1500,50.");
        }

        /// <summary>La fel ca Citeste, dar pentru numere întregi (ex. ani).</summary>
        public static int? CitesteIntreg(string text, string numeCamp)
        {
            if (string.IsNullOrWhiteSpace(text))
                return null;

            if (int.TryParse(text.Trim(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int valoare))
                return valoare;

            throw new MuzeuException($"{numeCamp}: „{text}” nu este un număr întreg.");
        }

        public static string Scrie(decimal? valoare)
        {
            return valoare.HasValue ? valoare.Value.ToString("0.##", Romana) : "";
        }
    }
}
