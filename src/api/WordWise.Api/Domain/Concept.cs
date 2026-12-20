namespace WordWise.Api.Domain;

// One meaning shared across languages, e.g. "house" or "right_direction" (ADR-0005).
// A translation = the Words that point to the same Concept.
// Docs: https://learn.microsoft.com/ef/core/modeling/entity-types
public sealed class Concept
{
    // Column limits, shared by ConceptConfiguration (HasMaxLength) and WordSeedCsvParser (fail fast with the line number
    // instead of a database error during the import). `const`, so they can also be used in attributes.
    public const int KeyMaxLength = 255;
    public const int PartOfSpeechMaxLength = 30;

    public int Id { get; set; }
    public string Key { get; set; } = string.Empty;
    public string PartOfSpeech { get; set; } = string.Empty;
    public ICollection<Word> Words { get; } = new List<Word>();
}
