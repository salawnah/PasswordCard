using System.Globalization;
using System.Text;

namespace PasswordCard.Card;

/// <summary>Draws the two faces of the card. Measurements are in the design's units: 972 × 612.</summary>
public static class CardRenderer
{
    public const double Width = 972, Height = 612;

    private const uint White = 0xFFFFFF;

    public static void DrawFront(ICardSurface surface, CardData card, CardTheme theme, double x, double y, double scale)
    {
        void Fill(uint rgb, Outline o) => surface.Fill(o.Place(x, y, scale, scale), rgb);

        theme.DrawPicture(Fill);
        if (card.Title.Length == 0) return;

        // The title sits on a label, so it can be read on any picture.
        var font = CardFont.Default;
        Fill(theme.Paper, Outline.RoundRect(54, 482, font.Measure(card.Title, 40) + 56, 76, 14));
        Fill(theme.Ink, font.Text(card.Title, 82, 534, 40));
    }

    /// <param name="hidden">Show dots in place of the password, for the preview.</param>
    public static void DrawBack(ICardSurface surface, CardData card, CardTheme theme, double x, double y, double scale, bool hidden = false)
    {
        var font = CardFont.Default;
        void Fill(uint rgb, Outline o) => surface.Fill(o.Place(x, y, scale, scale), rgb);
        void Stroke(Outline o) => surface.Stroke(o.Place(x, y, scale, scale), theme.Accent, 3 * scale);

        // A label with its value after it, made smaller only if it would not fit.
        void Field(string label, string value, double left, double width)
        {
            Fill(theme.Accent, font.Text(label, left, 108, 24));
            Stroke(Outline.Line(left, 124.5, left + width, 124.5));
            if (value.Length == 0) return;
            var start = left + font.Measure(label, 24) + 14;
            var size = Math.Min(24, 24 * (left + width - start) / font.Measure(value, 24));
            Fill(theme.Ink, font.Text(value, start, 108, size));
        }

        Fill(theme.Paper, Outline.Rect(0, 0, Width, Height));
        Field("Hint", card.Hint, 54, 540);
        Field("Changed", card.Changed?.ToString("dd MMM yyyy", CultureInfo.InvariantCulture) ?? "", 630, 288);

        var characters = card.Password.EnumerateRunes().ToList();
        const int perRow = 12;
        const double boxWidth = 63.75, boxHeight = 96, step = 72.75;
        for (var i = 0; i < CardData.MaxCharacters; i++)
        {
            double left = 54 + i % perRow * step, top = 186 + i / perRow * 150, middle = left + boxWidth / 2;
            var box = Outline.RoundRect(left + 1.5, top + 1.5, boxWidth - 3, boxHeight - 3, 9);
            var dot = Outline.Circle(middle, top + 115.5, 9);
            Fill(White, box);
            Stroke(box);

            var printed = i < characters.Count && !card.BlankPositions.Contains(i + 1);
            var capital = printed && !hidden && Rune.IsUpper(characters[i]);
            Fill(capital ? theme.Accent : White, dot);
            Stroke(dot);

            if (!printed) continue;
            if (hidden) { Fill(theme.Ink, Outline.Circle(middle, top + 48, 9)); continue; }
            var text = characters[i].Value == ' ' ? "␣" : characters[i].ToString();
            Fill(theme.Ink, font.Text(text, middle - font.Measure(text, 68) / 2, top + 71, 68));
        }

        Fill(theme.Accent, Outline.Circle(64.5, 540, 10.5));
        Fill(theme.Ink, font.Text("Filled dot = capital letter", 87, 548, 24));
    }
}
