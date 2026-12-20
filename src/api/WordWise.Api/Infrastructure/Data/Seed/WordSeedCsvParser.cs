using System.Globalization;

namespace WordWise.Api.Infrastructure.Data.Seed;

public static class WordSeedCsvParser
{

    private const string ConceptKeyColumnName = "concept_key";
    private const string PartOfSpeechColumnName = "part_of_speech";
    private const string RankSuffix = "_rank";

    // Format of data/seed/words.seed.csv (T4 decisions in docs/specs/001-word-catalog/tasks.md):
    // columns split by ';', synonyms by '|', a header row with `xx` + `xx_rank` pairs per language.
    // A simple split, not full CSV (RFC 4180): quoted fields are NOT supported, so a value cannot contain
    // ';', '|' or a line break, and quotes are kept as ordinary characters. Words need none of these.
    public static IReadOnlyList<WordSeed> Parse(
        IEnumerable<string> lines)
    {
        var linesList = lines.ToList();
        if (linesList.Count == 0)
        {
            throw new InvalidDataException("No header found in the input");
        }

        string[] headerNames = linesList.First().Split(";", StringSplitOptions.TrimEntries);
        Dictionary<string, int> headerIndexes = new(StringComparer.Ordinal);
        List<(string Code, int FormsIndex, int RankIndex)> languagesPositions = [];

        for (int i = 0; i < headerNames.Length; i++)
        {
            headerIndexes[headerNames[i]] = i;
        }

        for (int i = 0; i < headerNames.Length; i++)
        {
            if (headerNames[i] == ConceptKeyColumnName
                || headerNames[i] == PartOfSpeechColumnName
                || headerNames[i].EndsWith(RankSuffix, StringComparison.Ordinal)
                )
            {
                continue;
            }

            if (!headerIndexes.TryGetValue(headerNames[i] + RankSuffix, out int rankIndex))
            {
                throw new InvalidDataException($"Line 1: missing column {headerNames[i] + RankSuffix} for language {headerNames[i]}");
            }

            languagesPositions.Add((headerNames[i], i, rankIndex));
        }

        var linesWithoutHeader = linesList.Skip(1);
        List<WordSeed> wordSeeds = [];

        foreach ((int index, string line) in linesWithoutHeader.Index())
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            string[] lineParts = line.Split(';', StringSplitOptions.TrimEntries);
            List<WordSeedLanguage> wordSeedsLanguages = [];

            if (lineParts.Length != headerNames.Length)
            {
                throw new InvalidDataException($"Line {index + 2}: expected {headerNames.Length} columns, found {lineParts.Length}");
            }

            if (lineParts[headerIndexes[ConceptKeyColumnName]] == "")
            {
                throw new InvalidDataException($"Line {index + 2}: empty concept key found");
            }

            foreach ((string Code, int FormsIndex, int RankIndex) language in languagesPositions)
            {
                if (lineParts[language.FormsIndex] == "")
                {
                    throw new InvalidDataException($"Line {index + 2}: empty forms found for language {language.Code}");
                }

                var forms = lineParts[language.FormsIndex].Split('|', StringSplitOptions.TrimEntries);

                if (forms.Contains(""))
                {
                    throw new InvalidDataException($"Line {index + 2}: empty synonym found for language {language.Code}");
                }

                int? rank;

                if (lineParts[language.RankIndex] == "")
                {
                    rank = null;
                }
                else if (int.TryParse(lineParts[language.RankIndex], NumberStyles.Integer, CultureInfo.InvariantCulture, out int rankInt))
                {
                    if (rankInt <= 0)
                    {
                        throw new InvalidDataException($"Line {index + 2}: rank must be positive, found '{lineParts[language.RankIndex]}'");
                    }

                    rank = rankInt;
                }
                else
                {
                    throw new InvalidDataException($"Line {index + 2}: expected rank as a number, found '{lineParts[language.RankIndex]}'");
                }

                wordSeedsLanguages.Add(new WordSeedLanguage(language.Code, forms, rank));
            }

            wordSeeds.Add(new WordSeed(lineParts[headerIndexes[ConceptKeyColumnName]], lineParts[headerIndexes[PartOfSpeechColumnName]], wordSeedsLanguages));
        }

        return wordSeeds;
    }
}
