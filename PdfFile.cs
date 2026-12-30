namespace PasswordCard;

/// <summary>The PDF holds a real password, so it lives in the app's cache only while the app is open.</summary>
public static class PdfFile
{
    private const string Prefix = "password-card-";

    public static async Task<string> WriteAsync(byte[] pdf)
    {
        DeleteAll();
        var path = Path.Combine(FileSystem.CacheDirectory, $"{Prefix}{DateTime.Now:HHmmss}.pdf");
        await File.WriteAllBytesAsync(path, pdf);
        return path;
    }

    /// <summary>Opens the folder with the temporary PDF in Finder or File Explorer. Returns false if it can't.</summary>
    public static async Task<bool> ShowFolderAsync()
    {
        var folder = Directory.CreateDirectory(FileSystem.CacheDirectory).FullName;
#if MACCATALYST
        using var url = Foundation.NSUrl.CreateFileUrl(folder, true, null);
        return await UIKit.UIApplication.SharedApplication.OpenUrlAsync(url, new UIKit.UIApplicationOpenUrlOptions());
#elif WINDOWS
        return await Windows.System.Launcher.LaunchFolderPathAsync(folder);
#else
        return await Task.FromResult(false);
#endif
    }

    public static void DeleteAll()
    {
        if (!Directory.Exists(FileSystem.CacheDirectory)) return;
        foreach (var file in Directory.EnumerateFiles(FileSystem.CacheDirectory, Prefix + "*.pdf"))
        {
            try { File.Delete(file); }
            catch (IOException) { /* still open in the PDF viewer: removed next time the app starts */ }
            catch (UnauthorizedAccessException) { }
        }
    }
}
