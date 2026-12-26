namespace PasswordCard;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("JetBrainsMonoNL-Regular.ttf", "MonoRegular");
                fonts.AddFont("JetBrainsMonoNL-Bold.ttf", "MonoBold");
            });
        return builder.Build();
    }
}
