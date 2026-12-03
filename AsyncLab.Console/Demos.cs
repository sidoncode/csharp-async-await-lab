using System.Diagnostics;
using AsyncLab.Core;

namespace AsyncLab.ConsoleApp;

/// <summary>
/// Seven numbered demos. Each one proves a single idea with a stopwatch, so you can SEE the
/// effect in the output rather than taking it on trust.
///
/// STUDENT EDITION: Demo 1 and Demo 4 are provided as worked examples. You write Demos 2, 3, 5,
/// 6 and 7 (TODO 8 to TODO 12). Finish TODOs 1 to 7 in CustomerService first.
/// </summary>
public static class Demos
{
    // One service instance shared by all demos. 5 items x 400 ms = ~2 s of "work".
    private static readonly CustomerService Service = new();
    private const int Count = 5;

    // ------------------------------------------------------------------------
    // DEMO 1 - The problem: blocking code            (PROVIDED - read it carefully)
    // ------------------------------------------------------------------------
    /// <summary>
    /// WHAT:    call the synchronous method and wait for it.
    /// OBSERVE: for ~2 s this thread is stuck inside Thread.Sleep. In a GUI that thread is the
    ///          UI thread, so the window freezes.
    /// </summary>
    public static void Demo1_Blocking()
    {
        Header("DEMO 1: Blocking (synchronous) call");
        var sw = Stopwatch.StartNew();

        List<Customer> customers = Service.LoadCustomers(Count);   // thread is stuck here

        Console.WriteLine($"  Loaded {customers.Count} customers in {sw.ElapsedMilliseconds} ms");
        Console.WriteLine("  (nothing else could run on this thread while we waited)");
    }

    // ------------------------------------------------------------------------
    // DEMO 2 - async / await: the thread stays free
    // ------------------------------------------------------------------------
    /// <summary>
    /// TODO 8
    /// WHAT:    start the async method, do other work, THEN await the result.
    /// WHY:     'await' does not mean "wait immediately". A Task is a handle to work that is
    ///          already running. Start it, keep working, and await only when you need the result.
    /// OBSERVE: total time is ~2 s, not 2 s + the other work. The two overlapped.
    ///
    /// Steps:
    ///   1. Start a stopwatch.
    ///   2. Call Service.LoadCustomersAsync(Count) and store it in a Task&lt;List&lt;Customer&gt;&gt; (do NOT await yet).
    ///   3. Print "[ms] Task started...".
    ///   4. Loop 3 times: await Task.Delay(300), print "[ms] ...doing other work #i".
    ///   5. Now await the task to get the list and print how many customers arrived and the time.
    /// </summary>
    public static async Task Demo2_Async()
    {
        Header("DEMO 2: async / await - start, do other work, then await");

        // TODO 8: implement the steps above.
        Console.WriteLine("  TODO 8 not implemented yet");
        await Task.CompletedTask;   // delete this line when you add your own awaits
    }

    // ------------------------------------------------------------------------
    // DEMO 3 - Events for visual feedback
    // ------------------------------------------------------------------------
    /// <summary>
    /// TODO 9
    /// WHAT:    subscribe to the service's three events and draw a text progress bar.
    /// WHY:     the console twin of the GUI's BusyIndicator: the service publishes facts, the
    ///          subscriber decides how to display them.
    /// OBSERVE: subscribe with '+=' before the call, and unsubscribe with '-=' afterwards (in a
    ///          finally block). Forgetting '-=' on a long-lived publisher is a classic memory leak.
    ///
    /// Steps:
    ///   1. Write three local handler functions: OnStarted, OnProgress, OnCompleted.
    ///      OnProgress should print ProgressBar(e.PercentComplete) plus e.Message.
    ///   2. Subscribe all three with +=.
    ///   3. In a try block, await Service.LoadCustomersAsync(Count).
    ///   4. In finally, unsubscribe all three with -=.
    /// </summary>
    public static async Task Demo3_Events()
    {
        Header("DEMO 3: Events (OperationStarted / ProgressChanged / OperationCompleted)");

        // TODO 9: implement the steps above.
        Console.WriteLine("  TODO 9 not implemented yet");
        await Task.CompletedTask;
    }

