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
            Height = 890,
            MinimumWidth = 820,
            MinimumHeight = 640
        };
        window.Destroying += (_, _) => PdfFile.DeleteAll();
        return window;
    }
}
