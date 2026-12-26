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
