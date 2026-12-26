using System.Globalization;
using System.IO.Compression;
using System.Text;

namespace PasswordCard.Card;

/// <summary>A one-page PDF made only of shapes. Coordinates are millimetres from the top left.</summary>
public sealed class PdfPage(double widthMm, double heightMm) : ICardSurface
{
    private const double PointsPerMm = 72 / 25.4;
    private readonly StringBuilder _content = new();

    public void Fill(Outline outline, uint rgb)
    {
        _content.Append(Colour(rgb)).Append(" rg\n");
        Write(outline);
        _content.Append("f\n");
    }

    public void Stroke(Outline outline, uint rgb, double width, bool dashed = false)
    {
        _content.Append(Colour(rgb)).Append(" RG ").Append(N(width * PointsPerMm)).Append(" w ")
            .Append(dashed ? "[3 2] 0 d\n" : "[] 0 d\n");
        Write(outline);
        _content.Append("S\n");
    }

    private static string N(double value) => value.ToString("0.###", CultureInfo.InvariantCulture);
    private static string Colour(uint rgb) => $"{N((rgb >> 16) / 255.0)} {N((rgb >> 8 & 255) / 255.0)} {N((rgb & 255) / 255.0)}";
    private string P(double x, double y) => $"{N(x * PointsPerMm)} {N((heightMm - y) * PointsPerMm)}";

    private void Write(Outline outline)
    {
        double x = 0, y = 0;
        foreach (var s in outline.Segments)
        {
            switch (s.Kind)
            {
                case SegmentKind.Move: _content.Append(P(x = s.X1, y = s.Y1)).Append(" m\n"); break;
                case SegmentKind.Line: _content.Append(P(x = s.X1, y = s.Y1)).Append(" l\n"); break;
                case SegmentKind.Quad: // PDF has only cubic curves
                    _content.Append(P(x + (s.X1 - x) * 2 / 3, y + (s.Y1 - y) * 2 / 3)).Append(' ')
                        .Append(P(s.X2 + (s.X1 - s.X2) * 2 / 3, s.Y2 + (s.Y1 - s.Y2) * 2 / 3)).Append(' ')
                        .Append(P(x = s.X2, y = s.Y2)).Append(" c\n");
                    break;
                case SegmentKind.Cubic:
                    _content.Append(P(s.X1, s.Y1)).Append(' ').Append(P(s.X2, s.Y2)).Append(' ')
                        .Append(P(x = s.X3, y = s.Y3)).Append(" c\n");
                    break;
                case SegmentKind.Close: _content.Append("h\n"); break;
            }
        }
    }

    public byte[] ToPdf()
    {
        using var packed = new MemoryStream();
        using (var zlib = new ZLibStream(packed, CompressionLevel.Optimal, leaveOpen: true))
            zlib.Write(Encoding.ASCII.GetBytes(_content.ToString()));

        using var file = new MemoryStream();
        var offsets = new List<long>();
        void Raw(string s) => file.Write(Encoding.ASCII.GetBytes(s));
        void Begin() { offsets.Add(file.Position); Raw($"{offsets.Count} 0 obj\n"); }

        Raw("%PDF-1.6\n");
        // PrintScaling None asks PDF viewers to print at actual size.
        Begin(); Raw("<< /Type /Catalog /Pages 2 0 R /ViewerPreferences << /PrintScaling /None >> >>\nendobj\n");
        Begin(); Raw("<< /Type /Pages /Kids [3 0 R] /Count 1 >>\nendobj\n");
        Begin(); Raw($"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 {N(widthMm * PointsPerMm)} {N(heightMm * PointsPerMm)}] /Resources << >> /Contents 4 0 R >>\nendobj\n");
        Begin(); Raw($"<< /Length {packed.Length} /Filter /FlateDecode >>\nstream\n");
        file.Write(packed.ToArray());
        Raw("\nendstream\nendobj\n");

        var xref = file.Position;
        Raw($"xref\n0 {offsets.Count + 1}\n0000000000 65535 f \n");
        foreach (var offset in offsets) Raw($"{offset:D10} 00000 n \n");
        Raw($"trailer\n<< /Size {offsets.Count + 1} /Root 1 0 R >>\nstartxref\n{xref}\n%%EOF\n");
        return file.ToArray();
    }
}
