using Microsoft.UI.Xaml.Printing;
using PasswordCard.Card;
using Windows.Graphics.Printing;
using Xaml = Microsoft.UI.Xaml;
using Media = Microsoft.UI.Xaml.Media;
using Point = Windows.Foundation.Point;

namespace PasswordCard;

/// <summary>Prints the sheet through the Windows print dialog. The app writes no file.</summary>
public static class CardPrinter
{
    private static PrintManager? _manager;
    private static PrintDocument? _document;
    private static IPrintDocumentSource? _source;

    public static async Task PrintAsync(Window window, CardData card, CardTheme theme, int copies)
    {
        if (!PrintManager.IsSupported()) throw new InvalidOperationException("Printing isn’t available on this computer.");

        var handle = WinRT.Interop.WindowNative.GetWindowHandle((Xaml.Window)window.Handler!.PlatformView!);
        if (_manager is null)
        {
            _manager = PrintManagerInterop.GetForWindow(handle);
            _manager.PrintTaskRequested += OnPrintTaskRequested;
        }

        var page = new XamlSurface(SheetPdf.PageWidth, SheetPdf.PageHeight);
        SheetPdf.Draw(page, card, theme, copies);

        var document = new PrintDocument();
        document.Paginate += (_, _) => document.SetPreviewPageCount(1, PreviewPageCountType.Final);
        document.GetPreviewPage += (_, e) => document.SetPreviewPage(e.PageNumber, page.Canvas);
        document.AddPages += (_, _) =>
        {
            document.AddPage(page.Canvas);
            document.AddPagesComplete();
        };
        _document = document;
        _source = document.DocumentSource;
        await PrintManagerInterop.ShowPrintUIForWindowAsync(handle);
    }

    private static void OnPrintTaskRequested(PrintManager sender, PrintTaskRequestedEventArgs args)
    {
        if (_source is not { } source) return;
        var task = args.Request.CreatePrintTask("Password card", request => request.SetSource(source));
        task.Options.MediaSize = PrintMediaSize.IsoA4;
        task.Options.Orientation = PrintOrientation.Portrait;
        // The page holds a real password, so let go of it once the dialog is done.
        task.Completed += (_, _) =>
        {
            if (_source != source) return;
            _source = null;
            _document = null;
        };
    }

    /// <summary>A page of XAML shapes at true size. Coordinates are millimetres from the top left.</summary>
    private sealed class XamlSurface(double widthMm, double heightMm) : ICardSurface
    {
        private const double UnitsPerMm = 96 / 25.4;

        public Xaml.Controls.Canvas Canvas { get; } = new() { Width = widthMm * UnitsPerMm, Height = heightMm * UnitsPerMm };

        public void Fill(Outline outline, uint rgb) =>
            Canvas.Children.Add(new Xaml.Shapes.Path { Data = ToGeometry(outline), Fill = Brush(rgb) });

        public void Stroke(Outline outline, uint rgb, double width, bool dashed = false)
        {
            var path = new Xaml.Shapes.Path { Data = ToGeometry(outline), Stroke = Brush(rgb), StrokeThickness = width * UnitsPerMm };
            // Dashes are counted in line widths. These match the PDF: 3 points on, 2 off.
            if (dashed) path.StrokeDashArray = [3 * 25.4 / 72 / width, 2 * 25.4 / 72 / width];
            Canvas.Children.Add(path);
        }

        private static Media.SolidColorBrush Brush(uint rgb) =>
            new(Windows.UI.Color.FromArgb(255, (byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb));

        private static Point P(double x, double y) => new(x * UnitsPerMm, y * UnitsPerMm);

        private static Media.PathGeometry ToGeometry(Outline outline)
        {
            var geometry = new Media.PathGeometry { FillRule = Media.FillRule.Nonzero };
            var figure = new Media.PathFigure();
            foreach (var s in outline.Segments)
            {
                switch (s.Kind)
                {
                    case SegmentKind.Move:
                        figure = new Media.PathFigure { StartPoint = P(s.X1, s.Y1) };
                        geometry.Figures.Add(figure);
                        break;
                    case SegmentKind.Line:
                        figure.Segments.Add(new Media.LineSegment { Point = P(s.X1, s.Y1) });
                        break;
                    case SegmentKind.Quad:
                        figure.Segments.Add(new Media.QuadraticBezierSegment { Point1 = P(s.X1, s.Y1), Point2 = P(s.X2, s.Y2) });
                        break;
                    case SegmentKind.Cubic:
                        figure.Segments.Add(new Media.BezierSegment { Point1 = P(s.X1, s.Y1), Point2 = P(s.X2, s.Y2), Point3 = P(s.X3, s.Y3) });
                        break;
                    case SegmentKind.Close:
                        figure.IsClosed = true;
                        break;
                }
            }
            return geometry;
        }
    }
}
