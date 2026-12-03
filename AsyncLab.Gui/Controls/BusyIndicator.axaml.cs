using Avalonia.Controls;

namespace AsyncLab.Gui.Controls;

/// <summary>
/// Code-behind for the BusyIndicator user control. The XAML (BusyIndicator.axaml) is provided.
///
/// STUDENT EDITION - TODO 13 and TODO 14 live in this file.
///
/// The XAML binds to IsBusy, Message, Progress, IsIndeterminate and ProgressText on this control
/// (for example `{Binding #Root.IsBusy}`). Right now they are PLAIN C# properties, and plain
/// properties cannot notify the UI when they change. So the indicator will never show or update.
/// Fixing that is the lesson.
/// </summary>
public partial class BusyIndicator : UserControl
{
    public BusyIndicator()
    {
        InitializeComponent();
    }

    // ------------------------------------------------------------------------------------
    // TODO 13 - Turn these plain properties into Avalonia StyledProperties.
    //
    // WHAT:    a StyledProperty is Avalonia's equivalent of a WPF Dependency Property. It can be
    //          data-bound AND it tells the UI when its value changes.
    // HOW:     for EACH property:
    //            1. add `using Avalonia;` at the top of the file
    //            2. declare a static readonly field:
    //                 public static readonly StyledProperty<T> XxxProperty =
    //                     AvaloniaProperty.Register<BusyIndicator, T>(nameof(Xxx), defaultValue);
    //            3. replace the auto-property with one that uses GetValue / SetValue
    //
    //          Properties:  IsBusy (bool)             default false
    //                       Message (string)          default "Working..."
    //                       Progress (int)            default 0
    //                       IsIndeterminate (bool)    default true
    //                       ProgressText (string)     default "" (read-only to outsiders)
    //
    //          Extra rule: setting Progress must ALSO set ProgressText to $"{value}%".
    //
    // OBSERVE: test BusyIndicator_BeginAndEnd_ToggleVisibilityState needs TODO 13 and 14.
    // ------------------------------------------------------------------------------------
    public bool IsBusy { get; set; }
    public string Message { get; set; } = "Working...";
    public int Progress { get; set; }
    public bool IsIndeterminate { get; set; } = true;
    public string ProgressText { get; set; } = "";

    // ------------------------------------------------------------------------------------
    // TODO 14 - Two convenience methods so callers need one line, not five.
    //
    //   Begin(string message): set Message, Progress = 0, clear ProgressText,
    //                          IsIndeterminate = true, then IsBusy = true.
    //   End():                 IsBusy = false.
    // ------------------------------------------------------------------------------------

    /// <summary>Show the indicator in its initial "no percentage known yet" state.</summary>
    public void Begin(string message)
    {
        // TODO 14
    }

    /// <summary>Hide the indicator.</summary>
    public void End()
    {
        // TODO 14
    }
}
