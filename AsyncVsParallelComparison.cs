// ====================================================================================================
// FILE: AsyncVsParallelComparison.cs
// PURPOSE: Demonstrates the fundamental differences between Async and Parallel programming
// 
// KEY DIFFERENCES:
// ┌─────────────────────────────────────────────────────────────────────────────────────────────────┐
// │ ASYNC PROGRAMMING                          │ PARALLEL PROGRAMMING                              │
// │ • Purpose: Handle I/O-bound operations     │ • Purpose: Speed up CPU-bound operations          │
// │ • Threads: Releases thread while waiting   │ • Threads: Uses multiple threads simultaneously   │
// │ • Goal: Responsiveness & Scalability       │ • Goal: Performance & Throughput                  │
// │ • Example: HTTP calls, file I/O, DB queries│ • Example: Image processing, calculations         │
// │ • Keywords: async, await, Task             │ • Keywords: Parallel.For, Task.Run, PLINQ         │
// └─────────────────────────────────────────────────────────────────────────────────────────────────┘
// ====================================================================================================

using System.Diagnostics;

namespace AsyncPatterns;

/// <summary>
/// ╔══════════════════════════════════════════════════════════════════════════════╗
/// ║            ASYNC vs PARALLEL PROGRAMMING - COMPARISON CLASS                  ║
/// ╠══════════════════════════════════════════════════════════════════════════════╣
/// ║ This class demonstrates the key differences between:                         ║
/// ║ 1. Async Programming - For I/O-bound operations (non-blocking)              ║
/// ║ 2. Parallel Programming - For CPU-bound operations (multi-threading)        ║
/// ║ 3. Combining Both - Getting the best of both worlds                         ║
/// ╚══════════════════════════════════════════════════════════════════════════════╝
/// </summary>
public class AsyncVsParallelComparison
{
    // ================================================================================================
    // SECTION 1: ASYNC PROGRAMMING - I/O BOUND OPERATIONS
    // ================================================================================================
    //
    // ┌─────────────────────────────────────────────────────────────────────────────────────────────┐
    // │ WHAT IS ASYNC?                                                                              │
    // │ Async programming is about WAITING EFFICIENTLY. When you call an API, read a file,         │
    // │ or query a database, your code is just WAITING for a response. During this wait,           │
    // │ async releases the thread so it can do other work.                                          │
    // │                                                                                             │
    // │ ANALOGY: Restaurant Waiter                                                                  │
    // │ A waiter doesn't stand at the kitchen waiting for one order to cook.                       │
    // │ They take multiple orders, and the kitchen notifies them when food is ready.               │
    // │ The waiter (thread) is FREE to serve other customers while waiting.                         │
    // │                                                                                             │
    // │ TIMELINE (1 thread, 3 requests):                                                            │
    // │ ───────────────────────────────────────────────────────────────►                            │
    // │ Request 1: [Start]....waiting.....[Resume][Done]                                            │
    // │ Request 2:        [Start]....waiting.....[Resume][Done]                                     │
    // │ Request 3:               [Start]....waiting.....[Done]                                      │
    // │                    ↑ Thread is FREE here, not blocked!                                      │
    // └─────────────────────────────────────────────────────────────────────────────────────────────┘

    /// <summary>
    /// Demonstrates async programming for I/O-bound operations.
    /// Simulates downloading data from 3 APIs - note how thread is released during waits.
    /// </summary>
    public async Task DemonstrateAsyncProgrammingAsync()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("ASYNC PROGRAMMING DEMO - I/O Bound Operations");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        Console.WriteLine("Scenario: Download data from 3 APIs");
        Console.WriteLine("Key Point: Thread is RELEASED during each await\n");

        var sw = Stopwatch.StartNew();

        // APPROACH 1: Sequential async (one after another)
        Console.WriteLine("--- Approach 1: Sequential Async ---");
        var seqStart = sw.ElapsedMilliseconds;

        var data1 = await DownloadDataAsync("API-1", 1000);
        var data2 = await DownloadDataAsync("API-2", 1000);
        var data3 = await DownloadDataAsync("API-3", 1000);

        Console.WriteLine($"Sequential completed in {sw.ElapsedMilliseconds - seqStart}ms\n");
        Console.WriteLine("Note: Sequential takes 3 seconds (1+1+1) because we wait for each.\n");

