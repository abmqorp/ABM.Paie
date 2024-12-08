using System.Numerics;

namespace Common.Helpers;

public static class GrammarHelper
{
    private static readonly char Separator = ' ';

    public static string MakeAgree<T>(T value, Func<T, bool> check, string[] words, string plural = "s", bool swap = false) where T : INumber<T>
    {
        return check(value)
            ? swap ? plural : string.Join(Separator, words.Select(w => w + plural))
            : string.Join(Separator, words);
    }

    public static string Agree<T>(T value, Func<T, bool> check, string[] words, string plural = "s", bool swap = false) where T : INumber<T>
    {
        return value + Separator.ToString() + MakeAgree(value, check, words, plural, swap);
    }
}
