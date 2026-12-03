namespace AsyncLab.Core;

/// <summary>
/// Carries progress information from a long-running operation to whoever is listening.
///
/// WHAT:    a custom EventArgs type. By convention every .NET event handler has the shape
///          (object? sender, SomethingEventArgs e), so extra data travels inside the args class.
/// WHY:     the service must not know about buttons, labels or progress bars. It only
///          announces "I am 40% done" and lets the UI decide how to show it.
/// OBSERVE: the same event is consumed by a console logger AND by a GUI user control,
///          with zero changes to the service.
/// </summary>
public class OperationProgressEventArgs : EventArgs
{
    public OperationProgressEventArgs(int percentComplete, string message)
    {
        PercentComplete = percentComplete;
        Message = message;
    }

    /// <summary>0 to 100.</summary>
    public int PercentComplete { get; }

    /// <summary>Human-readable status, e.g. "Loaded 3 of 5 customers".</summary>
    public string Message { get; }
}
