using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using AsyncLab.Core;

namespace AsyncLab.Gui;

/// <summary>
/// The lab's main window. Three buttons demonstrate three behaviours:
///   Load (blocking)       -> the UI FREEZES (the problem)
///   Load (async)          -> the UI stays responsive, the BusyIndicator updates live (the fix)
///   Load (async, fails)   -> an exception is caught and reported cleanly
/// plus Cancel, which aborts a running async load.
///
/// STUDENT EDITION - TODO 15 to TODO 19 live in this file. Finish TODOs 1 to 14 first.
/// </summary>
public partial class MainWindow : Window
{
    private readonly CustomerService _service = new();

    // Used from TODO 17. The pragma hides the "never used" warning until then; delete it afterwards.
#pragma warning disable CS0169
    private CancellationTokenSource? _cts;
#pragma warning restore CS0169

    public MainWindow()
    {
        InitializeComponent();

        // TODO 15 - EVENTS: wire the service's events to the user control.
        //   OperationStarted   -> call Busy.Begin("Loading customers...")
        //   ProgressChanged    -> OnProgressChanged  (method below)
        //   OperationCompleted -> OnOperationCompleted (method below)
        // The service knows nothing about BusyIndicator; this window is the glue between them.
        // Hint: use `+=`. For OperationStarted a lambda `(_, _) => ...` is the shortest form.


        // The liveness clock (provided). DispatcherTimer ticks ON the UI thread. If the UI
        // thread is free the clock ticks; if it is blocked the clock stops.
        var clock = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
        clock.Tick += (_, _) => ClockText.Text = DateTime.Now.ToString("HH:mm:ss.f");
        clock.Start();
    }

    // ------------------------------------------------------------------ BLOCKING
    /// <summary>
    /// TODO 16 - Calls the synchronous LoadCustomers on the UI thread, on purpose.
    ///
    /// WHY:     to see the failure mode first-hand.
    /// OBSERVE: (1) the clock stops. (2) the window will not respond. (3) the BusyIndicator
    ///          NEVER APPEARS even though we set it busy first, because controls only repaint
    ///          when the UI thread returns to its message loop.
    ///
    /// Steps:
    ///   1. Busy.Begin("Loading (blocking)...");
    ///   2. SetButtonsEnabled(false);
    ///   3. var customers = _service.LoadCustomers(5);
    ///   4. ShowCustomers(customers);
    ///   5. StatusText.Text = "Blocking load finished. Did the clock freeze? Did the indicator show?";
    ///   6. Busy.End();  then  SetButtonsEnabled(true);
    /// </summary>
    private void BlockingButton_Click(object? sender, RoutedEventArgs e)
    {
        // TODO 16
    }

    // --------------------------------------------------------------------- ASYNC
    // Provided. Event handlers are the ONE place 'async void' is correct: the framework calls
    // them and expects no Task back. Everything else should return Task.
    private async void AsyncButton_Click(object? sender, RoutedEventArgs e)
    {
        await RunAsyncLoad(failAtItem: null);
    }

    private async void ErrorButton_Click(object? sender, RoutedEventArgs e)
    {
        await RunAsyncLoad(failAtItem: 2);
    }

    /// <summary>
    /// TODO 17 - The async load, shared by the "async" and "async, fails" buttons.
    ///
    /// WHY:     'await' hands the UI thread back to the framework while the data loads, so the
    ///          window keeps repainting and responding. When the load finishes, execution resumes
    ///          on the UI thread, so it is safe to touch controls afterwards.
    ///
    /// Steps:
    ///   1. SetButtonsEnabled(false); CancelButton.IsEnabled = true;
    ///      CustomerList.ItemsSource = null; StatusText.Text = "Loading...";
    ///   2. _cts = new CancellationTokenSource();
    ///   3. try:   var customers = await _service.LoadCustomersAsync(count: 5,
    ///                 cancellation: _cts.Token, failAtItem: failAtItem);
    ///             ShowCustomers(customers);
    ///             StatusText.Text = $"Loaded {customers.Count} customers. The UI never froze.";
    ///   4. catch (OperationCanceledException): StatusText.Text = "Cancelled by user.";
    ///   5. catch (Exception ex):               StatusText.Text = $"Error: {ex.Message}";
    ///   6. finally: _cts.Dispose(); _cts = null; SetButtonsEnabled(true); CancelButton.IsEnabled = false;
    ///
    /// Note the ORDER of the catch blocks: the specific one (cancellation) must come first.
    /// </summary>
    private async Task RunAsyncLoad(int? failAtItem)
    {
        // TODO 17
        await Task.CompletedTask;   // delete this line when you add your own awaits
    }

    /// <summary>
    /// TODO 18 - Cancel button: ask the running load to stop.
    /// Hint: _cts may be null when nothing is running, so use the null-conditional `?.`
    /// and call Cancel().
    /// </summary>
    private void CancelButton_Click(object? sender, RoutedEventArgs e)
    {
        // TODO 18
    }

    // -------------------------------------------------------------- EVENT HANDLERS
    /// <summary>
    /// TODO 19a - Update the indicator when the service reports progress.
    ///   Busy.IsIndeterminate = false;   (switch from "spinning" to a real percentage)
    ///   Busy.Message  = e.Message;
    ///   Busy.Progress = e.PercentComplete;
    /// </summary>
    private void OnProgressChanged(object? sender, OperationProgressEventArgs e)
    {
        // TODO 19a
    }

    /// <summary>
    /// TODO 19b - The single place the indicator is hidden.
    /// WHY: this event fires for success, cancel AND failure, so the UI can never get stuck "busy".
    /// Hint: one call to Busy.End().
    /// </summary>
    private void OnOperationCompleted(object? sender, OperationCompletedEventArgs e)
    {
        // TODO 19b
    }

    // -------------------------------------------------------------------- HELPERS (provided)
    private void ShowCustomers(List<Customer> customers) =>
        CustomerList.ItemsSource = customers.Select(c => $"{c.Id}. {c.Name}").ToList();

    private void SetButtonsEnabled(bool enabled)
    {
        BlockingButton.IsEnabled = enabled;
        AsyncButton.IsEnabled = enabled;
        ErrorButton.IsEnabled = enabled;
    }
}
