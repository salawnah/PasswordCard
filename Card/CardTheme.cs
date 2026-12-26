namespace PasswordCard.Card;

/// <summary>
/// The colors and front picture of a card. The layout is the same in every theme.
/// Pictures use the design's units (972 × 612) and must stay inside them: the PDF does not crop.
/// </summary>
/// <param name="Ink">Text and password characters.</param>
/// <param name="Accent">Labels, box outlines, dots and buttons.</param>
/// <param name="Paper">Background of the card's back and of the form.</param>
public sealed record CardTheme(string Name, uint Ink, uint Accent, uint Paper, Action<Action<uint, Outline>> DrawPicture)
{
    private const double Width = CardRenderer.Width, Height = CardRenderer.Height;

    public static CardTheme[] All { get; } =
    [
        new("Sunset", 0x4A1533, 0x9A2440, 0xFCE6DA, Sunset),
        new("Ocean", 0x0B2B45, 0x0F5E8C, 0xE1F1F6, Ocean),
        new("Forest", 0x16301F, 0x2B6A45, 0xE9F2DF, Forest),
        new("City night", 0x1E1B4B, 0x5140A8, 0xE9E7F8, CityNight),
        new("Desert", 0x3F2412, 0xA0480F, 0xFBEBCB, Desert),
        new("Snowy peaks", 0x1F2D3A, 0x4A6178, 0xEDF1F5, SnowyPeaks),
        new("Space", 0x06302F, 0x0B6E6B, 0xDDF2EE, Space),
        new("Balloons", 0x3B2A00, 0x7A5C00, 0xFFF6CC, Balloons),
        new("Tulips", 0x4A0F33, 0xB0256B, 0xFDE7F1, Tulips),
        new("Mosaic", 0x1C1C1C, 0x444444, 0xF1EFEB, Mosaic)
    ];

    private static void Sunset(Action<uint, Outline> fill)
    {
        fill(0xF9CDB0, Outline.Rect(0, 0, Width, Height));
        fill(0xFFF1E4, Outline.Circle(700, 196, 118));
        fill(0xEE8A63, Outline.Polygon(0, 250, 96, 250, 146, 300, 214, 300, 284, 230, 372, 230, 452, 310, 520, 310, 570, 260,
            640, 260, 730, 350, 800, 350, 870, 280, 972, 280, 972, 612, 0, 612));
        fill(0xD64B3C, Outline.Polygon(0, 372, 60, 372, 120, 312, 206, 312, 306, 412, 372, 412, 432, 352, 530, 352, 590, 412,
            650, 412, 740, 322, 822, 322, 892, 392, 972, 392, 972, 612, 0, 612));
        fill(0x9A2440, Outline.Polygon(0, 420, 130, 420, 200, 490, 262, 490, 342, 410, 430, 410, 500, 480, 590, 480, 650, 420,
            700, 420, 770, 490, 840, 490, 910, 420, 972, 420, 972, 612, 0, 612));
        fill(0x4A1533, Outline.Polygon(0, 540, 70, 540, 120, 490, 190, 490, 260, 560, 350, 560, 400, 510, 470, 510, 520, 560,
            610, 560, 690, 480, 760, 480, 840, 560, 900, 560, 940, 520, 972, 520, 972, 612, 0, 612));
    }

    private static void Ocean(Action<uint, Outline> fill)
    {
        // A band of water from a wavy top edge down to the bottom of the card.
        static Outline Wave(double top, double swell, int curves)
        {
            var o = new Outline().MoveTo(0, top);
            var step = Width / curves;
            for (var i = 0; i < curves; i++)
            {
                double x = i * step, y = i % 2 == 0 ? top - swell : top + swell;
                o.CubicTo(x + step * 0.36, y, x + step * 0.64, y, x + step, top);
            }
            return o.LineTo(Width, Height).LineTo(0, Height).Close();
        }

        fill(0xBFE3EC, Outline.Rect(0, 0, Width, Height));
        fill(0xFFF6DC, Outline.Circle(700, 176, 104));
        fill(0x6DBBD0, Wave(330, 26, 6));
        fill(0xFFFFFF, Outline.Polygon(290, 150, 290, 338, 176, 338));
        fill(0xF2795C, Outline.Polygon(304, 186, 304, 338, 388, 338));
        fill(0x0B2B45, Outline.Polygon(164, 352, 400, 352, 362, 420, 204, 420));
        fill(0x2F8DB3, Wave(400, 34, 5));
        fill(0x0F5E8C, Wave(474, 30, 7));
        fill(0x0B2B45, Wave(548, 26, 4));
    }

