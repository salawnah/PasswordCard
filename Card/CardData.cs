using System.Text;

namespace PasswordCard.Card;

/// <summary>What the form collects.</summary>
public sealed record CardData(string Title, string Hint, string Password, DateTime? Changed, IReadOnlySet<int> BlankPositions)
{
    public const int MaxCharacters = 24;
    public const int MaxTitle = 24;
    public const int MaxHint = 30;

    public static CardData Empty { get; } = new("", "", "", null, new HashSet<int>());

    /// <summary>Checks the form. Returns the card, or a message that says what to fix.</summary>
    public static (CardData? Card, string? Error) Create(string? title, string? hint, string? password, DateTime? changed, string? blanks)
    {
        title = (title ?? "").Trim().Normalize();
        hint = (hint ?? "").Trim().Normalize();
        password = (password ?? "").Normalize();
        var length = password.EnumerateRunes().Count();

        if (title.EnumerateRunes().Count() > MaxTitle) return (null, $"The title can have up to {MaxTitle} characters.");
        if (hint.EnumerateRunes().Count() > MaxHint) return (null, $"The hint can have up to {MaxHint} characters.");
        if (length > MaxCharacters) return (null, $"The card fits {MaxCharacters} characters. This password has {length}.");

        foreach (var rune in (title + hint + password).EnumerateRunes())
            if (!CardFont.Default.Has(rune)) return (null, $"The card’s font can’t print “{rune}”.");

        var positions = new HashSet<int>();
        foreach (var part in (blanks ?? "").Split([',', ' ', ';'], StringSplitOptions.RemoveEmptyEntries))
        {
            if (!int.TryParse(part, out var n)) return (null, "For boxes to leave empty, type numbers, such as 3, 8.");
            if (n < 1 || n > length) return (null, $"Box {n} isn’t used. The password fills boxes 1 to {length}.");
            positions.Add(n);
        }
        return (new CardData(title, hint, password, changed, positions), null);
    }
}
