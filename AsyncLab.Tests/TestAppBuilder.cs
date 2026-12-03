using Avalonia;
using Avalonia.Headless;
using AsyncLab.Tests;

// Boots Avalonia WITHOUT a real window or screen ("headless") so UI tests can run anywhere,
// including CI servers and machines where screen capture is blocked.
[assembly: AvaloniaTestApplication(typeof(TestAppBuilder))]

namespace AsyncLab.Tests;

public static class TestAppBuilder
{
    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<AsyncLab.Gui.App>()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions());
}
