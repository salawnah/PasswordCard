using Foundation;
using UIKit;

namespace PasswordCard;

/// <summary>Asks where to save the PDF and puts a copy there.</summary>
public static class PdfSaver
{
    /// <summary>Returns false if the person cancels.</summary>
    public static async Task<bool> SaveAsync(string path)
    {
        var parent = Platform.GetCurrentUIViewController()
            ?? throw new InvalidOperationException("The app window isn’t ready.");
        var done = new TaskCompletionSource<bool>();
        using var url = NSUrl.FromFilename(path);
        using var picker = new UIDocumentPickerViewController(new[] { url }, asCopy: true);
        picker.DidPickDocumentAtUrls += (_, _) => done.TrySetResult(true);
        picker.WasCancelled += (_, _) => done.TrySetResult(false);
        parent.PresentViewController(picker, true, null);
        return await done.Task;
    }
}
