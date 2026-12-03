# Async / Await Lab - Student Edition (C# / .NET 10)

## Lab objectives

After completing this lab, you will be able to:

1. Use the `async` and `await` keywords to implement asynchronous methods.
2. Use events and user controls to provide visual feedback during long-running operations.

## How this lab works

The project is a **skeleton**. It compiles and runs, but the important logic has been removed and replaced with numbered `// TODO` markers (19 of them). You write the missing code, and the automated tests tell you when each part is correct.

You will:

1. Write a **blocking** method, then rewrite the idea as an **async** method.
2. Make the async method raise **events**, report **progress**, support **cancellation** and survive **errors**.
3. Prove each idea with **console demos** that print timings.
4. Build a **user control** (`BusyIndicator`) and connect it to a window so users see live feedback while data loads.

At the end you will see, side by side, a window that **freezes** (blocking) and a window that **stays alive** (async).

---

## 1. Prerequisites

| Need | Check with | Expected |
|---|---|---|
| .NET SDK 10 | `dotnet --version` | `10.x.x` |
| An editor | VS Code with the **C# Dev Kit** extension (recommended), Rider, or Visual Studio on Windows | |

The GUI uses **Avalonia**, so it runs on macOS, Windows and Linux. Avalonia's `UserControl`, `StyledProperty` and XAML work the same way as WPF's `UserControl`, `DependencyProperty` and XAML.

Install .NET 10 from <https://dotnet.microsoft.com/download>. On macOS with Homebrew: `brew install --cask dotnet-sdk`.

## 2. Open the project

```bash
cd AsyncAwaitLab-student
code .          # opens VS Code; or open the folder in your editor of choice
dotnet build    # should print: Build succeeded, 0 Warning(s), 0 Error(s)
```

## 3. Project map

| Project | You edit it? | Purpose |
|---|---|---|
| `AsyncLab.Core` | **Yes** (TODO 1-7) | `CustomerService`: the slow data source. Blocking vs async, events, progress, cancellation, errors |
| `AsyncLab.Console` | **Yes** (TODO 8-12) | Seven numbered demos that print timings |
| `AsyncLab.Gui` | **Yes** (TODO 13-19) | Avalonia desktop app with the `BusyIndicator` user control |
| `AsyncLab.Tests` | No | Your automatic checker. 13 tests, each tied to one or more TODOs |

Files that are **provided** (read them, do not change them): `Customer.cs`, `OperationProgressEventArgs.cs`, `OperationCompletedEventArgs.cs`, all `.axaml` files, `Program.cs` files, `TestAppBuilder.cs`.

## 4. How to run things

Run every command from the `AsyncAwaitLab-student` folder.

| What | Command |
|---|---|
| Build everything | `dotnet build` |
| Run all tests | `dotnet test` |
| Run one test | `dotnet test --filter "FullyQualifiedName~Cancellation_"` |
| Run all console demos | `dotnet run --project AsyncLab.Console` |
| Run one console demo (for example demo 5) | `dotnet run --project AsyncLab.Console -- 5` |
| Run the GUI | `dotnet run --project AsyncLab.Gui` |

### What you should see BEFORE you write any code

- `dotnet build` succeeds with no warnings.
- `dotnet test` reports **13 failed, 0 passed**. That is correct. Your job is to turn them green.
- The console demos print `[TODO] ...` lines instead of results.
- The GUI opens, but its buttons do nothing yet.

## 5. Work in this loop

1. Read the TODO comment in the file and the matching section of this guide.
2. Write your solution. Try **before** opening the solution.
3. Run the matching test (see the table below). Red means keep going; green means move on.
4. Open the **Solution** only if you are stuck for more than a few minutes. Compare, and make sure you understand **why** it works.

> Tip: do the TODOs **in order**. Later ones build on earlier ones.

### TODO map

| TODO | File | What you write | Checked by |
|---|---|---|---|
| 1 | `AsyncLab.Core/CustomerService.cs` | Blocking `LoadCustomers` | test `LoadCustomers_Blocking_ReturnsAllCustomers`, console demo 1 |
| 2 | same | First async method `LoadCustomerAsync` | test `LoadCustomerAsync_ReturnsCustomerForIndex`, `WhenAll_...` |
| 3 | same | Async loop in `LoadCustomersAsync` | tests `LoadCustomersAsync_ReturnsAllCustomers`, `..._ReturnsTaskImmediately_WithoutBlocking` |
| 4 | same | Raise the three events | test `Events_FireInOrder_StartedProgressCompleted` |
| 5 | same | Report `IProgress<int>` | test `IProgress_ReportsPercentages`, console demo 4 |
| 6 | same | Cancellation | test `Cancellation_ThrowsAndRaisesCancelledOutcome` |
| 7 | same | Failure handling | test `Failure_ThrowsAtAwaitAndRaisesFailedOutcome` |
| 8 | `AsyncLab.Console/Demos.cs` | Demo 2: start, do other work, then await | console demo 2 |
| 9 | same | Demo 3: subscribe to events | console demo 3 |
| 10 | same | Demo 5: cancellation | console demo 5 |
| 11 | same | Demo 6: catching async exceptions | console demo 6 |
| 12 | same | Demo 7: `Task.WhenAll` | console demo 7 |
| 13 | `AsyncLab.Gui/Controls/BusyIndicator.axaml.cs` | `StyledProperty`s | test `BusyIndicator_BeginAndEnd_...` |
| 14 | same | `Begin` and `End` | same test |
| 15 | `AsyncLab.Gui/MainWindow.axaml.cs` | Wire service events to the control | GUI test `AsyncButton_...` |
| 16 | same | Blocking button handler | run the GUI |
| 17 | same | Async load with `try/catch/finally` | GUI tests `AsyncButton_...`, `ErrorButton_...`, `CancelButton_...` |
| 18 | same | Cancel button | GUI test `CancelButton_...` |
| 19 | same | Progress and completion handlers | GUI test `AsyncButton_...` |

