using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using Avalonia.Threading;
using AsyncLab.Gui;
using AsyncLab.Gui.Controls;

namespace AsyncLab.Tests;

/// <summary>
/// Headless UI tests: the real MainWindow and BusyIndicator are created and driven by code.
/// [AvaloniaFact] runs each test on Avalonia's UI thread, like a real app.
/// </summary>
public class GuiTests
{
    [AvaloniaFact]   // TODO 13, 14
    public void BusyIndicator_BeginAndEnd_ToggleVisibilityState()
    {
        var indicator = new BusyIndicator();
        Assert.False(indicator.IsBusy);

        indicator.Begin("Working");
        Assert.True(indicator.IsBusy);
        Assert.True(indicator.IsIndeterminate);
        Assert.Equal("Working", indicator.Message);

        indicator.Progress = 40;
        Assert.Equal("40%", indicator.ProgressText);

        indicator.End();
        Assert.False(indicator.IsBusy);
    }

    [AvaloniaFact]   // TODO 13-19
    public async Task AsyncButton_KeepsUiResponsive_ShowsProgress_ThenHidesIndicator()
    {
        var window = new MainWindow();
        window.Show();
        var busy = window.FindControl<BusyIndicator>("Busy")!;
        var list = window.FindControl<ListBox>("CustomerList")!;
        var status = window.FindControl<TextBlock>("StatusText")!;
        var asyncButton = window.FindControl<Button>("AsyncButton")!;

        asyncButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

        // About 1 s into a ~2 s load: the indicator must be visible and part-way through.
        // The fact that THIS code is running at all proves the UI thread was not blocked.
        await PumpFor(TimeSpan.FromMilliseconds(1000));
        Assert.True(busy.IsBusy, "BusyIndicator should be visible during the load");
        Assert.False(busy.IsIndeterminate, "Bar should have switched to a real percentage");
        Assert.InRange(busy.Progress, 20, 80);
        Assert.False(asyncButton.IsEnabled, "Buttons are disabled during the load");

        await PumpUntil(() => !busy.IsBusy, TimeSpan.FromSeconds(5));

        Assert.False(busy.IsBusy);
        Assert.Equal(5, list.ItemCount);
        Assert.Contains("never froze", status.Text);
        Assert.True(asyncButton.IsEnabled);
    }

    [AvaloniaFact]   // TODO 17, 18
    public async Task CancelButton_StopsLoad_AndReportsCancelled()
    {
        var window = new MainWindow();
        window.Show();
        var busy = window.FindControl<BusyIndicator>("Busy")!;
        var status = window.FindControl<TextBlock>("StatusText")!;

        window.FindControl<Button>("AsyncButton")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        await PumpFor(TimeSpan.FromMilliseconds(600));
        window.FindControl<Button>("CancelButton")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

        await PumpUntil(() => !busy.IsBusy, TimeSpan.FromSeconds(3));

        Assert.False(busy.IsBusy);
        Assert.Equal("Cancelled by user.", status.Text);
    }

    [AvaloniaFact]   // TODO 17
    public async Task ErrorButton_ShowsErrorMessage_AndHidesIndicator()
    {
        var window = new MainWindow();
        window.Show();
        var busy = window.FindControl<BusyIndicator>("Busy")!;
        var status = window.FindControl<TextBlock>("StatusText")!;

        window.FindControl<Button>("ErrorButton")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        await PumpUntil(() => status.Text?.StartsWith("Error") == true, TimeSpan.FromSeconds(5));

        Assert.StartsWith("Error: Simulated failure", status.Text);
        Assert.False(busy.IsBusy);
    }

    // ---- helpers: let the UI thread keep processing its queue while the test "waits" ----
    private static async Task PumpFor(TimeSpan duration)
    {
        var end = DateTime.UtcNow + duration;
        while (DateTime.UtcNow < end)
        {
            await Task.Delay(25);
            Dispatcher.UIThread.RunJobs();
        }
    }

    private static async Task PumpUntil(Func<bool> condition, TimeSpan timeout)
    {
        var end = DateTime.UtcNow + timeout;
        while (!condition() && DateTime.UtcNow < end)
        {
            await Task.Delay(25);
            Dispatcher.UIThread.RunJobs();
        }
    }
}
