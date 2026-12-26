using System.Buffers.Binary;
using System.Text;

namespace PasswordCard.Card;

/// <summary>
/// Reads letter shapes from a TrueType font, so the preview and the PDF draw exactly the same letters
/// and the PDF never contains the password as searchable text.
/// </summary>
public sealed class CardFont
{
    private readonly byte[] _data;
    private readonly Dictionary<string, int> _tables = [];
    private readonly int _unitsPerEm, _hMetricCount, _cmap;
    private readonly bool _longOffsets;

    private static readonly Lazy<CardFont> LazyDefault = new(() =>
    {
        using var stream = typeof(CardFont).Assembly.GetManifestResourceStream("CardFont.ttf")
            ?? throw new InvalidOperationException("CardFont.ttf is missing from the app.");
        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        return new CardFont(memory.ToArray());
    });

    /// <summary>JetBrains Mono NL Bold.</summary>
    public static CardFont Default => LazyDefault.Value;

    public CardFont(byte[] data)
    {
        _data = data;
        for (int i = 0, count = U16(4); i < count; i++)
        {
            var record = 12 + i * 16;
            _tables[Encoding.ASCII.GetString(data, record, 4)] = (int)U32(record + 8);
        }
        _unitsPerEm = U16(_tables["head"] + 18);
        _longOffsets = I16(_tables["head"] + 50) == 1;
        _hMetricCount = U16(_tables["hhea"] + 34);
        _cmap = FindUnicodeMap();
    }

    public bool Has(Rune rune) => GlyphOf(rune) != 0;

    public double Measure(string text, double size)
    {
        double units = 0;
        foreach (var rune in text.EnumerateRunes()) units += Advance(GlyphOf(rune));
        return units * size / _unitsPerEm;
    }

    /// <summary>Text as one shape, starting at x with its baseline at y.</summary>
    public Outline Text(string text, double x, double y, double size)
    {
        var scale = size / _unitsPerEm;
        var result = new Outline();
        foreach (var rune in text.EnumerateRunes())
        {
            var glyph = GlyphOf(rune);
            var shape = new Outline();
            ReadGlyph(glyph, shape, 1, 0, 0, 1, 0, 0, 0);
            result.Segments.AddRange(shape.Place(x, y, scale, -scale).Segments); // fonts count y upwards
            x += Advance(glyph) * scale;
        }
        return result;
    }

    private int U16(int at) => BinaryPrimitives.ReadUInt16BigEndian(_data.AsSpan(at));
    private int I16(int at) => BinaryPrimitives.ReadInt16BigEndian(_data.AsSpan(at));
    private uint U32(int at) => BinaryPrimitives.ReadUInt32BigEndian(_data.AsSpan(at));

    private int Advance(int glyph) => U16(_tables["hmtx"] + Math.Min(glyph, _hMetricCount - 1) * 4);

    private int FindUnicodeMap()
    {
        var table = _tables["cmap"];
        var best = 0;
        for (int i = 0, count = U16(table + 2); i < count; i++)
        {
            var map = table + (int)U32(table + 4 + i * 8 + 4);
            var format = U16(map);
            if (format == 12) return map;
            if (format == 4) best = map;
        }
        return best != 0 ? best : throw new NotSupportedException("The font has no Unicode character map.");
    }

    private int GlyphOf(Rune rune)
    {
        var code = rune.Value;
        if (U16(_cmap) == 12)
        {
            for (int i = 0, groups = (int)U32(_cmap + 12); i < groups; i++)
            {
                var g = _cmap + 16 + i * 12;
                if (code >= U32(g) && code <= U32(g + 4)) return (int)(U32(g + 8) + (code - U32(g)));
            }
            return 0;
        }

        if (code > 0xFFFF) return 0;
        var twice = U16(_cmap + 6);
        int ends = _cmap + 14, starts = ends + twice + 2, deltas = starts + twice, ranges = deltas + twice;
        for (var i = 0; i < twice; i += 2)
        {
            if (code > U16(ends + i)) continue;
            var start = U16(starts + i);
            if (code < start) return 0;
            var range = U16(ranges + i);
            if (range == 0) return (code + U16(deltas + i)) & 0xFFFF;
            var glyph = U16(ranges + i + range + (code - start) * 2);
            return glyph == 0 ? 0 : (glyph + U16(deltas + i)) & 0xFFFF;
        }
        return 0;
    }

