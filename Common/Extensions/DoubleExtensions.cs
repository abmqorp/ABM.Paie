using Common.Helpers;
using System.Globalization;

namespace Common.Extensions;

public static class DoubleExtensions
{
    extension(double value)
    {
        public string Invariant => value.ToString(CultureInfo.InvariantCulture);

        public string MakeAgree(string[] words, string plural = "s", bool swap = false) => GrammarHelper.MakeAgree(value, Check, words, plural, swap);

        public string MakeAgree(string word, string plural = "s", bool swap = false) => GrammarHelper.MakeAgree(value, Check, [word], plural, swap);

        public string Agree(string[] words, string plural = "s", bool swap = false) => GrammarHelper.Agree(value, Check, words, plural, swap);

        public string Agree(string word, string plural = "s", bool swap = false) => GrammarHelper.Agree(value, Check, [word], plural, swap);
    }

    extension(double? value)
    {
        public string Invariant => value?.Invariant ?? "";
    }

    private static bool Check(double value) => value >= 2 || value <= -2;
}
