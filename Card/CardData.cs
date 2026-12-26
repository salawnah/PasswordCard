using System.Text;

namespace PasswordCard.Card;

/// <summary>What the form collects.</summary>
/// <param name="Length">How many boxes the card has.</param>
public sealed record CardData(string Title, string Hint, string Password, int Length, DateTime? Changed, IReadOnlySet<int> BlankPositions)
{
    public const int MinLength = 4, DefaultLength = 24, MaxLength = 36;
    public const int MaxTitle = 24;
    public const int MaxHint = 30;

    public static CardData Empty { get; } = new("", "", "", DefaultLength, null, new HashSet<int>());

    /// <summary>Checks the form. Returns the card, or a message that says what to fix.</summary>
    public static (CardData? Card, string? Error) Create(string? title, string? hint, string? password, int length, DateTime? changed, string? blanks)
    {
        title = (title ?? "").Trim().Normalize();
        hint = (hint ?? "").Trim().Normalize();
        password = (password ?? "").Normalize();
        length = Math.Clamp(length, MinLength, MaxLength);
        var used = password.EnumerateRunes().Count();

        if (title.EnumerateRunes().Count() > MaxTitle) return (null, $"The title can have up to {MaxTitle} characters.");
        if (hint.EnumerateRunes().Count() > MaxHint) return (null, $"The hint can have up to {MaxHint} characters.");
        if (used > length) return (null, $"The length is set to {length}. This password has {used} characters.");

        foreach (var rune in (title + hint + password).EnumerateRunes())
            if (!CardFont.Default.Has(rune)) return (null, $"The card’s font can’t print “{rune}”.");

        var positions = new HashSet<int>();
        foreach (var part in (blanks ?? "").Split([',', ' ', ';'], StringSplitOptions.RemoveEmptyEntries))
        {
            if (!int.TryParse(part, out var n)) return (null, "For boxes to leave empty, type numbers, such as 3, 8.");
            if (n < 1 || n > used) return (null, $"Box {n} isn’t used. The password fills boxes 1 to {used}.");
            positions.Add(n);
        }
        return (new CardData(title, hint, password, length, changed, positions), null);
    }
}
