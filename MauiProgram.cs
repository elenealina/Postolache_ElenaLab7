using Plugin.LocalNotification;

namespace Postolache_ElenaLab7;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>();

        builder.UseLocalNotification();

        return builder.Build();
    }
}
