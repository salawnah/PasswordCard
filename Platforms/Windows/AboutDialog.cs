using Xaml = Microsoft.UI.Xaml;
using Controls = Microsoft.UI.Xaml.Controls;

namespace PasswordCard;

/// <summary>The About dialog. On a Mac the system shows its own, with the text from Credits.rtf: keep the two the same.</summary>
public static class AboutDialog
{
    public static async Task ShowAsync(Window window)
    {
        var content = new Controls.StackPanel { Spacing = 12, MaxWidth = 420 };
        content.Children.Add(Text($"Version {AppInfo.Current.VersionString}"));
        content.Children.Add(Text("Makes a password card the size of a credit card. Fill in the form, pick a theme, then print it or save it as a PDF, with one to three copies on an A4 page."));
        content.Children.Add(Text("The app has no network code and never saves what you type, unless you save a PDF."));
        content.Children.Add(Group("Author",
            Text("Sameer Alawnah"),
            Link("sameer@alawnah.com", "mailto:sameer@alawnah.com"),
            Link("alawnah.com", "https://alawnah.com")));
        content.Children.Add(Group("Website and source code",
            Link("alawnah.com/pcard", "https://alawnah.com/pcard"),
            Link("github.com/salawnah/PasswordCard", "https://github.com/salawnah/PasswordCard")));
        content.Children.Add(Group("Built with help from", Text("Claude, by Anthropic")));
        content.Children.Add(Group("License", Text("Password Card is under the MIT License.")));
        var licenses = new Controls.HyperlinkButton { Content = "Open the license texts", Padding = new Xaml.Thickness(0, 2, 0, 2) };
        licenses.Click += async (_, _) => await Windows.System.Launcher.LaunchFolderPathAsync(Path.Combine(AppContext.BaseDirectory, "Licenses"));
        content.Children.Add(Group("Other components",
            Text(".NET and .NET MAUI: MIT License"),
            Text("Windows App SDK and Win2D: Microsoft license terms"),
            Text("WebView2: BSD-style license"),
            Text("JetBrains Mono font: SIL Open Font License 1.1"),
            licenses));
        content.Children.Add(Text("© 2026 Sameer Alawnah (alawnah.com)"));

        var dialog = new Controls.ContentDialog
        {
            XamlRoot = ((Xaml.Window)window.Handler!.PlatformView!).Content.XamlRoot,
            RequestedTheme = Xaml.ElementTheme.Light, // like the rest of the app
            Title = "About Password Card",
            Content = new Controls.ScrollViewer { Content = content },
            CloseButtonText = "Close",
            DefaultButton = Controls.ContentDialogButton.Close
        };
        await dialog.ShowAsync();
    }

    private static Controls.TextBlock Text(string text) => new() { Text = text, TextWrapping = Xaml.TextWrapping.Wrap };

    private static Controls.HyperlinkButton Link(string text, string address) =>
        new() { Content = text, NavigateUri = new Uri(address), Padding = new Xaml.Thickness(0, 2, 0, 2) };

    private static Controls.StackPanel Group(string heading, params Xaml.UIElement[] items)
    {
        var group = new Controls.StackPanel();
        var title = Text(heading);
        title.FontWeight = Microsoft.UI.Text.FontWeights.SemiBold;
        group.Children.Add(title);
        foreach (var item in items) group.Children.Add(item);
        return group;
    }
}
