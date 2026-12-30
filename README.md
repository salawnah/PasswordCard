# Password Card

A .NET MAUI app for Windows and Mac. Fill in the form, then print it or make a PDF: one A4 page with one, two or three copies of the same card, each at credit card size (85.6 × 54 mm). Choose how many boxes the card has, from 4 to 36, to suit your password. Pick a theme to change the colors and the picture.

**Website:** [alawnah.com/pcard](https://alawnah.com/pcard), where you can try the card and download the app.

> **This is not a password manager.** Password Card only helps you keep a password offline, on a printed card. It doesn’t store, fill in, sync or recover your passwords. Anyone who finds the card can read what’s on it, so keep it somewhere safe and leave a few boxes empty for characters you memorize.

## Screenshots

The passwords in these pictures are fake.

<img src="docs/screenshots/sunset.png" width="600" alt="The form on the left and a preview of the card on the right, in the Sunset theme. Boxes 3 and 8 of the password are left empty.">

| Ocean, 12 boxes | City night, 36 boxes |
|---|---|
| <img src="docs/screenshots/ocean.png" width="400" alt="The app in the Ocean theme, with a card of 12 boxes in one row."> | <img src="docs/screenshots/city-night.png" width="400" alt="The app in the City night theme, with a card of 36 boxes in three rows."> |

## Run it on Windows

1. Install the .NET 10 SDK, or Visual Studio 2026 with the ".NET Multi-platform App UI development" workload.
2. In a terminal, inside this folder:

```
dotnet workload install maui
dotnet run -f net10.0-windows10.0.19041.0
```

Or open `PasswordCard.csproj` in Visual Studio and press F5.

## Make a Windows installer

Install Inno Setup 6, then:

```
powershell -ExecutionPolicy Bypass -File installer\build.ps1
```

The installer goes to `installer/output`, which Git ignores. Attach it to a new release on GitHub; finished versions are on the [Releases page](https://github.com/salawnah/PasswordCard/releases). It contains everything the app needs, including .NET and the font.

The icon is `Resources/AppIcon/appicon.svg`. After changing it, run `installer\make-icons.ps1` the same way, then build again.

## Run it on a Mac

Install the .NET 10 SDK and Xcode (the full app, not only the Command Line Tools), open Xcode once to finish its setup, then:

```
sudo dotnet workload install maui-maccatalyst
dotnet build -t:Run -f net10.0-maccatalyst
```

## Privacy

- The app has no network code and never saves what you type. It remembers only the theme and the number of copies you picked.
- **Print** opens the system print dialog and the app writes no file. The system’s print queue, and some printers, may keep the job for a while.
- The PDF is a temporary file. The app tries to delete it when you clear the form, make another PDF, or close or reopen the app. This is best effort: a crash, or a viewer that still has the PDF open, can leave it behind until the app next starts, or longer. **Show temporary files** opens its folder, so you can check.
- A copy you save, from the save dialog on a Mac or from the PDF viewer on Windows, is yours to delete.

## Where things are

| File | What it does |
|---|---|
| `MainPage.xaml`, `MainPage.xaml.cs` | The form |
| `Card/CardData.cs` | Form checks and limits |
| `Card/CardRenderer.cs` | The card layout: text and boxes |
| `Card/CardTheme.cs` | The themes: colors and front pictures |
| `Card/SheetPdf.cs` | The A4 page and where the copies go |
| `Platforms/*/CardPrinter.cs` | Printing on Windows and Mac |
| `Platforms/MacCatalyst/PdfSaver.cs` | The save dialog for the PDF on a Mac |
| `Platforms/MacCatalyst/Entitlements.plist` | What the Mac sandbox lets the app do, such as print and save files |
| `Platforms/Windows/AboutDialog.cs`, `Platforms/MacCatalyst/Credits.rtf` | The About text on Windows and Mac: keep the two the same |
| `Card/CardFont.cs`, `Card/PdfPage.cs` | Letter shapes and PDF writing |
| `Licenses/` | License texts of the other components, copied into the app |

## Credits

Made by Sameer Alawnah ([alawnah.com](https://alawnah.com)), with help from [Claude](https://claude.com), by Anthropic.

## License

Password Card is under the [MIT License](LICENSE), © 2026 Sameer Alawnah ([alawnah.com](https://alawnah.com)).

That license doesn’t cover the other components in the app, which keep their own:

| Component | License |
|---|---|
| .NET, .NET MAUI, .NET for Mac Catalyst | MIT |
| JetBrains Mono NL font | SIL Open Font License 1.1 (`Resources/JetBrainsMono-OFL.txt`) |
| Windows App SDK, Win2D (Windows only) | Microsoft license terms |
| WebView2 (Windows only) | BSD-style |

Their texts are in `Licenses/`.