    // ------------------------------------------------------------------------
    // DEMO 4 - IProgress<T>                          (PROVIDED - read it carefully)
    // ------------------------------------------------------------------------
    /// <summary>
    /// WHAT:    Progress&lt;int&gt; implements IProgress&lt;int&gt;. Pass it in; the method calls Report().
    /// WHY:     one parameter instead of three events and +=/-=. It also captures the
    ///          SynchronizationContext where it was created, so in a GUI the callback always runs
    ///          on the UI thread.
    /// </summary>
    public static async Task Demo4_IProgress()
    {
        Header("DEMO 4: IProgress<T> - the lightweight alternative");

        var progress = new Progress<int>(percent =>
            Console.WriteLine($"  {ProgressBar(percent)} {percent,3}%"));

        await Service.LoadCustomersAsync(Count, progress);
    }

    // ------------------------------------------------------------------------
    // DEMO 5 - Cancellation
    // ------------------------------------------------------------------------
    /// <summary>
    /// TODO 10
    /// WHAT:    a CancellationTokenSource signals; the CancellationToken is what the method sees.
    /// WHY:     users click Cancel and close windows. Long operations must be stoppable.
    /// OBSERVE: cancellation surfaces as an OperationCanceledException at the await. It is a
    ///          normal, expected outcome, so catch it separately from real errors.
    ///
    /// Steps:
    ///   1. Create `using var cts = new CancellationTokenSource();` and call
    ///      cts.CancelAfter(TimeSpan.FromMilliseconds(1000)) to simulate a user clicking Cancel.
    ///   2. Start a stopwatch.
    ///   3. try: await Service.LoadCustomersAsync(Count, cancellation: cts.Token).
    ///   4. catch (OperationCanceledException): print how many ms passed (expect about 1000).
    /// </summary>
    public static async Task Demo5_Cancellation()
    {
        Header("DEMO 5: Cancellation");

        // TODO 10: implement the steps above.
        Console.WriteLine("  TODO 10 not implemented yet");
        await Task.CompletedTask;
    }

    // ------------------------------------------------------------------------
    // DEMO 6 - Exceptions
    // ------------------------------------------------------------------------
    /// <summary>
    /// TODO 11
    /// WHAT:    the service throws on item 3. Catch it with an ordinary try/catch.
    /// WHY:     an exception thrown inside an async method is stored in the returned Task and
    ///          re-thrown when you 'await' it, so error handling looks like synchronous code.
    /// OBSERVE: if you forget to await a Task, the exception is silently lost.
    ///
    /// Steps:
    ///   1. try: await Service.LoadCustomersAsync(Count, failAtItem: 2).
    ///   2. catch (InvalidOperationException ex): print ex.Message.
    /// </summary>
    public static async Task Demo6_Exceptions()
    {
        Header("DEMO 6: Exceptions across an await");

        // TODO 11: implement the steps above.
        Console.WriteLine("  TODO 11 not implemented yet");
        await Task.CompletedTask;
    }

    // ------------------------------------------------------------------------
    // DEMO 7 - Sequential vs parallel awaits
    // ------------------------------------------------------------------------
    /// <summary>
    /// TODO 12
    /// WHAT:    load 5 independent customers (a) one-by-one, (b) all at once with Task.WhenAll.
    /// WHY:     awaiting in a loop is sequential. If the operations are independent, start them
    ///          all first and await them together.
    /// OBSERVE: about 2000 ms vs about 400 ms. Same results, 5x faster.
    ///
    /// Steps:
    ///   (a) Start a stopwatch. Loop `Count` times: `await Service.LoadCustomerAsync(i)` and add
    ///       to a list. Print the elapsed ms.
    ///   (b) Restart the stopwatch. Build an array of Task&lt;Customer&gt; by calling
    ///       Service.LoadCustomerAsync for every index WITHOUT awaiting (Enumerable.Range + Select +
    ///       ToArray). Then `await Task.WhenAll(tasks)`. Print the elapsed ms.
    /// </summary>
    public static async Task Demo7_Parallel()
    {
        Header("DEMO 7: Sequential awaits vs Task.WhenAll");

        // TODO 12: implement the steps above.
        Console.WriteLine("  TODO 12 not implemented yet");
        await Task.CompletedTask;
    }

    // ------------------------------------------------------------------------
    // Helpers (provided)
    // ------------------------------------------------------------------------
    private static void Header(string title)
    {
        Console.WriteLine();
        Console.WriteLine(title);
        Console.WriteLine(new string('-', title.Length));
    }

    /// <summary>Renders e.g. [########............] for 40%.</summary>
    private static string ProgressBar(int percent)
    {
        const int width = 20;
        int filled = percent * width / 100;
        return $"[{new string('#', filled)}{new string('.', width - filled)}]";
    }
}