    private static void Forest(Action<uint, Outline> fill)
    {
        void Pines(uint rgb, double ground, double width, double height, params double[] centers)
        {
            fill(rgb, Outline.Rect(0, ground, Width, Height - ground));
            foreach (var x in centers)
            {
                double w = width / 2, top = ground - height;
                fill(rgb, Outline.Polygon(
                    x, top, x + w * 0.55, top + height * 0.36, x + w * 0.28, top + height * 0.36,
                    x + w * 0.78, top + height * 0.66, x + w * 0.42, top + height * 0.66, x + w, ground,
                    x - w, ground, x - w * 0.42, top + height * 0.66, x - w * 0.78, top + height * 0.66,
                    x - w * 0.28, top + height * 0.36, x - w * 0.55, top + height * 0.36));
            }
        }

        fill(0xD8EBC8, Outline.Rect(0, 0, Width, Height));
        fill(0xFFF8DF, Outline.Circle(680, 180, 108));
        fill(0xA9CF9B, Outline.Polygon(0, 330, 190, 190, 400, 340, 560, 250, 760, 370, 890, 280, 972, 330, 972, 612, 0, 612));
        Pines(0x6FA874, 440, 110, 170, 60, 170, 268, 392, 498, 610, 716, 820, 912);
        Pines(0x2B6A45, 520, 150, 220, 90, 236, 440, 572, 780, 892);
        Pines(0x16301F, 580, 190, 270, 100, 330, 672, 872);
    }

    private static void CityNight(Action<uint, Outline> fill)
    {
        const uint sky = 0x2B2766, light = 0xFFD98A;

        fill(sky, Outline.Rect(0, 0, Width, Height));
        fill(0xFFF3D1, Outline.Circle(720, 160, 92));
        fill(sky, Outline.Circle(762, 134, 80));
        double[] stars = [80, 90, 5, 190, 170, 4, 270, 60, 6, 380, 140, 4, 470, 80, 5, 560, 190, 4, 590, 50, 4, 880, 70, 5, 900, 230, 4, 130, 250, 4];
        for (var i = 0; i < stars.Length; i += 3) fill(0xFFF3D1, Outline.Circle(stars[i], stars[i + 1], stars[i + 2]));

        fill(0x5140A8, Outline.Polygon(0, 360, 90, 360, 90, 290, 190, 290, 190, 390, 280, 390, 280, 250, 370, 250, 370, 350,
            480, 350, 480, 300, 570, 300, 570, 400, 660, 400, 660, 310, 760, 310, 760, 370, 860, 370, 860, 300, 972, 300, 972, 612, 0, 612));
        fill(0x37308A, Outline.Polygon(0, 440, 60, 440, 60, 390, 160, 390, 160, 460, 240, 460, 240, 370, 340, 370, 340, 450,
            430, 450, 430, 400, 540, 400, 540, 470, 620, 470, 620, 380, 720, 380, 720, 450, 810, 450, 810, 400, 920, 400, 920, 460, 972, 460, 972, 612, 0, 612));
        fill(0x15123A, Outline.Polygon(0, 520, 110, 520, 110, 460, 220, 460, 220, 540, 310, 540, 310, 480, 410, 480, 410, 530,
            500, 530, 500, 470, 610, 470, 610, 550, 700, 550, 700, 490, 800, 490, 800, 530, 880, 530, 880, 480, 972, 480, 972, 612, 0, 612));

        double[] windows = [112, 314, 150, 314, 112, 350, 302, 276, 336, 312, 504, 326, 684, 338, 722, 338, 884, 326, 926, 326, 926, 362,
            84, 414, 122, 414, 262, 396, 300, 432, 456, 424, 494, 424, 644, 406, 682, 442, 834, 426, 872, 426,
            134, 486, 172, 486, 172, 522, 334, 506, 372, 542, 524, 496, 562, 496, 524, 532, 726, 516, 764, 552, 904, 506, 38, 548];
        for (var i = 0; i < windows.Length; i += 2) fill(light, Outline.Rect(windows[i], windows[i + 1], 14, 18));
    }

