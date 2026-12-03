namespace AsyncLab.Core;

/// <summary>
/// Simulates a slow data source (a remote database or web service).
/// Every method takes roughly <see cref="DelayPerItem"/> x item-count to finish, so you can
/// *feel* the difference between blocking and non-blocking code.
///
/// STUDENT EDITION: the logic has been removed. Work through TODO 1 to TODO 7 in this file.
/// Use `dotnet test` to check yourself: each test is tied to one or more TODOs (see README.md).
/// </summary>
public class CustomerService
{
    private static readonly string[] Names =
    [
        "Ada Lovelace", "Alan Turing", "Grace Hopper", "Linus Torvalds",
        "Margaret Hamilton", "Dennis Ritchie", "Barbara Liskov", "Anders Hejlsberg"
    ];

    /// <summary>How long the simulated source takes to produce ONE customer.</summary>
    public TimeSpan DelayPerItem { get; init; } = TimeSpan.FromMilliseconds(400);

    // ------------------------------------------------------------------ EVENTS (provided)
    //
    // These three events are already declared for you. Your job in TODO 4, 6 and 7 is to RAISE
    // them at the right moments.
    //
    // THREADING NOTE: events fire on whatever thread runs that line of code. After an 'await'
    // (without ConfigureAwait(false)) the code resumes on the caller's context, so when the
    // caller is the UI thread, handlers can touch controls safely.

    // Until you raise them (TODO 4) the compiler warns "event is never used". Silenced for now;
    // you may delete the two #pragma lines once TODO 4 is done.
#pragma warning disable CS0067
    public event EventHandler? OperationStarted;
    public event EventHandler<OperationProgressEventArgs>? ProgressChanged;
    public event EventHandler<OperationCompletedEventArgs>? OperationCompleted;
#pragma warning restore CS0067

    // --------------------------------------------------------------- 1. BLOCKING

    /// <summary>
    /// TODO 1 - The PROBLEM: a synchronous (blocking) method.
    ///
    /// Load `count` customers, one at a time. For each one, wait DelayPerItem and then add
    /// MakeCustomer(i) to the result list. Return the list.
    ///
    /// WHY:     this is the baseline that async/await improves on. A blocked UI thread cannot
    ///          repaint or respond to clicks.
    /// OBSERVE: Console Demo 1 should report about 2000 ms for 5 customers.
    /// </summary>
    public List<Customer> LoadCustomers(int count)
    {
        // TODO 1: create a list, loop `count` times, block with Thread.Sleep(DelayPerItem),
        //         add MakeCustomer(i), return the list.
        throw new NotImplementedException("TODO 1: implement LoadCustomers (blocking)");
    }

    // ------------------------------------------------------------------ 2. ASYNC (single)

    /// <summary>
    /// TODO 2 - Your FIRST async method.
    ///
    /// Load ONE customer asynchronously: wait DelayPerItem WITHOUT blocking a thread, then
    /// return MakeCustomer(index).
    ///
    /// WHAT:    three keywords: `async` on the method, `Task<Customer>` as the return type,
    ///          and `await` in the body.
    /// WHY:     while paused at an await, the thread is free to do other work.
    /// </summary>
    public Task<Customer> LoadCustomerAsync(int index)
    {
        // TODO 2: make this method `async`, `await Task.Delay(DelayPerItem)`, return MakeCustomer(index).
        throw new NotImplementedException("TODO 2: implement LoadCustomerAsync");
    }

    // ------------------------------------------------------------------ 3-7. ASYNC (full)

    /// <summary>
    /// TODOs 3 to 7 - build up the full async loader, one step at a time.
    ///
    ///   TODO 3  the async loop            -> test: LoadCustomersAsync_ReturnsAllCustomers
    ///   TODO 4  raise the three events    -> test: Events_FireInOrder_StartedProgressCompleted
    ///   TODO 5  report IProgress          -> test: IProgress_ReportsPercentages
    ///   TODO 6  support cancellation      -> test: Cancellation_ThrowsAndRaisesCancelledOutcome
    ///   TODO 7  handle failures           -> test: Failure_ThrowsAtAwaitAndRaisesFailedOutcome
    ///
    /// Parameters:
    ///   count        how many customers to load
    ///   progress     optional IProgress&lt;int&gt; (percent); the modern alternative to events
    ///   cancellation lets the caller abort mid-way
    ///   failAtItem   if set, throw at that item index, to demonstrate exception handling
    /// </summary>
    public Task<List<Customer>> LoadCustomersAsync(
        int count,
        IProgress<int>? progress = null,
        CancellationToken cancellation = default,
        int? failAtItem = null)
    {
        // TODO 3: make the method `async`. Create a result list. Loop `count` times; inside the
        //         loop `await Task.Delay(DelayPerItem)`, then add MakeCustomer(i). Return the list.
        //
        // TODO 4: raise OperationStarted before the loop (use ?.Invoke(this, EventArgs.Empty)).
        //         After each item compute percent = (i + 1) * 100 / count and raise ProgressChanged
        //         with new OperationProgressEventArgs(percent, $"Loaded {i + 1} of {count} customers").
        //         After the loop raise OperationCompleted with OperationOutcome.Succeeded.
        //
        // TODO 5: after each item also call progress?.Report(percent).
        //
        // TODO 6: at the top of each iteration call cancellation.ThrowIfCancellationRequested().
        //         Pass `cancellation` to Task.Delay. Wrap the loop in try/catch and, in
        //         `catch (OperationCanceledException)`, raise OperationCompleted with
        //         OperationOutcome.Cancelled and rethrow with `throw;`.
        //
        // TODO 7: inside the loop, if failAtItem == i throw
        //         new InvalidOperationException($"Simulated failure while loading item {i + 1}.").
        //         Add `catch (Exception ex)` that raises OperationCompleted with
        //         OperationOutcome.Failed and ex, then rethrows with `throw;`.
        throw new NotImplementedException("TODO 3 to 7: implement LoadCustomersAsync");
    }

    // Provided: builds a customer from an index. Use it in your solutions.
    private static Customer MakeCustomer(int index) =>
        new(index + 1, Names[index % Names.Length]);
}