---

# PART A - The core service (`AsyncLab.Core/CustomerService.cs`)

Open the file. The `Names` array, `DelayPerItem`, `MakeCustomer` and the three **event declarations** are provided.

Key idea for Part A: **`async` / `await` lets a method pause without holding a thread hostage.**

## TODO 1 - Blocking `LoadCustomers`

**Goal:** load `count` customers one at a time, with each one taking `DelayPerItem`. This is deliberately the *bad* version.

**Hints**

- You need a `List<Customer>`, a `for` loop, and `Thread.Sleep(DelayPerItem)`.
- `MakeCustomer(i)` builds the customer for index `i`.

**Verify:** `dotnet test --filter "FullyQualifiedName~LoadCustomers_Blocking"`

<details>
<summary>Show solution</summary>

```csharp
    public List<Customer> LoadCustomers(int count)
    {
        var result = new List<Customer>();
        for (int i = 0; i < count; i++)
        {
            Thread.Sleep(DelayPerItem);          // blocks the thread
            result.Add(MakeCustomer(i));
        }
        return result;
    }
```

**Why it works**

- `Thread.Sleep` holds the calling thread for 400 ms per item, so 5 items take about 2000 ms.
- While it sleeps the thread can do nothing else. If this thread is a GUI's UI thread, the window freezes. You will see that in TODO 16.

</details>

## TODO 2 - Your first `async` method

**Goal:** `LoadCustomerAsync(int index)` waits `DelayPerItem` **without blocking a thread**, then returns `MakeCustomer(index)`.

**Hints**

- Three changes make a method asynchronous: add the `async` keyword, return `Task<Customer>`, and use `await` inside.
- Use `await Task.Delay(DelayPerItem)` instead of `Thread.Sleep`.
- You still write `return MakeCustomer(index);` (a `Customer`). The compiler wraps it in the `Task<Customer>` for you.

**Verify:** `dotnet test --filter "FullyQualifiedName~LoadCustomerAsync_Returns|FullyQualifiedName~WhenAll"`

<details>
<summary>Show solution</summary>

Replace the whole stub method with:

```csharp
    public async Task<Customer> LoadCustomerAsync(int index)
    {
        await Task.Delay(DelayPerItem);
        return MakeCustomer(index);
    }
```

**Why it works**

- `async` tells the compiler this method may pause and resume.
- `await Task.Delay(...)` pauses the method and **gives the thread back** to whoever called it. After 400 ms the method resumes where it left off.
- `Task<Customer>` is "a promise of a `Customer` later". Callers `await` it to get the `Customer`.

</details>

## TODO 3 - The async loop

**Goal:** make `LoadCustomersAsync` load `count` customers asynchronously and return them.

**Hints**

- Add `async` to the method signature and change the return type line to `public async Task<List<Customer>> ...`.
- Same shape as TODO 1, but use `await Task.Delay(DelayPerItem)` instead of `Thread.Sleep`.
- Remove the `throw new NotImplementedException(...)` line.
- Leave the `progress`, `cancellation` and `failAtItem` parameters alone for now. They are used in TODOs 5-7.

**Verify:** `dotnet test --filter "FullyQualifiedName~LoadCustomersAsync_Returns"`

<details>
<summary>Show solution</summary>

Replace the whole method with this version (it is how the method looks after this step):

```csharp
    public async Task<List<Customer>> LoadCustomersAsync(
        int count,
        IProgress<int>? progress = null,
        CancellationToken cancellation = default,
        int? failAtItem = null)
    {
        var result = new List<Customer>();
        for (int i = 0; i < count; i++)
        {
            await Task.Delay(DelayPerItem);      // the thread is released here
            result.Add(MakeCustomer(i));
        }
        return result;
    }
```

**Why it works**

- The method **returns a `Task` almost immediately** (the test `ReturnsTaskImmediately_WithoutBlocking` proves this). The loop continues in the background, one `await` at a time.
- No thread is blocked while waiting. That is the whole point of async I/O.

</details>

## TODO 4 - Raise the events

**Goal:** announce what is happening so a UI can react, without the service knowing anything about the UI.

**Hints**

- Raise `OperationStarted` **before** the loop.
- After each item compute `int percent = (i + 1) * 100 / count;` and raise `ProgressChanged` with an `OperationProgressEventArgs(percent, message)`.
- After the loop raise `OperationCompleted` with `OperationOutcome.Succeeded` and `null` for the error.
- Raise events with the null-conditional form `EventName?.Invoke(this, args)`. It is safe when nobody has subscribed.