    private static void Desert(Action<uint, Outline> fill)
    {
        void Cactus(uint rgb, double x, double ground, double size)
        {
            void Part(double left, double top, double w, double h) =>
                fill(rgb, Outline.RoundRect(x + left * size, ground - top * size, w * size, h * size, Math.Min(w, h) * size / 2));
            Part(-17, 230, 34, 250);
            Part(-74, 120, 74, 26);
            Part(-74, 172, 26, 78);
            Part(0, 146, 74, 26);
            Part(48, 206, 26, 86);
        }

        fill(0xFBDD9B, Outline.Rect(0, 0, Width, Height));
        fill(0xFFF7DE, Outline.Circle(660, 170, 100));
        fill(0xE9A94F, Outline.Polygon(0, 330, 70, 330, 100, 240, 270, 240, 300, 330, 560, 330, 580, 280, 700, 280, 720, 330, 972, 330, 972, 612, 0, 612));
        fill(0xD98236, new Outline().MoveTo(0, 400).CubicTo(200, 310, 380, 330, 560, 400).CubicTo(700, 450, 840, 420, 972, 360)
            .LineTo(Width, Height).LineTo(0, Height).Close());
        Cactus(0x5E7A3A, 800, 440, 0.7);
        fill(0xA0480F, new Outline().MoveTo(0, 490).CubicTo(220, 520, 420, 470, 600, 440).CubicTo(760, 414, 880, 430, 972, 470)
            .LineTo(Width, Height).LineTo(0, Height).Close());
        Cactus(0x34502B, 230, 550, 1.15);
        fill(0x3F2412, new Outline().MoveTo(0, 540).CubicTo(240, 510, 460, 590, 972, 550)
            .LineTo(Width, Height).LineTo(0, Height).Close());
    }

    private static void SnowyPeaks(Action<uint, Outline> fill)
    {
        // A mountain with a jagged snow cap. Half is how far it spreads to each side of the peak.
        void Peak(uint rock, double x, double top, double half, double ground)
        {
            fill(rock, Outline.Polygon(x, top, x + half, ground, x - half, ground));
            double cap = (ground - top) * 0.34, edge = half * 0.34;
            fill(0xFFFFFF, Outline.Polygon(x, top, x + edge, top + cap, x + edge * 0.45, top + cap * 0.8, x + edge * 0.1, top + cap * 1.25,
                x - edge * 0.35, top + cap * 0.82, x - edge, top + cap));
        }

        fill(0xC9D8E6, Outline.Rect(0, 0, Width, Height));
        fill(0xF7FAFC, Outline.Circle(770, 140, 76));
        Peak(0x9DB2C6, 210, 190, 200, 500);
        Peak(0x9DB2C6, 700, 210, 220, 500);
        Peak(0x6F8AA3, 440, 110, 290, 520);
        Peak(0x4A6178, 780, 270, 180, 540);
        Peak(0x4A6178, 170, 300, 160, 540);
        fill(0xFFFFFF, new Outline().MoveTo(0, 470).CubicTo(220, 420, 420, 520, 620, 490).CubicTo(760, 470, 860, 450, 972, 480)
            .LineTo(Width, Height).LineTo(0, Height).Close());
        fill(0xD5E1EC, new Outline().MoveTo(0, 560).CubicTo(280, 500, 560, 520, 972, 570)
            .LineTo(Width, Height).LineTo(0, Height).Close());
        double[] flakes = [60, 80, 6, 150, 150, 5, 250, 60, 7, 340, 130, 5, 540, 60, 6, 610, 150, 5, 890, 70, 6, 920, 210, 5, 60, 250, 5, 570, 250, 6];
        for (var i = 0; i < flakes.Length; i += 3) fill(0xFFFFFF, Outline.Circle(flakes[i], flakes[i + 1], flakes[i + 2]));
    }

