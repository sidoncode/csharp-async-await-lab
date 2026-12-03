namespace AsyncLab.Core;

/// <summary>How a long-running operation ended.</summary>
public enum OperationOutcome
{
    Succeeded,
    Cancelled,
    Failed
}

/// <summary>
/// Raised once when an operation finishes, whichever way it ended.
///
/// WHAT:    outcome + the exception (only when Failed).
/// WHY:     the UI needs ONE place to hide the busy indicator and show a result message,
///          regardless of success, cancel or error. Without this, every code path would
///          have to remember to reset the UI (and one would be forgotten).
/// </summary>
public class OperationCompletedEventArgs : EventArgs
{
    public OperationCompletedEventArgs(OperationOutcome outcome, Exception? error)
    {
        Outcome = outcome;
        Error = error;
    }

    public OperationOutcome Outcome { get; }
    public Exception? Error { get; }
}
