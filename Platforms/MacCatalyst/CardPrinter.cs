using Foundation;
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
            controller.PrintingItem = null!; // it holds a real password
            if (error is null) done.TrySetResult();
            else done.TrySetException(new NSErrorException(error));
        });
        if (!shown) throw new InvalidOperationException("Printing isn’t available on this computer.");
        return done.Task;
    }
}