        // APPROACH 2: Concurrent async with Task.WhenAll
        Console.WriteLine("--- Approach 2: Concurrent Async (Task.WhenAll) ---");
        var concStart = sw.ElapsedMilliseconds;

        // Start ALL tasks at once - they run concurrently
        var task1 = DownloadDataAsync("API-1", 1000);
        var task2 = DownloadDataAsync("API-2", 1000);
        var task3 = DownloadDataAsync("API-3", 1000);

        // Wait for all to complete
        var results = await Task.WhenAll(task1, task2, task3);

        Console.WriteLine($"Concurrent completed in {sw.ElapsedMilliseconds - concStart}ms\n");
        Console.WriteLine("Note: Concurrent takes ~1 second because all downloads happen at same time!\n");

        Console.WriteLine("KEY INSIGHT:");
        Console.WriteLine("├── Async is about WAITING EFFICIENTLY for I/O");
        Console.WriteLine("├── Thread is released during await (can serve other requests)");
        Console.WriteLine("├── NOT about using multiple threads");
        Console.WriteLine("└── Perfect for: HTTP calls, file I/O, database queries\n");
    }

    /// <summary>
    /// Simulates an I/O operation (like an HTTP request).
    /// In real code, this would be HttpClient.GetStringAsync() or similar.
    /// </summary>
    private async Task<string> DownloadDataAsync(string apiName, int delayMs)
    {
        Console.WriteLine($"  [{apiName}] Starting download on Thread {Environment.CurrentManagedThreadId}");
        
        // This simulates an I/O operation - thread is RELEASED during this await
        await Task.Delay(delayMs);
        
        Console.WriteLine($"  [{apiName}] Completed on Thread {Environment.CurrentManagedThreadId}");
        return $"Data from {apiName}";
    }

    // ================================================================================================
    // SECTION 2: PARALLEL PROGRAMMING - CPU BOUND OPERATIONS
    // ================================================================================================
    //
    // ┌─────────────────────────────────────────────────────────────────────────────────────────────┐
    // │ WHAT IS PARALLEL?                                                                           │
    // │ Parallel programming is about DOING WORK SIMULTANEOUSLY using multiple CPU cores.          │
    // │ Instead of one worker doing 10 tasks, you have 4 workers each doing ~2-3 tasks.           │
    // │                                                                                             │
    // │ ANALOGY: Construction Workers                                                               │
    // │ To build a house faster, you hire MORE workers. Each worker works on a different           │
    // │ part of the house AT THE SAME TIME. This speeds up the total construction time.            │
    // │                                                                                             │
    // │ TIMELINE (4 threads working simultaneously):                                                │
    // │ Thread 1: [=====Task 1=====]                                                                │
    // │ Thread 2: [=====Task 2=====]                                                                │
    // │ Thread 3: [=====Task 3=====]                                                                │
    // │ Thread 4: [=====Task 4=====]                                                                │
    // │ ───────────────────────────────────────────────────────────────►                            │
    // │           ↑ All 4 execute at the EXACT same time on different CPU cores!                   │
    // └─────────────────────────────────────────────────────────────────────────────────────────────┘

    /// <summary>
    /// Demonstrates parallel programming for CPU-bound operations.
    /// Simulates processing images - note how multiple threads work simultaneously.
    /// </summary>
    public void DemonstrateParallelProgramming()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("PARALLEL PROGRAMMING DEMO - CPU Bound Operations");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        Console.WriteLine("Scenario: Process 8 images (apply filters - CPU intensive work)");
        Console.WriteLine($"Available CPU cores: {Environment.ProcessorCount}\n");

        var images = Enumerable.Range(1, 8).Select(i => $"Image_{i}").ToList();

        // APPROACH 1: Sequential processing (one thread)
        Console.WriteLine("--- Approach 1: Sequential (Single Thread) ---");
        var sw = Stopwatch.StartNew();

        foreach (var image in images)
        {
            ProcessImage(image);
        }

        Console.WriteLine($"Sequential completed in {sw.ElapsedMilliseconds}ms\n");

        // APPROACH 2: Parallel processing (multiple threads)
        Console.WriteLine("--- Approach 2: Parallel (Multiple Threads) ---");
        sw.Restart();

        Parallel.ForEach(images, image =>
        {
            ProcessImage(image);
        });

        Console.WriteLine($"Parallel completed in {sw.ElapsedMilliseconds}ms\n");

        Console.WriteLine("KEY INSIGHT:");
        Console.WriteLine("├── Parallel is about using MULTIPLE CPU CORES");
        Console.WriteLine("├── Uses multiple threads to do work AT THE SAME TIME");
        Console.WriteLine("├── Speed improvement depends on number of CPU cores");
        Console.WriteLine("└── Perfect for: Image processing, calculations, data crunching\n");
    }

    /// <summary>
    /// Simulates a CPU-bound operation (like applying filters to an image).
    /// This keeps the CPU busy - it's not waiting for I/O.
    /// </summary>
    private void ProcessImage(string imageName)
    {
        Console.WriteLine($"  [{imageName}] Processing on Thread {Environment.CurrentManagedThreadId}");
        
        // Simulate CPU-intensive work (NOT I/O)
        // In real code: apply filters, resize, compress, etc.
        var result = 0;
        for (int i = 0; i < 10_000_000; i++)
        {
            result += i % 100;
        }
        
        Console.WriteLine($"  [{imageName}] Completed on Thread {Environment.CurrentManagedThreadId}");
    }

    // ================================================================================================
    // SECTION 3: THE WRONG WAY - COMMON MISTAKES
    // ================================================================================================
    //
    // ┌─────────────────────────────────────────────────────────────────────────────────────────────┐
    // │ COMMON MISTAKES:                                                                            │
    // │                                                                                             │
    // │ ❌ Using Parallel.ForEach for I/O operations                                                │
    // │    → Wastes threads! They just sit and wait for I/O.                                        │
    // │                                                                                             │
    // │ ❌ Using async/await for CPU-intensive work without Task.Run                                │
    // │    → Doesn't parallelize! Still single-threaded.                                            │
    // │                                                                                             │
    // │ ❌ Using Task.Run for I/O operations                                                        │
    // │    → Wastes a thread pool thread just to wait!                                              │
    // └─────────────────────────────────────────────────────────────────────────────────────────────┘

    /// <summary>
    /// Shows the wrong way to use parallel for I/O operations.
    /// </summary>
    public void DemonstrateWrongWayParallelForIO()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("❌ WRONG WAY: Using Parallel.ForEach for I/O");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        var urls = new[] { "url1", "url2", "url3" };

        Console.WriteLine("Problem: Parallel.ForEach creates threads that just SIT AND WAIT!");
        Console.WriteLine("         This wastes thread pool threads.\n");

        // ❌ WRONG: Multiple threads just waiting for I/O
        Console.WriteLine("❌ Wrong approach (wastes threads):");
        Console.WriteLine(@"
        Parallel.ForEach(urls, url =>
        {
            var data = httpClient.GetStringAsync(url).Result; // Thread blocked waiting!
        });
        ");

        // ✅ CORRECT: Single thread initiates all, waits efficiently
        Console.WriteLine("✅ Correct approach (async with Task.WhenAll):");
        Console.WriteLine(@"
        var tasks = urls.Select(url => httpClient.GetStringAsync(url));
        var results = await Task.WhenAll(tasks); // Thread released while waiting!
        ");
    }

    // ================================================================================================
    // SECTION 4: COMBINING ASYNC AND PARALLEL
    // ================================================================================================
    //
    // ┌─────────────────────────────────────────────────────────────────────────────────────────────┐
    // │ WHEN TO COMBINE:                                                                            │
    // │ Sometimes you need BOTH! For example:                                                       │
    // │ 1. Download multiple files (I/O) → Use async + Task.WhenAll                                │
    // │ 2. Process each file's content (CPU) → Use Parallel.ForEach                                │
    // │                                                                                             │
    // │ PATTERN:                                                                                    │
    // │ async Task ProcessAsync()                                                                   │
    // │ {                                                                                           │
    // │     // Step 1: Download all files in parallel (I/O-bound)                                   │
    // │     var files = await DownloadAllAsync();                                                   │
    // │                                                                                             │
    // │     // Step 2: Process files in parallel on CPU (CPU-bound)                                 │
    // │     Parallel.ForEach(files, file => ProcessFile(file));                                    │
    // │ }                                                                                           │
    // └─────────────────────────────────────────────────────────────────────────────────────────────┘

    /// <summary>
    /// Demonstrates combining async and parallel programming.
    /// </summary>
    public async Task DemonstrateCombinedApproachAsync()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("COMBINED APPROACH - Async + Parallel Together");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        Console.WriteLine("Scenario: Download 4 images, then process each (apply filters)\n");

        var sw = Stopwatch.StartNew();

        // Step 1: Download images concurrently (async - I/O bound)
        Console.WriteLine("--- Step 1: Download images (Async - I/O bound) ---");
        var downloadTasks = new[]
        {
            DownloadDataAsync("Image-1", 500),
            DownloadDataAsync("Image-2", 500),
            DownloadDataAsync("Image-3", 500),
            DownloadDataAsync("Image-4", 500)
        };

        var downloadedImages = await Task.WhenAll(downloadTasks);
        Console.WriteLine($"Downloads completed in {sw.ElapsedMilliseconds}ms\n");

        // Step 2: Process images in parallel (CPU bound)
        Console.WriteLine("--- Step 2: Process images (Parallel - CPU bound) ---");
        var processStart = sw.ElapsedMilliseconds;

        Parallel.ForEach(downloadedImages, image =>
        {
            ProcessImage(image);
        });

        Console.WriteLine($"Processing completed in {sw.ElapsedMilliseconds - processStart}ms\n");

        Console.WriteLine($"Total time: {sw.ElapsedMilliseconds}ms\n");

        Console.WriteLine("KEY INSIGHT:");
        Console.WriteLine("├── Use ASYNC for I/O operations (downloads, API calls)");
        Console.WriteLine("├── Use PARALLEL for CPU operations (processing, calculations)");
        Console.WriteLine("└── Combine them for maximum efficiency!\n");
    }

    // ================================================================================================
    // SECTION 5: SUMMARY COMPARISON
    // ================================================================================================

    /// <summary>
    /// Prints a summary comparison of async vs parallel.
    /// </summary>
    public void PrintSummary()
    {
        Console.WriteLine(@"
╔════════════════════════════════════════════════════════════════════════════════╗
║                     ASYNC vs PARALLEL - SUMMARY                                ║
╠════════════════════════════════════════════════════════════════════════════════╣
║                                                                                ║
║  ASYNC PROGRAMMING                      PARALLEL PROGRAMMING                   ║
║  ══════════════════                     ═════════════════════                  ║
║                                                                                ║
║  Purpose:                               Purpose:                               ║
║  Handle I/O-bound work efficiently      Speed up CPU-bound work                ║
║                                                                                ║
║  How it works:                          How it works:                          ║
║  Thread is RELEASED during wait         Multiple threads work SIMULTANEOUSLY   ║
║                                                                                ║
║  Keywords:                              Keywords:                              ║
║  async, await, Task, Task<T>            Parallel.For, Parallel.ForEach,        ║
║  Task.WhenAll, Task.WhenAny             Task.Run, PLINQ                        ║
║                                                                                ║
║  Best for:                              Best for:                              ║
║  • HTTP/API calls                       • Image/video processing               ║
║  • File I/O                             • Complex calculations                 ║
║  • Database queries                     • Data transformation                  ║
║  • Any external service calls           • Number crunching                     ║
║                                                                                ║
║  Threads used:                          Threads used:                          ║
║  Often just 1 (released during wait)    Multiple (one per CPU core)            ║
║                                                                                ║
║  Scales by:                             Scales by:                             ║
║  Handling more concurrent requests      Adding more CPU cores                  ║
║                                                                                ║
╠════════════════════════════════════════════════════════════════════════════════╣
║  GOLDEN RULE:                                                                  ║
║  ════════════                                                                  ║
║  • Waiting for something external? → Use ASYNC                                 ║
║  • Doing heavy computation? → Use PARALLEL                                     ║
║  • Both? → Combine them!                                                       ║
╚════════════════════════════════════════════════════════════════════════════════╝
");
    }

    /// <summary>
    /// Runs all demonstrations.
    /// </summary>
    public async Task RunAllDemosAsync()
    {
        Console.Clear();
        Console.WriteLine("╔══════════════════════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║         ASYNC vs PARALLEL PROGRAMMING - COMPLETE COMPARISON                 ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════════════════════╝\n");

        // Demo 1: Async programming
        await DemonstrateAsyncProgrammingAsync();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
        Console.WriteLine("\n");

        // Demo 2: Parallel programming
        DemonstrateParallelProgramming();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
        Console.WriteLine("\n");

        // Demo 3: Combined approach
        await DemonstrateCombinedApproachAsync();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
        Console.WriteLine("\n");

        // Summary
        PrintSummary();
    }
}
