namespace PasswordCard.Card;

public enum SegmentKind { Move, Line, Quad, Cubic, Close }

public readonly record struct Segment(SegmentKind Kind, double X1, double Y1, double X2, double Y2, double X3, double Y3);

/// <summary>A shape made of lines and curves. Everything on the card, letters included, is one of these.</summary>
public sealed class Outline
{
    public List<Segment> Segments { get; } = [];

    public Outline MoveTo(double x, double y) => Add(SegmentKind.Move, x, y);
    public Outline LineTo(double x, double y) => Add(SegmentKind.Line, x, y);
    public Outline QuadTo(double cx, double cy, double x, double y) => Add(SegmentKind.Quad, cx, cy, x, y);
    public Outline CubicTo(double ax, double ay, double bx, double by, double x, double y) => Add(SegmentKind.Cubic, ax, ay, bx, by, x, y);
    public Outline Close() => Add(SegmentKind.Close);

    private Outline Add(SegmentKind kind, double a = 0, double b = 0, double c = 0, double d = 0, double e = 0, double f = 0)
    {
        Segments.Add(new Segment(kind, a, b, c, d, e, f));
        return this;
    }

    /// <summary>Returns a copy that is scaled, then moved.</summary>
    public Outline Place(double x, double y, double scaleX, double scaleY)
    {
        var result = new Outline();
        foreach (var s in Segments)
            result.Segments.Add(new Segment(s.Kind,
                x + s.X1 * scaleX, y + s.Y1 * scaleY,
                x + s.X2 * scaleX, y + s.Y2 * scaleY,
                x + s.X3 * scaleX, y + s.Y3 * scaleY));
        return result;
    }

    public static Outline Line(double x1, double y1, double x2, double y2) => new Outline().MoveTo(x1, y1).LineTo(x2, y2);

    public static Outline Polygon(params double[] xy)
    {
        var o = new Outline().MoveTo(xy[0], xy[1]);
        for (var i = 2; i < xy.Length; i += 2) o.LineTo(xy[i], xy[i + 1]);
        return o.Close();
    }

    public static Outline Rect(double x, double y, double w, double h) => Polygon(x, y, x + w, y, x + w, y + h, x, y + h);

    public static Outline RoundRect(double x, double y, double w, double h, double r)
    {
        var k = r * 0.44772; // distance from the corner to the curve's control point
        double right = x + w, bottom = y + h;
        return new Outline()
            .MoveTo(x + r, y).LineTo(right - r, y).CubicTo(right - k, y, right, y + k, right, y + r)
            .LineTo(right, bottom - r).CubicTo(right, bottom - k, right - k, bottom, right - r, bottom)
            .LineTo(x + r, bottom).CubicTo(x + k, bottom, x, bottom - k, x, bottom - r)
            .LineTo(x, y + r).CubicTo(x, y + k, x + k, y, x + r, y).Close();
    }

    public static Outline Circle(double cx, double cy, double r) => RoundRect(cx - r, cy - r, 2 * r, 2 * r, r);
}

/// <summary>Something the card can be drawn on: the screen preview or a PDF page.</summary>
public interface ICardSurface
{
    void Fill(Outline outline, uint rgb);
    void Stroke(Outline outline, uint rgb, double width, bool dashed = false);
}