**Verify:** `dotnet test --filter "FullyQualifiedName~Events_Fire"`

<details>
<summary>Show solution</summary>

Replace the whole method with this version (it is how the method looks after this step):

```csharp
    public async Task<List<Customer>> LoadCustomersAsync(
        int count,
        IProgress<int>? progress = null,
        CancellationToken cancellation = default,
        int? failAtItem = null)
    {
        OperationStarted?.Invoke(this, EventArgs.Empty);

        var result = new List<Customer>();
        for (int i = 0; i < count; i++)
        {
            await Task.Delay(DelayPerItem);
            result.Add(MakeCustomer(i));

            int percent = (i + 1) * 100 / count;
            ProgressChanged?.Invoke(this,
                new OperationProgressEventArgs(percent, $"Loaded {i + 1} of {count} customers"));
        }

        OperationCompleted?.Invoke(this, new OperationCompletedEventArgs(OperationOutcome.Succeeded, null));
        return result;
    }
```

**Why it works**

- `?.Invoke(...)` calls every subscribed handler, or does nothing if there are none.
- The service publishes **facts** ("40% done"). The subscriber decides how to **show** them. The same events later drive a console progress bar (TODO 9) and the GUI user control (TODO 15).
- You can now delete the two `#pragma warning` lines around the event declarations.

</details>

## TODO 5 - Report `IProgress<int>`

**Goal:** also report progress through the `progress` parameter, the modern lightweight alternative to events.

**Hint:** one line after you compute `percent`: `progress?.Report(percent);`

**Verify:** `dotnet test --filter "FullyQualifiedName~IProgress_"` and `dotnet run --project AsyncLab.Console -- 4`

<details>
<summary>Show solution</summary>

Here is the method after this step. The only new line is `progress?.Report(percent);`, right after `percent` is calculated:

```csharp
    public async Task<List<Customer>> LoadCustomersAsync(
        int count,
        IProgress<int>? progress = null,
        CancellationToken cancellation = default,
        int? failAtItem = null)
    {
        OperationStarted?.Invoke(this, EventArgs.Empty);

        var result = new List<Customer>();
        for (int i = 0; i < count; i++)
        {
            await Task.Delay(DelayPerItem);
            result.Add(MakeCustomer(i));

            int percent = (i + 1) * 100 / count;
            progress?.Report(percent);
            ProgressChanged?.Invoke(this,
                new OperationProgressEventArgs(percent, $"Loaded {i + 1} of {count} customers"));
        }

        OperationCompleted?.Invoke(this, new OperationCompletedEventArgs(OperationOutcome.Succeeded, null));
        return result;
    }
```

**Why it works**

- `IProgress<T>` is one parameter instead of three events plus `+=` / `-=`.
- `Progress<T>` (what callers usually pass in) captures the synchronization context where it was created, so in a GUI the callback runs on the UI thread automatically.
- Use **events** when many listeners watch a long-lived object. Use **`IProgress<T>`** when one caller watches one call.

</details>

## TODO 6 - Cancellation

**Goal:** let the caller stop the operation, and report that it was cancelled.

**Hints**

- At the top of every iteration call `cancellation.ThrowIfCancellationRequested();`.
- Pass the token into the delay too: `Task.Delay(DelayPerItem, cancellation)`, so cancel feels instant instead of "after this item".
- Wrap the loop in `try { ... }` and add `catch (OperationCanceledException)`. In the catch, raise `OperationCompleted` with `OperationOutcome.Cancelled`, then rethrow with `throw;`.

**Verify:** `dotnet test --filter "FullyQualifiedName~Cancellation_"`

<details>
<summary>Show solution</summary>

Replace the whole method with this version (it is how the method looks after this step):

```csharp
    public async Task<List<Customer>> LoadCustomersAsync(
        int count,
        IProgress<int>? progress = null,
        CancellationToken cancellation = default,
        int? failAtItem = null)
    {
        OperationStarted?.Invoke(this, EventArgs.Empty);

        var result = new List<Customer>();
        try
        {
            for (int i = 0; i < count; i++)
            {
                cancellation.ThrowIfCancellationRequested();

                await Task.Delay(DelayPerItem, cancellation);
                result.Add(MakeCustomer(i));

                int percent = (i + 1) * 100 / count;
                progress?.Report(percent);
                ProgressChanged?.Invoke(this,
                    new OperationProgressEventArgs(percent, $"Loaded {i + 1} of {count} customers"));
            }

            OperationCompleted?.Invoke(this, new OperationCompletedEventArgs(OperationOutcome.Succeeded, null));
            return result;
        }
        catch (OperationCanceledException)
        {
            OperationCompleted?.Invoke(this, new OperationCompletedEventArgs(OperationOutcome.Cancelled, null));
            throw;
        }
    }
```

**Why it works**

- Cancellation is **cooperative**. The token does nothing by itself; the method must check it (`ThrowIfCancellationRequested`) or hand it to something that does (`Task.Delay`).
- `OperationCanceledException` is a **normal outcome**, not a bug. That is why it gets its own `catch`.
- Use `throw;`, not `throw ex;`. `throw;` keeps the original stack trace.

