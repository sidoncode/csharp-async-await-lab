using AsyncLab.ConsoleApp;

// Entry point (provided - you do not need to change this file).
//
// 'async Task Main' (top-level await) lets Main itself use await.
//
// Usage:   dotnet run             -> runs all seven demos
//          dotnet run -- 3        -> runs only demo 3
//
// Any demo whose TODO is not finished yet prints a "[TODO]" line instead of crashing the program.

int? only = args.Length > 0 && int.TryParse(args[0], out int n) ? n : null;

Console.WriteLine("=== Async / Await Lab - console demos ===");

await Run(1, () => { Demos.Demo1_Blocking(); return Task.CompletedTask; });
await Run(2, Demos.Demo2_Async);
await Run(3, Demos.Demo3_Events);
await Run(4, Demos.Demo4_IProgress);
await Run(5, Demos.Demo5_Cancellation);
await Run(6, Demos.Demo6_Exceptions);
await Run(7, Demos.Demo7_Parallel);

Console.WriteLine();
Console.WriteLine("All demos finished.");

async Task Run(int number, Func<Task> demo)
{
    if (only is not null && only != number) return;
    try
    {
        await demo();
    }
    catch (NotImplementedException ex)
    {
        Console.WriteLine();
        Console.WriteLine($"DEMO {number}: [TODO] {ex.Message}");
    }
}
