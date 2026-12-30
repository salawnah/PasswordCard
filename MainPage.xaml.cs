using PasswordCard.Card;

namespace PasswordCard;

public partial class MainPage : ContentPage
{
    private const string ThemeKey = "theme", CopiesKey = "copies";
    private readonly CardPreview _preview = new();
    private int _copies = SheetPdf.MaxCopies;
    private int _length = CardData.DefaultLength;

    public MainPage()
    {
        InitializeComponent();
        ChangedPicker.Date = DateTime.Today;
        Preview.Drawable = _preview;
        ThemePicker.ItemsSource = CardTheme.All.Select(t => t.Name).ToList();
        // The theme from last time, or the first one if there is none or it no longer exists.
        var saved = Preferences.Default.Get(ThemeKey, "");
        ThemePicker.SelectedIndex = Math.Max(0, Array.FindIndex(CardTheme.All, t => t.Name == saved));
        CopiesPicker.ItemsSource = Enumerable.Range(1, SheetPdf.MaxCopies).Select(n => n.ToString()).ToList();
        CopiesPicker.SelectedIndex = Math.Clamp(Preferences.Default.Get(CopiesKey, SheetPdf.MaxCopies), 1, SheetPdf.MaxCopies) - 1;
        // Not remembered between runs: it would leave the password's length on the computer.
        LengthPicker.ItemsSource = Enumerable.Range(CardData.MinLength, CardData.MaxLength - CardData.MinLength + 1).Select(n => n.ToString()).ToList();
        LengthPicker.SelectedIndex = CardData.DefaultLength - CardData.MinLength;
        Refresh();
#if WINDOWS
        AboutButton.IsVisible = true;
        AboutButton.Clicked += async (_, _) => await AboutDialog.ShowAsync(Window);
#endif
    }

    private void OnFormChanged(object? sender, TextChangedEventArgs e) => Refresh();

    private void OnDateSelected(object? sender, DateChangedEventArgs e) => Refresh();

    private void OnThemeChanged(object? sender, EventArgs e)
    {
        if (ThemePicker.SelectedIndex < 0) return;
        var theme = CardTheme.All[ThemePicker.SelectedIndex];
        ApplyTheme(theme);
        Preferences.Default.Set(ThemeKey, theme.Name);
    }

    private void OnCopiesChanged(object? sender, EventArgs e)
    {
        if (CopiesPicker.SelectedIndex < 0) return;
        _copies = CopiesPicker.SelectedIndex + 1;
        CopiesLabel.Text = $"You get {_copies} {(_copies == 1 ? "copy" : "copies")} on one A4 page, at credit card size.";
        Preferences.Default.Set(CopiesKey, _copies);
    }

    private void OnLengthChanged(object? sender, EventArgs e)
    {
        if (LengthPicker.SelectedIndex < 0) return;
        _length = LengthPicker.SelectedIndex + CardData.MinLength;
        PasswordEntry.Placeholder = $"Up to {_length} characters";
        Refresh();
    }

    /// <summary>Recolors the window and redraws the card.</summary>
    private void ApplyTheme(CardTheme theme)
    {
        static Color Opaque(uint rgb) => Color.FromUint(0xFF000000 | rgb);
        var resources = Application.Current!.Resources;
        resources["Ink"] = Opaque(theme.Ink);
        resources["Accent"] = Opaque(theme.Accent);
        resources["Paper"] = Opaque(theme.Paper);
        resources["Placeholder"] = Opaque(theme.Ink).WithAlpha(0.7f);
        _preview.Theme = theme;
        Preview.Invalidate();
    }

    private void OnShowChanged(object? sender, CheckedChangedEventArgs e)
    {
        PasswordEntry.IsPassword = !e.Value;
        _preview.Hidden = !e.Value;
        Preview.Invalidate();
    }

    /// <summary>Checks the form and redraws the card. Returns the card when it can be printed.</summary>
    private CardData? Refresh()
    {
        var (card, error) = CardData.Create(TitleEntry.Text, HintEntry.Text, PasswordEntry.Text, _length, ChangedPicker.Date, BlankEntry.Text);
        ErrorLabel.Text = error ?? "";
        ErrorLabel.IsVisible = error is not null;
        PrintButton.IsEnabled = CreateButton.IsEnabled = card is not null;
        if (card is not null)
        {
            _preview.Card = card;
            Preview.Invalidate();
        }
        return card;
    }

    private async void OnPrintClicked(object? sender, EventArgs e)
    {
        if (Refresh() is not { } card) return;
        PrintButton.IsEnabled = false;
        try
        {
            await CardPrinter.PrintAsync(Window, card, _preview.Theme, _copies);
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Couldn’t print", ex.Message, "OK");
        }
        finally
        {
            Refresh();
        }
    }

    private async void OnCreateClicked(object? sender, EventArgs e)
    {
        if (Refresh() is not { } card) return;
        CreateButton.IsEnabled = false;
        try
        {
            var path = await PdfFile.WriteAsync(SheetPdf.Create(card, _preview.Theme, _copies));
#if MACCATALYST
            // Opening a file on a Mac shows the share menu, so ask where to save it instead.
            if (!await PdfSaver.SaveAsync(path)) PdfFile.DeleteAll();
#else
            var opened = await Launcher.Default.OpenAsync(new OpenFileRequest("Password card", new ReadOnlyFile(path, "application/pdf")));
            if (!opened) await DisplayAlertAsync("Couldn’t open the PDF", "Install a PDF viewer, then try again.", "OK");
#endif
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Couldn’t create the PDF", ex.Message, "OK");
        }
        finally
        {
            CreateButton.IsEnabled = true;
        }
    }

    private async void OnShowFilesClicked(object? sender, EventArgs e)
    {
        try
        {
            if (!await PdfFile.ShowFolderAsync()) await DisplayAlertAsync("Couldn’t open the folder", FileSystem.CacheDirectory, "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Couldn’t open the folder", ex.Message, "OK");
        }
    }

    private void OnClearClicked(object? sender, EventArgs e)
    {
        TitleEntry.Text = HintEntry.Text = PasswordEntry.Text = BlankEntry.Text = "";
        LengthPicker.SelectedIndex = CardData.DefaultLength - CardData.MinLength;
        ChangedPicker.Date = DateTime.Today;
        ShowCheck.IsChecked = false;
        PdfFile.DeleteAll();
        Refresh();
    }
}