</details>

## TODO 7 - Handle failures

**Goal:** simulate a failure when asked, and report it.

**Hints**

- Inside the loop: `if (failAtItem == i) throw new InvalidOperationException($"Simulated failure while loading item {i + 1}.");`
- Add a second `catch (Exception ex)` **after** the cancellation catch. Raise `OperationCompleted` with `OperationOutcome.Failed` and `ex`, then `throw;`.
- Order matters: the specific `catch` (cancellation) must come before the general `catch (Exception)`.

**Verify:** `dotnet test --filter "FullyQualifiedName~Failure_"`, then run **all** the core tests: `dotnet test --filter "FullyQualifiedName~CustomerServiceTests"`. All 9 should pass.

<details>
<summary>Show solution (the complete finished method)</summary>

```csharp
    public async Task<List<Customer>> LoadCustomersAsync(
        int count,
        IProgress<int>? progress = null,
        CancellationToken cancellation = default,
        int? failAtItem = null)
    {
        OperationStarted?.Invoke(this, EventArgs.Empty);

        var result = new List<Customer>();
        try
        {
            for (int i = 0; i < count; i++)
            {
                cancellation.ThrowIfCancellationRequested();

                if (failAtItem == i)
                    throw new InvalidOperationException($"Simulated failure while loading item {i + 1}.");

                await Task.Delay(DelayPerItem, cancellation);
                result.Add(MakeCustomer(i));

                int percent = (i + 1) * 100 / count;
                progress?.Report(percent);
                ProgressChanged?.Invoke(this,
                    new OperationProgressEventArgs(percent, $"Loaded {i + 1} of {count} customers"));
            }

            OperationCompleted?.Invoke(this, new OperationCompletedEventArgs(OperationOutcome.Succeeded, null));
            return result;
        }
        catch (OperationCanceledException)
        {
            OperationCompleted?.Invoke(this, new OperationCompletedEventArgs(OperationOutcome.Cancelled, null));
            throw;
        }
        catch (Exception ex)
        {
            OperationCompleted?.Invoke(this, new OperationCompletedEventArgs(OperationOutcome.Failed, ex));
            throw;
        }
    }
```

**Why it works**

- An exception thrown inside an `async` method is **stored in the returned `Task`** and re-thrown at the caller's `await`. So an ordinary `try/catch` around the `await` works (see TODO 11).
- `OperationCompleted` fires on **every** path (success, cancel, failure). A UI can hide its busy indicator in one place and never get stuck.

</details>

---

# PART B - Console demos (`AsyncLab.Console/Demos.cs`)

Each demo proves one idea with a stopwatch. **Demo 1** and **Demo 4** are provided as worked examples. Read them first. They show the style you should follow.

Run one demo at a time: `dotnet run --project AsyncLab.Console -- <number>`.

## TODO 8 - Demo 2: start, do other work, then await

**Goal:** show that `await` does **not** mean "wait immediately". Start the task, do other work, and only then await the result.

**Hints**

- `Task<List<Customer>> task = Service.LoadCustomersAsync(Count);` starts the work. Do **not** put `await` here.
- Use a `for` loop with `await Task.Delay(300)` to pretend to do other work.
- `List<Customer> customers = await task;` collects the result.
- Print `sw.ElapsedMilliseconds` along the way.

**Expected output (timings are approximate)**

```
  [   3 ms] Task started. Control came straight back to us.
  [ 306 ms] ...doing other work #1 while loading continues
  [ 607 ms] ...doing other work #2 while loading continues
  [ 908 ms] ...doing other work #3 while loading continues
  [2008 ms] Got 5 customers. Total is ~2 s, not 2 s + our own work: they overlapped.
```

<details>
<summary>Show solution</summary>

Replace the two placeholder lines (`Console.WriteLine("  TODO 8 ...")` and `await Task.CompletedTask;`) with:

```csharp
        var sw = Stopwatch.StartNew();

        Task<List<Customer>> task = Service.LoadCustomersAsync(Count);   // starts; returns at once
        Console.WriteLine($"  [{sw.ElapsedMilliseconds,4} ms] Task started. Control came straight back to us.");

        for (int i = 1; i <= 3; i++)
        {
            await Task.Delay(300);   // pretend to do useful work of our own
            Console.WriteLine($"  [{sw.ElapsedMilliseconds,4} ms] ...doing other work #{i} while loading continues");
        }

        List<Customer> customers = await task;                            // now we need the result
        Console.WriteLine($"  [{sw.ElapsedMilliseconds,4} ms] Got {customers.Count} customers. " +
                          "Total is ~2 s, not 2 s + our own work: they overlapped.");
```

**Why it works**

- A `Task` is a **handle to work that is already running**. Calling the method starts it; `await` is only where you collect the result.
- The load and your "other work" overlap, so the total is about 2 s, not 2 s plus the other work.

</details>

## TODO 9 - Demo 3: subscribe to events

**Goal:** the console version of the GUI feedback. Draw a text progress bar from the service's events.

**Hints**

- Local functions are fine: `void OnProgress(object? s, OperationProgressEventArgs e) => ...`
- `ProgressBar(percent)` is a provided helper that returns text like `[########............]`.
- Subscribe with `+=` **before** the call. Unsubscribe with `-=` in a `finally`.