    // a, b, c, d, dx, dy: the transform that a composite glyph (such as é) applies to its parts.
    private void ReadGlyph(int glyph, Outline target, double a, double b, double c, double d, double dx, double dy, int depth)
    {
        var loca = _tables["loca"];
        var start = _longOffsets ? (int)U32(loca + glyph * 4) : U16(loca + glyph * 2) * 2;
        var end = _longOffsets ? (int)U32(loca + glyph * 4 + 4) : U16(loca + glyph * 2 + 2) * 2;
        if (start == end || depth > 8) return;

        var at = _tables["glyf"] + start;
        var contours = I16(at);
        at += 10;
        if (contours < 0)
        {
            int flags;
            do
            {
                flags = U16(at);
                var part = U16(at + 2);
                at += 4;
                double px, py;
                if ((flags & 1) != 0) { px = I16(at); py = I16(at + 2); at += 4; }
                else { px = (sbyte)_data[at]; py = (sbyte)_data[at + 1]; at += 2; }
                if ((flags & 2) == 0) px = py = 0; // point matching: not used by this font
                double pa = 1, pb = 0, pc = 0, pd = 1;
                if ((flags & 8) != 0) { pa = pd = I16(at) / 16384.0; at += 2; }
                else if ((flags & 0x40) != 0) { pa = I16(at) / 16384.0; pd = I16(at + 2) / 16384.0; at += 4; }
                else if ((flags & 0x80) != 0)
                {
                    pa = I16(at) / 16384.0; pb = I16(at + 2) / 16384.0;
                    pc = I16(at + 4) / 16384.0; pd = I16(at + 6) / 16384.0;
                    at += 8;
                }
                ReadGlyph(part, target,
                    a * pa + c * pb, b * pa + d * pb, a * pc + c * pd, b * pc + d * pd,
                    a * px + c * py + dx, b * px + d * py + dy, depth + 1);
            } while ((flags & 0x20) != 0);
            return;
        }

        var ends = new int[contours];
        for (var i = 0; i < contours; i++, at += 2) ends[i] = U16(at);
        at += 2 + U16(at); // skip hinting instructions
        var total = contours == 0 ? 0 : ends[^1] + 1;

        var flag = new byte[total];
        for (var i = 0; i < total;)
        {
            var f = _data[at++];
            var repeat = (f & 8) != 0 ? _data[at++] : 0;
            for (; repeat >= 0 && i < total; repeat--) flag[i++] = f;
        }
        var xs = ReadCoordinates(flag, 2, 16, ref at);
        var ys = ReadCoordinates(flag, 4, 32, ref at);

        var first = 0;
        foreach (var last in ends)
        {
            var points = new List<(double X, double Y, bool On)>();
            for (var i = first; i <= last; i++)
                points.Add((a * xs[i] + c * ys[i] + dx, b * xs[i] + d * ys[i] + dy, (flag[i] & 1) != 0));
            first = last + 1;
            AddContour(points, target);
        }
    }

    private int[] ReadCoordinates(byte[] flags, int shortBit, int sameBit, ref int at)
    {
        var result = new int[flags.Length];
        var value = 0;
        for (var i = 0; i < flags.Length; i++)
        {
            if ((flags[i] & shortBit) != 0) value += (flags[i] & sameBit) != 0 ? _data[at++] : -_data[at++];
            else if ((flags[i] & sameBit) == 0) { value += I16(at); at += 2; }
            result[i] = value;
        }
        return result;
    }

    private static void AddContour(List<(double X, double Y, bool On)> p, Outline target)
    {
        if (p.Count < 2) return;
        var origin = p.FindIndex(q => q.On);
        (double X, double Y) from;
        if (origin < 0) { from = Middle(p[^1], p[0]); origin = p.Count - 1; }
        else from = (p[origin].X, p[origin].Y);

        target.MoveTo(from.X, from.Y);
        for (var i = 1; i <= p.Count; i++)
        {
            var q = p[(origin + i) % p.Count];
            if (q.On) { target.LineTo(q.X, q.Y); continue; }
            var next = i == p.Count ? (from.X, from.Y, On: true) : p[(origin + i + 1) % p.Count];
            var to = next.On ? (next.X, next.Y) : Middle(q, next);
            target.QuadTo(q.X, q.Y, to.Item1, to.Item2);
            if (next.On) i++;
        }
        target.Close();
    }

    private static (double X, double Y) Middle((double X, double Y, bool On) a, (double X, double Y, bool On) b) =>
        ((a.X + b.X) / 2, (a.Y + b.Y) / 2);
}
