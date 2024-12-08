using Common.Helpers;

namespace Common.Extensions;

public static class IntExtensions
{
    extension(int value)
    {
        public string MakeAgree(string[] words, string plural = "s", bool swap = false) => GrammarHelper.MakeAgree(value, Check, words, plural, swap);

        public string MakeAgree(string word, string plural = "s", bool swap = false) => GrammarHelper.MakeAgree(value, Check, [word], plural, swap);

        public string Agree(string[] words, string plural = "s", bool swap = false) => GrammarHelper.Agree(value, Check, words, plural, swap);

        public string Agree(string word, string plural = "s", bool swap = false) => GrammarHelper.Agree(value, Check, [word], plural, swap);
    }

    private static bool Check(int value) => value > 1 || value < -1;
}