**Expected output**

```
  Started...
  [####................]  20%  Loaded 1 of 5 customers
  ...
  [####################] 100%  Loaded 5 of 5 customers
  Finished: Succeeded
```

<details>
<summary>Show solution</summary>

```csharp
        void OnStarted(object? s, EventArgs e) => Console.WriteLine("  Started...");
        void OnProgress(object? s, OperationProgressEventArgs e) =>
            Console.WriteLine($"  {ProgressBar(e.PercentComplete)} {e.PercentComplete,3}%  {e.Message}");
        void OnCompleted(object? s, OperationCompletedEventArgs e) =>
            Console.WriteLine($"  Finished: {e.Outcome}");

        Service.OperationStarted += OnStarted;
        Service.ProgressChanged += OnProgress;
        Service.OperationCompleted += OnCompleted;
        try
        {
            await Service.LoadCustomersAsync(Count);
        }
        finally
        {
            Service.OperationStarted -= OnStarted;      // always unsubscribe
            Service.ProgressChanged -= OnProgress;
            Service.OperationCompleted -= OnCompleted;
        }
```

**Why it works**

- `+=` subscribes a handler; `-=` removes it. The `finally` guarantees removal even if the load throws.
- Forgetting `-=` on a long-lived publisher keeps every subscriber alive forever. That is a classic memory leak.

</details>

## TODO 10 - Demo 5: cancellation

**Goal:** cancel a running load after 1 second.

**Hints**

- `using var cts = new CancellationTokenSource();` then `cts.CancelAfter(TimeSpan.FromMilliseconds(1000));`
- Pass `cts.Token` using the named parameter: `Service.LoadCustomersAsync(Count, cancellation: cts.Token)`.
- Catch `OperationCanceledException` and print the elapsed time. Expect about 1000 ms, not 2000.

<details>
<summary>Show solution</summary>

```csharp
        using var cts = new CancellationTokenSource();
        cts.CancelAfter(TimeSpan.FromMilliseconds(1000));   // user "clicks Cancel" after 1 s

        var sw = Stopwatch.StartNew();
        try
        {
            await Service.LoadCustomersAsync(Count, cancellation: cts.Token);
            Console.WriteLine("  Completed (unexpected in this demo)");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine($"  Cancelled after {sw.ElapsedMilliseconds} ms (full run would be ~2000 ms)");
        }
```

**Why it works**

- The `CancellationTokenSource` is the **sender** of the signal; the `CancellationToken` is what the method **sees**.
- `using var` disposes the source automatically at the end of the method.

</details>

## TODO 11 - Demo 6: exceptions across an `await`

**Goal:** catch an error thrown inside an async method with an ordinary `try/catch`.

**Hint:** `await Service.LoadCustomersAsync(Count, failAtItem: 2);` inside a `try`, then catch `InvalidOperationException`.

**Expected output:** `Caught: Simulated failure while loading item 3.`

<details>
<summary>Show solution</summary>

```csharp
        try
        {
            await Service.LoadCustomersAsync(Count, failAtItem: 2);
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"  Caught: {ex.Message}");
        }
```

**Why it works**

- The exception travels **inside the `Task`** and is re-thrown at the `await`.
- If you forget the `await`, the exception is silently lost. Always await your tasks.

</details>

## TODO 12 - Demo 7: sequential vs `Task.WhenAll`

**Goal:** load 5 independent customers (a) one by one and (b) all at once, and compare the timings.

**Hints**

- (a) `await` inside a `for` loop is **sequential**: each finishes before the next starts.
- (b) Build an array of tasks **without awaiting**: `Enumerable.Range(0, Count).Select(Service.LoadCustomerAsync).ToArray()`. Then `await Task.WhenAll(tasks)`.
- Use `sw.Restart()` between the two parts.

**Expected output**

```
  Sequential : 2006 ms (5 customers)
  Task.WhenAll:  404 ms (5 customers)
```

<details>
<summary>Show solution</summary>

```csharp
        var sw = Stopwatch.StartNew();
        var sequential = new List<Customer>();
        for (int i = 0; i < Count; i++)
            sequential.Add(await Service.LoadCustomerAsync(i));        // one at a time
        Console.WriteLine($"  Sequential : {sw.ElapsedMilliseconds,4} ms ({sequential.Count} customers)");

        sw.Restart();
        Task<Customer>[] tasks = Enumerable.Range(0, Count)
            .Select(Service.LoadCustomerAsync)                          // start ALL five now
            .ToArray();
        Customer[] parallel = await Task.WhenAll(tasks);                // wait for all together
        Console.WriteLine($"  Task.WhenAll: {sw.ElapsedMilliseconds,4} ms ({parallel.Length} customers)");
```

**Why it works**

- `Select(...)` starts **all five** loads immediately and returns five running tasks. `Task.WhenAll` completes when the slowest one finishes: about 400 ms.
- It is 5x faster with no extra threads, because `Task.Delay` (like real network I/O) does not occupy a thread while waiting.

</details>

**Checkpoint:** run `dotnet run --project AsyncLab.Console`. All seven demos should print real results and no `[TODO]` lines.

