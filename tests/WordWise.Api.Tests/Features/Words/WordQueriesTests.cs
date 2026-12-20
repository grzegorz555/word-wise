using WordWise.Api.Domain;
using WordWise.Api.Features.Words;

namespace WordWise.Api.Tests.Features.Words;

public sealed class WordQueriesTests
{
    [Fact]
    public void SortTranslationsAndApplyOrder_PolishCulture_SortsTranslationsWithPolishLetters()
    {
        var cards = new List<WordCardResponse>
        {
            new WordCardResponse(1, "Hello", 1, "Noun", new List<string> { "alfabet", "zamek", "koń", "ćma" }),
            new WordCardResponse(2, "World", 2, "Noun", new List<string> { "mydło", "dom", "kot", "łoś" }),
        };

        var sortedCards = WordQueries.SortTranslationsAndApplyOrder(cards, LanguageCodes.GetCulture(LanguageCodes.Polish), CardOrder.Sequential);

        sortedCards[0].Translations.ShouldBe(new List<string> { "alfabet", "ćma", "koń", "zamek" });
        sortedCards[1].Translations.ShouldBe(new List<string> { "dom", "kot", "łoś", "mydło" });
    }

    // Turkish alphabet: c ç d … g ğ h ı i … o ö … s ş … u ü. Dotless ı comes before dotted i, and their
    // capitals are I (dotless) and İ (dotted), so "Işık" sorts before "İnci" (repo rule 6, ADR-0006).
    // Other comparers get these wrong: ordinal puts "çay" after "uçak" (ç is U+00E7), and the invariant
    // culture treats I and İ as the same letter, so it puts "İnci" before "Işık".
    // Docs: https://learn.microsoft.com/dotnet/standard/base-types/best-practices-strings#string-comparisons-that-use-the-current-culture
    [Fact]
    public void SortTranslationsAndApplyOrder_TurkishCulture_SortsTranslationsWithTurkishLetters()
    {
        var cards = new List<WordCardResponse>
        {
            new WordCardResponse(1, "word", 1, "noun", new List<string> { "üzüm", "inek", "ılık", "şeker", "çay", "ördek", "ses", "cam", "dağ", "uçak", "oda" }),
            new WordCardResponse(2, "name", 2, "noun", new List<string> { "İnci", "Işık" }),
        };

        var sortedCards = WordQueries.SortTranslationsAndApplyOrder(cards, LanguageCodes.GetCulture(LanguageCodes.Turkish), CardOrder.Sequential);

        sortedCards[0].Translations.ShouldBe(new List<string> { "cam", "çay", "dağ", "ılık", "inek", "oda", "ördek", "ses", "şeker", "uçak", "üzüm" });
        sortedCards[1].Translations.ShouldBe(new List<string> { "Işık", "İnci" });
    }

    [Fact]
    public void SortTranslationsAndApplyOrder_Random_ReturnsSameCardsWithSortedTranslations()
    {
        var cards = new List<WordCardResponse>
        {
            new WordCardResponse(1, "Hello", 1, "Noun", new List<string> { "alfabet", "zamek", "koń", "ćma" }),
            new WordCardResponse(2, "World", 2, "Noun", new List<string> { "mydło", "dom", "kot", "łoś" }),
            new WordCardResponse(3, "Hello", 3, "Noun", new List<string> { "złoto", "srebro", "ołów", "tlen" }),
            new WordCardResponse(4, "World", 4, "Noun", new List<string> { "kurczak", "indyk", "kura", "bocian" }),
        };

        var results = WordQueries.SortTranslationsAndApplyOrder(cards, LanguageCodes.GetCulture(LanguageCodes.Polish), CardOrder.Random);

        results.Select(c => c.WordId).ShouldBe([1, 2, 3, 4], ignoreOrder: true);

        results.Single(c => c.WordId == 1).Translations.ShouldBe(new List<string> { "alfabet", "ćma", "koń", "zamek" });
        results.Single(c => c.WordId == 2).Translations.ShouldBe(new List<string> { "dom", "kot", "łoś", "mydło" });
        results.Single(c => c.WordId == 3).Translations.ShouldBe(new List<string> { "ołów", "srebro", "tlen", "złoto" });
        results.Single(c => c.WordId == 4).Translations.ShouldBe(new List<string> { "bocian", "indyk", "kura", "kurczak" });
    }
}
