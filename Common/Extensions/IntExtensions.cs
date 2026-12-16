namespace Common.Extensions;

public static class IntExtensions
{
    extension(int value)
    {
        public string PluralOf(string[] words, string plural = "s", bool swap = false) => value > 1
            ? (swap ? plural : string.Join(' ', words.Select(w => w + plural)))
            : string.Join(' ', words);

        public string PluralOf(string word, string plural = "s", bool swap = false) => value > 1
            ? (swap ? plural : word + plural)
            : word;

        public string PluralWith(string[] words, string plural = "s", bool swap = false) => value + " " + PluralOf(value, words, plural, swap);

        public string PluralWith(string word, string plural = "s", bool swap = false) => value + " " + PluralOf(value, word, plural, swap);
    }
}