---

# PART C - The GUI (`AsyncLab.Gui`)

Run it any time with `dotnet run --project AsyncLab.Gui`. The window has a **"UI thread alive?" clock**. A timer updates it ten times a second **on the UI thread**. If the UI thread is free, it ticks. If the UI thread is blocked, it stops. It is a lie detector for blocking code.

## TODO 13 - Make the `BusyIndicator` properties bindable (`StyledProperty`)

**File:** `AsyncLab.Gui/Controls/BusyIndicator.axaml.cs`

**Goal:** the XAML binds to `IsBusy`, `Message`, `Progress`, `IsIndeterminate` and `ProgressText`. Plain C# properties cannot tell the UI when they change, so the indicator never updates. Replace them with **StyledProperties**.

**Hints**

- Add `using Avalonia;` at the top.
- For each property, declare a `public static readonly StyledProperty<T> XxxProperty = AvaloniaProperty.Register<BusyIndicator, T>(nameof(Xxx), defaultValue);`
- Replace each `{ get; set; }` with `get => GetValue(XxxProperty); set => SetValue(XxxProperty, value);`
- Defaults: `IsBusy` false, `Message` `"Working..."`, `Progress` 0, `IsIndeterminate` true, `ProgressText` `""`.
- Setting `Progress` must also set `ProgressText` to `$"{value}%"`. `ProgressText` itself is read-only for outsiders: `public string ProgressText => GetValue(ProgressTextProperty);`

<details>
<summary>Show solution</summary>

Add `using Avalonia;` at the top of the file. Then add these **static fields** above the constructor:

```csharp
    public static readonly StyledProperty<bool> IsBusyProperty =
        AvaloniaProperty.Register<BusyIndicator, bool>(nameof(IsBusy));

    public static readonly StyledProperty<string> MessageProperty =
        AvaloniaProperty.Register<BusyIndicator, string>(nameof(Message), "Working...");

    public static readonly StyledProperty<int> ProgressProperty =
        AvaloniaProperty.Register<BusyIndicator, int>(nameof(Progress));

    public static readonly StyledProperty<bool> IsIndeterminateProperty =
        AvaloniaProperty.Register<BusyIndicator, bool>(nameof(IsIndeterminate), true);

    public static readonly StyledProperty<string> ProgressTextProperty =
        AvaloniaProperty.Register<BusyIndicator, string>(nameof(ProgressText), "");
```

And **replace** the five plain properties with:

```csharp
    /// <summary>Show or hide the whole indicator.</summary>
    public bool IsBusy
    {
        get => GetValue(IsBusyProperty);
        set => SetValue(IsBusyProperty, value);
    }

    /// <summary>Status line, e.g. "Loaded 3 of 5 customers".</summary>
    public string Message
    {
        get => GetValue(MessageProperty);
        set => SetValue(MessageProperty, value);
    }

    /// <summary>0 to 100. Setting this switches the bar from "spinning" to "filling".</summary>
    public int Progress
    {
        get => GetValue(ProgressProperty);
        set
        {
            SetValue(ProgressProperty, value);
            SetValue(ProgressTextProperty, $"{value}%");
        }
    }

    /// <summary>True = animated "something is happening" bar; false = real percentage bar.</summary>
    public bool IsIndeterminate
    {
        get => GetValue(IsIndeterminateProperty);
        set => SetValue(IsIndeterminateProperty, value);
    }

    public string ProgressText => GetValue(ProgressTextProperty);
```

**Why it works**

- `AvaloniaProperty.Register` is called **once, statically**, per property. The ordinary C# property is just a typed wrapper around `GetValue` / `SetValue`.
- When `SetValue` changes a StyledProperty, Avalonia notifies every binding, so the XAML (`{Binding #Root.IsBusy}`) updates automatically. `#Root` means "the element named `Root`" which is the `UserControl` itself.
- This is Avalonia's version of WPF's `DependencyProperty`.

</details>

## TODO 14 - `Begin` and `End`

**Goal:** two convenience methods so callers need one line instead of five.

**Hints**

- `Begin(string message)`: set `Message`, set `Progress = 0`, clear `ProgressText`, set `IsIndeterminate = true`, then `IsBusy = true`.
- `End()`: `IsBusy = false`.
- To clear `ProgressText` from inside the class, use `SetValue(ProgressTextProperty, "")`.

**Verify (after TODO 13 and 14):** `dotnet test --filter "FullyQualifiedName~BusyIndicator_"`

<details>
<summary>Show solution</summary>

Replace both stub methods (`Begin` and `End`) with:

```csharp
    /// <summary>Convenience: show the indicator in its initial "no percentage known yet" state.</summary>
    public void Begin(string message)
    {
        Message = message;
        Progress = 0;
        SetValue(ProgressTextProperty, "");
        IsIndeterminate = true;
        IsBusy = true;
    }

    /// <summary>Convenience: hide the indicator.</summary>
    public void End() => IsBusy = false;

```

**Why it works**

- `Begin` starts in **indeterminate** mode ("something is happening, no percentage yet"). When the first progress event arrives (TODO 19a) the bar switches to a real percentage.
- Packaging this as a control means any window can show feedback with one line of XAML and three bindable properties. The control knows nothing about `CustomerService`.

