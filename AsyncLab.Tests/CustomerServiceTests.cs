using System.Diagnostics;
using AsyncLab.Core;

namespace AsyncLab.Tests;

/// <summary>
/// Tests for the core service. A 20 ms delay per item keeps the suite fast while still
/// being long enough for ordering and timing assertions to be meaningful.
/// </summary>
public class CustomerServiceTests
{
    private static CustomerService FastService() => new() { DelayPerItem = TimeSpan.FromMilliseconds(20) };

    [Fact]   // TODO 1
    public void LoadCustomers_Blocking_ReturnsAllCustomers()
    {
        var customers = FastService().LoadCustomers(5);

        Assert.Equal(5, customers.Count);
        Assert.Equal("Ada Lovelace", customers[0].Name);
    }

    [Fact]   // TODO 2
    public async Task LoadCustomerAsync_ReturnsCustomerForIndex()
    {
        var customer = await FastService().LoadCustomerAsync(1);

        Assert.Equal(2, customer.Id);
        Assert.Equal("Alan Turing", customer.Name);
    }

    [Fact]   // TODO 3
    public async Task LoadCustomersAsync_ReturnsAllCustomers()
    {
        var customers = await FastService().LoadCustomersAsync(5);

        Assert.Equal(5, customers.Count);
        Assert.Equal(1, customers[0].Id);
    }

    [Fact]   // TODO 3
    public async Task LoadCustomersAsync_ReturnsTaskImmediately_WithoutBlocking()
    {
        // The whole point of async: the CALL returns long before the WORK finishes.
        var service = new CustomerService { DelayPerItem = TimeSpan.FromMilliseconds(200) };

        var sw = Stopwatch.StartNew();
        Task<List<Customer>> task = service.LoadCustomersAsync(5);   // would take ~1000 ms
        long returnedAfterMs = sw.ElapsedMilliseconds;

        Assert.False(task.IsCompleted);
        Assert.True(returnedAfterMs < 100, $"Call took {returnedAfterMs} ms; it should return at once.");
        await task;
    }

    [Fact]   // TODO 4
    public async Task Events_FireInOrder_StartedProgressCompleted()
    {
        var service = FastService();
        var log = new List<string>();
        var percents = new List<int>();

        service.OperationStarted += (_, _) => log.Add("started");
        service.ProgressChanged += (_, e) => { log.Add("progress"); percents.Add(e.PercentComplete); };
        service.OperationCompleted += (_, e) => log.Add($"completed:{e.Outcome}");

        await service.LoadCustomersAsync(4);

        Assert.Equal("started", log.First());
        Assert.Equal("completed:Succeeded", log.Last());
        Assert.Equal(new[] { 25, 50, 75, 100 }, percents);
    }

    [Fact]   // TODO 5
    public async Task IProgress_ReportsPercentages()
    {
        var reported = new List<int>();
        // Plain IProgress<T> implementation: Progress<T> would post to a sync context and
        // make ordering timing-dependent in a test, so use a trivial synchronous one.
        var progress = new SyncProgress(reported.Add);

        await FastService().LoadCustomersAsync(4, progress);

        Assert.Equal(new[] { 25, 50, 75, 100 }, reported);
    }

    [Fact]   // TODO 6
    public async Task Cancellation_ThrowsAndRaisesCancelledOutcome()
    {
        var service = new CustomerService { DelayPerItem = TimeSpan.FromMilliseconds(100) };
        OperationOutcome? outcome = null;
        service.OperationCompleted += (_, e) => outcome = e.Outcome;
        using var cts = new CancellationTokenSource();
        cts.CancelAfter(150);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => service.LoadCustomersAsync(10, cancellation: cts.Token));

        Assert.Equal(OperationOutcome.Cancelled, outcome);
    }

    [Fact]   // TODO 7
    public async Task Failure_ThrowsAtAwaitAndRaisesFailedOutcome()
    {
        var service = FastService();
        OperationCompletedEventArgs? completed = null;
        service.OperationCompleted += (_, e) => completed = e;

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.LoadCustomersAsync(5, failAtItem: 2));

        Assert.Contains("item 3", ex.Message);
        Assert.Equal(OperationOutcome.Failed, completed!.Outcome);
        Assert.Same(ex, completed.Error);
    }

    [Fact]   // TODO 2 (and Demo 7 / TODO 12)
    public async Task WhenAll_IsMuchFasterThanSequentialAwaits()
    {
        var service = new CustomerService { DelayPerItem = TimeSpan.FromMilliseconds(100) };

        var sw = Stopwatch.StartNew();
        for (int i = 0; i < 5; i++) await service.LoadCustomerAsync(i);
        long sequentialMs = sw.ElapsedMilliseconds;           // ~500

        sw.Restart();
        await Task.WhenAll(Enumerable.Range(0, 5).Select(service.LoadCustomerAsync));
        long parallelMs = sw.ElapsedMilliseconds;             // ~100

        Assert.True(parallelMs * 2 < sequentialMs,
            $"Expected WhenAll ({parallelMs} ms) to be far faster than sequential ({sequentialMs} ms).");
    }

    private sealed class SyncProgress(Action<int> onReport) : IProgress<int>
    {
        public void Report(int value) => onReport(value);
    }
}
