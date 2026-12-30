using System.Runtime.InteropServices;
using Foundation;
using ObjCRuntime;
using PasswordCard.Card;
using UIKit;

namespace PasswordCard;

/// <summary>Prints the sheet through the Mac print dialog, straight from memory. The app writes no file.</summary>
public static class CardPrinter
{
    public static Task PrintAsync(Window window, CardData card, CardTheme theme, int copies)
    {
        var done = new TaskCompletionSource();
        var info = UIPrintInfo.PrintInfo;
        info.JobName = "Password card";
        info.OutputType = UIPrintInfoOutputType.General;

        var controller = UIPrintInteractionController.SharedPrintController;
        controller.PrintInfo = info;
        controller.PrintingItem = NSData.FromArray(SheetPdf.Create(card, theme, copies));
        var shown = controller.Present(true, (_, _, error) =>
        {
            ClearPrintingItem(controller); // it holds a real password
            if (error is null) done.TrySetResult();
            else done.TrySetException(new NSErrorException(error));
        });
        if (!shown) throw new InvalidOperationException("Printing isn’t available on this computer.");
        return done.Task;
    }

    /// <summary>UIKit accepts nil here, but the .NET property throws on null, so this calls the setter directly.</summary>
    private static void ClearPrintingItem(UIPrintInteractionController controller)
    {
        SendMessage(controller.Handle, Selector.GetHandle("setPrintingItem:"), IntPtr.Zero);
        GC.KeepAlive(controller);
    }

    [DllImport("/usr/lib/libobjc.dylib", EntryPoint = "objc_msgSend")]
    private static extern void SendMessage(IntPtr receiver, IntPtr selector, IntPtr argument);
}