    private static void Space(Action<uint, Outline> fill)
    {
        // A tilted planet ring, or part of one. Angles 0 to π are the side nearest us.
        static Outline Ring(double x, double y, double from, double sweep)
        {
            const int steps = 80;
            const double tilt = -0.32;
            var points = new List<double>();
            void Add(double t, double rx, double ry)
            {
                double a = Math.Cos(t) * rx, b = Math.Sin(t) * ry;
                points.Add(x + a * Math.Cos(tilt) - b * Math.Sin(tilt));
                points.Add(y + a * Math.Sin(tilt) + b * Math.Cos(tilt));
            }
            for (var i = 0; i <= steps; i++) Add(from + sweep * i / steps, 270, 74);
            for (var i = steps; i >= 0; i--) Add(from + sweep * i / steps, 206, 46);
            return Outline.Polygon([.. points]);
        }

        fill(0x06302F, Outline.Rect(0, 0, Width, Height));
        double[] stars = [70, 90, 5, 160, 210, 4, 240, 70, 4, 330, 160, 6, 90, 360, 4, 210, 470, 5, 60, 540, 4, 350, 560, 4, 470, 70, 5, 520, 540, 5,
            640, 60, 4, 900, 90, 6, 930, 260, 4, 700, 560, 4, 910, 440, 5, 430, 250, 4, 300, 330, 4];
        for (var i = 0; i < stars.Length; i += 3) fill(0xE8FBF4, Outline.Circle(stars[i], stars[i + 1], stars[i + 2]));

        fill(0xF6C667, Ring(630, 320, Math.PI / 2, 2 * Math.PI)); // its join is covered by the near half below
        fill(0x1FA39A, Outline.Circle(630, 320, 156));
        fill(0x0B6E6B, Outline.Circle(570, 270, 30));
        fill(0x0B6E6B, Outline.Circle(700, 250, 20));
        fill(0x0B6E6B, Outline.Circle(660, 420, 26));
        fill(0xF6C667, Ring(630, 320, 0, Math.PI));

        fill(0xF08A6B, Outline.Circle(200, 330, 62));
        fill(0xD0644A, Outline.Circle(180, 312, 14));
        fill(0xD0644A, Outline.Circle(222, 350, 10));
        fill(0xCDEBE2, Outline.Circle(400, 130, 26));
    }

    private static void Balloons(Action<uint, Outline> fill)
    {
        void Balloon(uint main, uint stripe, double x, double y, double r)
        {
            // Drawn around 0,0 with radius 1, then placed.
            var envelope = new Outline().MoveTo(-1, 0).CubicTo(-1, -0.55, -0.55, -1, 0, -1).CubicTo(0.55, -1, 1, -0.55, 1, 0)
                .CubicTo(1, 0.6, 0.4, 0.95, 0.24, 1.35).LineTo(-0.24, 1.35).CubicTo(-0.4, 0.95, -1, 0.6, -1, 0).Close();
            fill(main, envelope.Place(x, y, r, r));
            fill(stripe, envelope.Place(x, y, r * 0.62, r));
            fill(main, envelope.Place(x, y, r * 0.24, r));
            fill(0x3B2A00, Outline.Rect(x - r * 0.2, y + r * 1.35, r * 0.04, r * 0.3));
            fill(0x3B2A00, Outline.Rect(x + r * 0.16, y + r * 1.35, r * 0.04, r * 0.3));
            fill(0x8A5A2B, Outline.RoundRect(x - r * 0.22, y + r * 1.62, r * 0.44, r * 0.3, r * 0.06));
        }
        void Cloud(double x, double y, double size)
        {
            fill(0xFFFFFF, Outline.RoundRect(x - 90 * size, y - 20 * size, 180 * size, 44 * size, 22 * size));
            fill(0xFFFFFF, Outline.Circle(x - 28 * size, y - 22 * size, 36 * size));
            fill(0xFFFFFF, Outline.Circle(x + 26 * size, y - 14 * size, 28 * size));
        }

        fill(0xA9DDF0, Outline.Rect(0, 0, Width, Height));
        Cloud(130, 120, 0.9);
        Cloud(560, 90, 0.7);
        Cloud(830, 380, 1);
        fill(0xF3D55B, new Outline().MoveTo(0, 510).CubicTo(200, 440, 420, 450, 600, 510).CubicTo(740, 550, 860, 500, 972, 470)
            .LineTo(Width, Height).LineTo(0, Height).Close());
        fill(0xC99A12, new Outline().MoveTo(0, 570).CubicTo(260, 590, 560, 520, 972, 560)
            .LineTo(Width, Height).LineTo(0, Height).Close());
        Balloon(0xE4572E, 0xFFE08A, 340, 200, 130);
        Balloon(0x2E86AB, 0xF7F3E3, 720, 170, 92);
        Balloon(0x7B4B94, 0xF6A6B2, 140, 330, 58);
    }

