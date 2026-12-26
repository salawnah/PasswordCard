using PasswordCard.Card;

namespace PasswordCard;

/// <summary>Draws both faces of the card in the window, front above back.</summary>
public sealed class CardPreview : IDrawable
{
    public CardData Card { get; set; } = CardData.Empty;
    public CardTheme Theme { get; set; } = CardTheme.All[0];
    public bool Hidden { get; set; } = true;

    public void Draw(ICanvas canvas, RectF area)
    {
        const double gap = 24;
        var scale = Math.Min(area.Width / CardRenderer.Width, (area.Height - gap) / (2 * CardRenderer.Height));
        if (scale <= 0) return;

        var x = (area.Width - CardRenderer.Width * scale) / 2;
        var second = CardRenderer.Height * scale + gap;
        Face(canvas, x, 0, scale, s => CardRenderer.DrawFront(s, Card, Theme, x, 0, scale));
        Face(canvas, x, second, scale, s => CardRenderer.DrawBack(s, Card, Theme, x, second, scale, Hidden));
    }

    private static void Face(ICanvas canvas, double x, double y, double scale, Action<ICardSurface> draw)
    {
        canvas.SaveState();
        canvas.ClipPath(ScreenSurface.ToPath(Outline.RoundRect(x, y, CardRenderer.Width * scale, CardRenderer.Height * scale, 36 * scale)));
        draw(new ScreenSurface(canvas));
        canvas.RestoreState();
    }

    private sealed class ScreenSurface(ICanvas canvas) : ICardSurface
    {
        public void Fill(Outline outline, uint rgb)
        {
            canvas.FillColor = Color.FromUint(0xFF000000 | rgb);
            canvas.FillPath(ToPath(outline), WindingMode.NonZero);
        }

        public void Stroke(Outline outline, uint rgb, double width, bool dashed = false)
        {
            canvas.StrokeColor = Color.FromUint(0xFF000000 | rgb);
            canvas.StrokeSize = (float)width;
            canvas.DrawPath(ToPath(outline));
        }

        public static PathF ToPath(Outline outline)
        {
            var path = new PathF();
            foreach (var s in outline.Segments)
            {
                switch (s.Kind)
                {
                    case SegmentKind.Move: path.MoveTo((float)s.X1, (float)s.Y1); break;
                    case SegmentKind.Line: path.LineTo((float)s.X1, (float)s.Y1); break;
                    case SegmentKind.Quad: path.QuadTo((float)s.X1, (float)s.Y1, (float)s.X2, (float)s.Y2); break;
                    case SegmentKind.Cubic: path.CurveTo((float)s.X1, (float)s.Y1, (float)s.X2, (float)s.Y2, (float)s.X3, (float)s.Y3); break;
                    case SegmentKind.Close: path.Close(); break;
                }
            }
            return path;
        }
    }
}