</details>

## TODO 15 - Wire the service events to the control

**File:** `AsyncLab.Gui/MainWindow.axaml.cs`, in the constructor.

**Goal:** when the service raises its events, the `BusyIndicator` (`Busy`) reacts.

**Hints**

- `OperationStarted` calls `Busy.Begin("Loading customers...")`. A lambda `(_, _) => ...` is the shortest form.
- `ProgressChanged` calls the existing method `OnProgressChanged`. `OperationCompleted` calls `OnOperationCompleted`.
- Use `+=`.

<details>
<summary>Show solution</summary>

Put these three lines in the constructor, after `InitializeComponent();` and before the clock code:

```csharp
        _service.OperationStarted   += (_, _) => Busy.Begin("Loading customers...");
        _service.ProgressChanged    += OnProgressChanged;
        _service.OperationCompleted += OnOperationCompleted;
```

**Why it works**

- The service knows nothing about `BusyIndicator`. **This window is the glue** between the two. That separation is why each piece is reusable and testable.
- Events fire on the thread that runs that line of code. Because `LoadCustomersAsync` awaits **without** `ConfigureAwait(false)`, the code after each `await` resumes on the UI thread, so these handlers can safely touch controls.

</details>

## TODO 16 - Blocking button (the problem, on purpose)

**Goal:** call the **blocking** `LoadCustomers` on the UI thread so you can see what goes wrong.

**Hints**

- `Busy.Begin("Loading (blocking)...");` then `SetButtonsEnabled(false);`
- `var customers = _service.LoadCustomers(5);`
- Then `ShowCustomers(customers);`, set `StatusText.Text`, call `Busy.End();` and `SetButtonsEnabled(true);`

<details>
<summary>Show solution</summary>

```csharp
        Busy.Begin("Loading (blocking)...");          // set, but never painted
        SetButtonsEnabled(false);

        var customers = _service.LoadCustomers(5);    // UI thread stuck here for ~2 s

        ShowCustomers(customers);
        StatusText.Text = "Blocking load finished. Did the clock freeze? Did the indicator show?";
        Busy.End();
        SetButtonsEnabled(true);
```

**What to OBSERVE when you run the GUI and click "Load (blocking)"**

1. The clock **stops**.
2. The window will not respond to clicks or dragging for about 2 seconds.
3. The `BusyIndicator` **never appears**, even though we set it busy on the line before. Controls only repaint when the UI thread returns to its message loop, and we are hogging it. This is why "just show a spinner, then do the work" does not work without async.

</details>

## TODO 17 - The async load (the fix)

**Goal:** the same job without freezing. This one method serves both the "Load (async)" and "Load (async, fails)" buttons.

**Hints**

- Order of work: disable buttons and enable Cancel, create a `CancellationTokenSource` in `_cts`, then `try / catch / catch / finally`.
- Inside `try`: `var customers = await _service.LoadCustomersAsync(count: 5, cancellation: _cts.Token, failAtItem: failAtItem);`
- `catch (OperationCanceledException)` first, then `catch (Exception ex)`.
- `finally`: dispose `_cts`, set it to `null`, re-enable the buttons, disable Cancel.
- Delete the placeholder `await Task.CompletedTask;` line, and delete the `#pragma` lines around `_cts` at the top of the class.

**Verify:** `dotnet test --filter "FullyQualifiedName~ErrorButton_"`

<details>
<summary>Show solution</summary>

Replace the body of `RunAsyncLoad` (including the placeholder `await Task.CompletedTask;`) with:

```csharp
        SetButtonsEnabled(false);
        CancelButton.IsEnabled = true;
        CustomerList.ItemsSource = null;
        StatusText.Text = "Loading...";

        _cts = new CancellationTokenSource();
        try
        {
            var customers = await _service.LoadCustomersAsync(
                count: 5, cancellation: _cts.Token, failAtItem: failAtItem);

            ShowCustomers(customers);
            StatusText.Text = $"Loaded {customers.Count} customers. The UI never froze.";
        }
        catch (OperationCanceledException)
        {
            StatusText.Text = "Cancelled by user.";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Error: {ex.Message}";
        }
        finally
        {
            _cts.Dispose();
            _cts = null;
            SetButtonsEnabled(true);
            CancelButton.IsEnabled = false;
        }
```

**Why it works**

- `await` hands the UI thread back to the framework while data loads, so the window keeps repainting and responding. When the load finishes, execution **resumes on the UI thread**, which is why it is safe to touch controls afterwards.
- `AsyncButton_Click` and `ErrorButton_Click` are `async void`. **Event handlers are the one place `async void` is correct**: the framework calls them and expects no `Task` back. Everything else should return `Task`.
- `finally` guarantees the buttons are re-enabled whichever way the load ends.

</details>

## TODO 18 - Cancel button

**Goal:** ask the running load to stop.

**Hint:** `_cts` is `null` when nothing is running, so use the null-conditional operator: `_cts?.Cancel();`

**Verify:** `dotnet test --filter "FullyQualifiedName~CancelButton_"`

<details>
<summary>Show solution</summary>

```csharp
        _cts?.Cancel();
```

**Why it works**

