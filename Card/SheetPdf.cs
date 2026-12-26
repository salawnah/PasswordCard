namespace PasswordCard.Card;

/// <summary>Lays out one A4 page with one to three copies of the card at true credit card size. Units are millimetres.</summary>
public static class SheetPdf
{
    public const int MaxCopies = 3;
    public const double PageWidth = 210, PageHeight = 297;
    private const double CardWidth = 85.6;

    public static byte[] Create(CardData card, CardTheme theme, int copies)
    {
        var page = new PdfPage(PageWidth, PageHeight);
        Draw(page, card, theme, copies);
        return page.ToPdf();
    }

    /// <summary>Draws the page on a PDF or straight to the printer.</summary>
    public static void Draw(ICardSurface page, CardData card, CardTheme theme, int copies)
    {
        var font = CardFont.Default;
        void Text(string text, double x, double y, double size) => page.Fill(font.Text(text, x, y, size), theme.Ink);

        const double scale = CardWidth / CardRenderer.Width;
        const double cardHeight = CardRenderer.Height * scale, step = cardHeight + 16;
        const double left = (PageWidth - 2 * CardWidth) / 2, fold = left + CardWidth;

        for (var copy = 0; copy < copies; copy++)
        {
            var top = 24 + copy * step;
            const string label = "Fold here";
            Text(label, fold - font.Measure(label, 3.2) / 2, top - 3.4, 3.2);
            page.Stroke(Outline.Line(fold, top - 2.4, fold, top - 0.4), theme.Ink, 0.25);

            CardRenderer.DrawBack(page, card, theme, left, top, scale);
            CardRenderer.DrawFront(page, card, theme, fold, top, scale);
            page.Stroke(Outline.Rect(left, top, 2 * CardWidth, cardHeight), theme.Ink, 0.2, dashed: true);
        }

        // The ruler and the steps follow the last card, so the rest of the paper stays blank.
        var ruler = 236 - (MaxCopies - copies) * step;
        page.Stroke(new Outline().MoveTo(left, ruler - 3).LineTo(left, ruler).LineTo(left + 100, ruler).LineTo(left + 100, ruler - 3), theme.Ink, 0.25);
        Text("Should measure 10 cm", left + 104, ruler, 3.6);

        Text("1. Print at 100% (actual size), not “fit to page”.", left, ruler + 12, 3.6);
        Text("2. Cut along the dashed outline.", left, ruler + 19, 3.6);
        Text("3. Fold at the mark, picture outside, and glue.", left, ruler + 26, 3.6);
    }
}