    private static void Tulips(Action<uint, Outline> fill)
    {
        void Tulip(uint petal, uint middle, double x, double top, double size)
        {
            fill(0x3F7D4E, Outline.Rect(x - 5 * size, top + 80 * size, 10 * size, Height - top - 80 * size));
            var leaf = new Outline().MoveTo(0, 230).CubicTo(10, 170, 30, 140, 62, 120).CubicTo(60, 170, 40, 210, 0, 250).Close();
            fill(0x3F7D4E, leaf.Place(x, top, size, size));
            fill(0x3F7D4E, leaf.Place(x, top, -size, size));
            fill(petal, new Outline().MoveTo(-46, 0).LineTo(-20, 28).LineTo(0, -8).LineTo(20, 28).LineTo(46, 0)
                .CubicTo(56, 60, 36, 96, 0, 96).CubicTo(-36, 96, -56, 60, -46, 0).Close().Place(x, top, size, size));
            fill(middle, new Outline().MoveTo(0, -8).CubicTo(30, 24, 30, 70, 0, 96).CubicTo(-30, 70, -30, 24, 0, -8).Close().Place(x, top, size, size));
        }

        fill(0xFBD3E3, Outline.Rect(0, 0, Width, Height));
        fill(0xFFF5EC, Outline.Circle(720, 150, 92));
        fill(0xBFD9A6, new Outline().MoveTo(0, 400).CubicTo(240, 310, 480, 340, 640, 390).CubicTo(760, 420, 880, 380, 972, 350)
            .LineTo(Width, Height).LineTo(0, Height).Close());
        fill(0x8DBB7F, new Outline().MoveTo(0, 480).CubicTo(300, 440, 640, 500, 972, 450)
            .LineTo(Width, Height).LineTo(0, Height).Close());
        double[] far = [70, 320, 210, 290, 350, 310, 500, 300, 640, 325, 780, 300, 910, 315];
        for (var i = 0; i < far.Length; i += 2) Tulip(0xF08DB2, 0xF7B4CD, far[i], far[i + 1], 0.62);
        Tulip(0xB0256B, 0xD4508E, 130, 330, 1.1);
        Tulip(0xF4B23F, 0xFAD07C, 285, 355, 1);
        Tulip(0xD93A4A, 0xEE6C74, 430, 320, 1.15);
        Tulip(0x7A2E83, 0x9F55A8, 580, 360, 1);
        Tulip(0xB0256B, 0xD4508E, 720, 335, 1.1);
        Tulip(0xF4B23F, 0xFAD07C, 865, 345, 1.05);
    }

    private static void Mosaic(Action<uint, Outline> fill)
    {
        const double w = Width / 6, h = Height / 4;
        const uint black = 0x1C1C1C, cream = 0xF1E9DA, red = 0xD8432F, blue = 0x2459A6, yellow = 0xF2B632, green = 0x2F8F6B;
        var quarter = new Outline().MoveTo(0, 0).LineTo(1, 0).CubicTo(1, 0.55228, 0.55228, 1, 0, 1).Close();
        var half = new Outline().MoveTo(-1, 0).LineTo(1, 0).CubicTo(1, 0.55228, 0.55228, 1, 0, 1).CubicTo(-0.55228, 1, -1, 0.55228, -1, 0).Close();
        // Shapes: q w e r = quarter circle from each corner, o = circle, / = triangle, H = two half circles, . = plain.
        const string shapes = "qo/wHr" + "eHr.oq" + "o/qwe/" + "rwHo/e";
        uint[] back = [cream, blue, yellow, black, cream, red, green, cream, red, yellow, black, cream,
            yellow, black, cream, green, cream, blue, cream, red, blue, cream, green, black];
        uint[] front = [red, yellow, black, cream, blue, cream, cream, black, cream, yellow, yellow, green,
            black, green, blue, cream, red, yellow, blue, cream, yellow, black, cream, red];

        for (var i = 0; i < shapes.Length; i++)
        {
            double x = i % 6 * w, y = i / 6 * h;
            // Each background runs slightly under the next tiles, so no gaps show between them.
            fill(back[i], Outline.Rect(x, y, Math.Min(w + 2, Width - x), Math.Min(h + 2, Height - y)));
        }
        for (var i = 0; i < shapes.Length; i++)
        {
            double x = i % 6 * w, y = i / 6 * h;
            switch (shapes[i])
            {
                case 'q': fill(front[i], quarter.Place(x, y, w, h)); break;
                case 'w': fill(front[i], quarter.Place(x + w, y, -w, h)); break;
                case 'e': fill(front[i], quarter.Place(x, y + h, w, -h)); break;
                case 'r': fill(front[i], quarter.Place(x + w, y + h, -w, -h)); break;
                case 'o': fill(front[i], Outline.Circle(x + w / 2, y + h / 2, 52)); break;
                case '/': fill(front[i], Outline.Polygon(x, y + h, x + w, y, x + w, y + h)); break;
                case 'H':
                    fill(front[i], half.Place(x + w / 2, y, w / 2, h / 2));
                    fill(front[i], half.Place(x + w / 2, y + h / 2, w / 2, h / 2));
                    break;
            }
        }
    }
}