- `Cancel()` flips the token. The service notices at its next `ThrowIfCancellationRequested()` or inside `Task.Delay`, throws `OperationCanceledException`, and your `catch` from TODO 17 reports "Cancelled by user."

</details>

## TODO 19 - Progress and completion handlers

**Goal:** the two methods that update the control from the events wired in TODO 15.

**Hints**

- **19a `OnProgressChanged`:** set `Busy.IsIndeterminate = false`, `Busy.Message = e.Message`, `Busy.Progress = e.PercentComplete`.
- **19b `OnOperationCompleted`:** one call: `Busy.End();`

**Verify:** run the whole suite: `dotnet test`. **All 13 tests should pass.**

<details>
<summary>Show solution</summary>

**19a**

```csharp
        Busy.IsIndeterminate = false;     // switch from "spinning" to a real percentage
        Busy.Message = e.Message;
        Busy.Progress = e.PercentComplete;
```

**19b**

```csharp
        Busy.End();
```

**Why it works**

- 19a flips the bar from "spinning" to a real percentage as soon as the first progress event arrives.
- 19b is the **single place** the indicator is hidden. `OperationCompleted` fires for success, cancel **and** failure (TODOs 4, 6, 7), so the UI can never get stuck "busy".

</details>

---

# Final check

### 1. Automated

```bash
dotnet test
```

Expected: `Passed! - Failed: 0, Passed: 13`.

### 2. Console

```bash
dotnet run --project AsyncLab.Console
```

Expected (timings approximate): demo 1 about 2000 ms; demo 2 prints "other work" lines while loading; demos 3 and 4 draw a progress bar; demo 5 cancels at about 1000 ms; demo 6 prints `Caught: Simulated failure while loading item 3.`; demo 7 shows about 2000 ms sequential vs about 400 ms with `Task.WhenAll`.

### 3. GUI (visual check)

```bash
dotnet run --project AsyncLab.Gui
```

| Click | Expected |
|---|---|
| **Load (blocking)** | Clock freezes, window unresponsive for about 2 s, indicator never appears |
| **Load (async)** | Clock keeps ticking, indicator fills 20% to 100%, list shows 5 customers |
| **Load (async)** then **Cancel** | Loading stops, status says "Cancelled by user." |
| **Load (async, fails)** | Status says `Error: Simulated failure while loading item 3.`, indicator hides |

---

# Troubleshooting

| Problem | Fix |
|---|---|
| `dotnet --version` is not 10.x | Install the .NET 10 SDK |
| GUI window does not open on macOS | Run from a normal terminal (not over SSH), and make sure `dotnet build` succeeded |
| Test `ReturnsTaskImmediately` fails | You are still using `Thread.Sleep`, or you forgot the `async` keyword |
| Test `Events_Fire...` fails on order | `OperationStarted` must be raised **before** the loop, `OperationCompleted` **after** it |
| Cancel test fails | Pass `cancellation` to `Task.Delay` too, and catch `OperationCanceledException` |
| Indicator never shows in the async GUI | TODO 13: you must use `StyledProperty`, not plain properties |
| `CS1998` warning: async method lacks `await` | You removed the `await` but kept `async`. Add the real `await` |
| `CS0169` / `CS0067` warnings | Delete the `#pragma` lines once you have used the field or event |

---

# Common pitfalls (read before the quiz)

- **Forgetting `await`:** the code continues immediately and exceptions are silently lost.
- **`.Result` or `.Wait()`** on a Task from the UI thread can deadlock. Use `await`.
- **`async void`** is only for event handlers. Everything else returns `Task` or `Task<T>`.
- **Touching UI from a background thread:** events fire on the thread that runs that line. Here that is the UI thread because we `await` without `ConfigureAwait(false)`.
- **Awaiting in a loop** is sequential. For independent work, start everything first, then `await Task.WhenAll(...)`.

# Stretch exercises

1. Add `LoadOrdersAsync` to `CustomerService` that raises the same three events.
2. Change TODO 16 to `await Task.Run(() => _service.LoadCustomers(5))`. Does the UI stay responsive? Does the indicator appear? What is still different from true async?
3. In Demo 7 make one of the five loads throw. What does `Task.WhenAll` throw, and where are the other errors?
4. Add a second `BusyIndicator` to the window and drive it with `IProgress<int>` instead of events.
5. Remove the `-=` lines in Demo 3. Why can that leak memory in a real application?

# Concept cheat sheet

| Keyword / type | In one line |
|---|---|
| `async` | This method may pause and resume |
| `await` | Pause here, give the thread back, resume when the awaited work finishes |
| `Task` / `Task<T>` | A handle to work in progress / a promise of a `T` later |
| `Task.Delay` | The non-blocking version of `Thread.Sleep` |
| `Task.WhenAll` | Wait for several tasks together |
| `event` + `+=` / `-=` | Publish/subscribe. The publisher never knows the subscribers |
| `IProgress<T>` | One-parameter progress reporting, UI-thread safe |
| `CancellationToken` | Cooperative cancel signal. Check it or pass it on |
| `UserControl` | A reusable piece of UI with its own XAML + code-behind |
| `StyledProperty` | A bindable property that notifies the UI when it changes |
