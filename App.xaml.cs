namespace PasswordCard;

public partial class App : Application
{
    public App() => InitializeComponent();

    protected override Window CreateWindow(IActivationState? activationState)
    {
        PdfFile.DeleteAll();
        var window = new Window(new MainPage())
        {
            Title = "Password Card",
            Width = 1000,
            // Tall enough to show the whole form, down to the last button.
            Height = 1020,
            MinimumWidth = 820,
            MinimumHeight = 640
        };
#if WINDOWS
        window.Created += (_, _) => KeepOnScreen(window);
#endif
        window.Destroying += (_, _) => PdfFile.DeleteAll();
        return window;
    }

#if WINDOWS
    /// <summary>Shrinks and moves the window to fit above the taskbar on small screens. The form scrolls then.</summary>
    private static void KeepOnScreen(Window window)
    {
        if (window.Handler?.PlatformView is not Microsoft.UI.Xaml.Window { AppWindow: var app }) return;
        var area = Microsoft.UI.Windowing.DisplayArea.GetFromWindowId(app.Id, Microsoft.UI.Windowing.DisplayAreaFallback.Nearest).WorkArea;
        var width = Math.Min(app.Size.Width, area.Width);
        var height = Math.Min(app.Size.Height, area.Height);
        var x = Math.Clamp(app.Position.X, area.X, area.X + area.Width - width);
        var y = Math.Clamp(app.Position.Y, area.Y, area.Y + area.Height - height);
        app.MoveAndResize(new(x, y, width, height));
    }
#endif
}
