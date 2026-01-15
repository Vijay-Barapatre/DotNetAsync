// ====================================================================================================
// FILE: ParallelProgrammingUseCases.cs
// PURPOSE: Comprehensive demonstration of all Parallel Programming patterns in .NET Core
// 
// TABLE OF CONTENTS:
// -----------------
// 1. Parallel.For - Basic parallel loop (Line ~60)
// 2. Parallel.ForEach - Parallel collection processing (Line ~150)
// 3. Parallel.Invoke - Run multiple actions simultaneously (Line ~240)
// 4. PLINQ (Parallel LINQ) - Parallel queries (Line ~320)
// 5. Task.Run for CPU-bound work (Line ~420)
// 6. Partitioning - Custom data partitioning (Line ~510)
// 7. Thread-Safe Collections - ConcurrentBag, ConcurrentDictionary (Line ~600)
// 8. Parallel with Degree of Parallelism control (Line ~700)
// 9. Parallel with Cancellation (Line ~780)
// 10. Parallel with Exception Handling (Line ~860)
// 11. Producer-Consumer Pattern (Line ~950)
// 12. MapReduce Pattern (Line ~1050)
// ====================================================================================================

using System.Collections.Concurrent;
using System.Diagnostics;

namespace AsyncPatterns;

/// <summary>
/// ╔══════════════════════════════════════════════════════════════════════════════╗
/// ║              PARALLEL PROGRAMMING PATTERNS - COMPLETE GUIDE                  ║
/// ╠══════════════════════════════════════════════════════════════════════════════╣
/// ║ This class demonstrates all major parallel programming patterns in .NET.    ║
/// ║                                                                              ║
/// ║ KEY CONCEPTS:                                                                ║
/// ║ • Parallel programming uses MULTIPLE CPU CORES simultaneously               ║
/// ║ • Best for CPU-bound operations (calculations, processing)                  ║
/// ║ • NOT for I/O-bound operations (use async for those)                        ║
/// ║ • Thread safety is critical when sharing data                               ║
/// ╚══════════════════════════════════════════════════════════════════════════════╝
/// </summary>
public class ParallelProgrammingUseCases
{
    // ================================================================================================
    // USE CASE 1: PARALLEL.FOR - BASIC PARALLEL LOOP
    // ================================================================================================
    //
    // ┌─────────────────────────────────────────────────────────────────────────────────────────────┐
    // │ PURPOSE:                                                                                    │
    // │ Execute a for loop where iterations run in PARALLEL across multiple CPU cores.             │
    // │                                                                                             │
    // │ HOW IT WORKS:                                                                               │
    // │ 1. The iteration space is divided into chunks (partitions)                                  │
    // │ 2. Each partition is assigned to a different thread                                         │
    // │ 3. Threads execute their iterations simultaneously                                          │
    // │ 4. Method returns when ALL iterations complete                                              │
    // │                                                                                             │
    // │ COMPARISON:                                                                                 │
    // │ Regular for:    [1][2][3][4][5][6][7][8] → Sequential, one at a time                       │
    // │ Parallel.For:   [1,2][3,4][5,6][7,8]     → Parallel, multiple at once                      │
    // │                                                                                             │
    // │ WHEN TO USE:                                                                                │
    // │ • Processing arrays/collections with index-based access                                     │
    // │ • When iterations are INDEPENDENT (don't depend on each other)                              │
    // │ • CPU-intensive work per iteration                                                          │
    // │                                                                                             │
    // │ COMMON MISTAKES:                                                                            │
    // │ ❌ Modifying shared state without thread safety                                             │
    // │ ❌ Using when each iteration is too small (overhead > benefit)                              │
    // │ ❌ Expecting iterations to run in order                                                     │
    // │                                                                                             │
    // │ BEST PRACTICES:                                                                             │
    // │ ✅ Keep iterations independent                                                              │
    // │ ✅ Use thread-local variables when needed                                                   │
    // │ ✅ Consider the overhead vs benefit                                                         │
    // └─────────────────────────────────────────────────────────────────────────────────────────────┘

    /// <summary>
    /// Demonstrates basic Parallel.For usage.
    /// Simulates processing data with CPU-intensive calculations.
    /// </summary>
    public void DemonstrateParallelFor()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("USE CASE 1: Parallel.For - Basic Parallel Loop");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        const int dataSize = 1000;
        var data = new double[dataSize];
        var results = new double[dataSize];

        // Initialize data
        for (int i = 0; i < dataSize; i++)
            data[i] = i;

        // --- Sequential For Loop ---
        Console.WriteLine("--- Sequential for loop ---");
        var sw = Stopwatch.StartNew();

        for (int i = 0; i < dataSize; i++)
        {
            results[i] = PerformCpuIntensiveCalculation(data[i]);
        }

        Console.WriteLine($"Sequential completed in {sw.ElapsedMilliseconds}ms\n");

        // --- Parallel.For ---
        Console.WriteLine("--- Parallel.For ---");
        sw.Restart();

        // Parallel.For signature: (fromInclusive, toExclusive, body)
        // Returns ParallelLoopResult with completion status
        ParallelLoopResult result = Parallel.For(0, dataSize, i =>
        {
            // This body executes on MULTIPLE threads simultaneously
            // Each iteration should be INDEPENDENT
            results[i] = PerformCpuIntensiveCalculation(data[i]);
        });

        Console.WriteLine($"Parallel.For completed in {sw.ElapsedMilliseconds}ms");
        Console.WriteLine($"Is completed: {result.IsCompleted}\n");

        // Show speedup
        Console.WriteLine($"Available CPU cores: {Environment.ProcessorCount}");
        Console.WriteLine("Note: Actual speedup depends on work per iteration and core count\n");
    }

    /// <summary>
    /// Demonstrates Parallel.For with thread-local state.
    /// Useful when each thread needs its own accumulator or resource.
    /// </summary>
    public void DemonstrateParallelForWithLocalState()
    {
        Console.WriteLine("--- Parallel.For with Thread-Local State ---\n");

        const int dataSize = 100000;
        var numbers = Enumerable.Range(1, dataSize).ToArray();
        long totalSum = 0;

        // Parallel.For with local state avoids lock contention
        // Each thread maintains its own local sum, then combines at the end
        Parallel.For(
            fromInclusive: 0,
            toExclusive: dataSize,
            // localInit: Creates thread-local state (runs once per thread)
            localInit: () => 0L,
            // body: Runs for each iteration, receives and returns local state
            body: (index, loopState, localSum) =>
            {
                // Add to LOCAL sum (no thread contention!)
                return localSum + numbers[index];
            },
            // localFinally: Combines local results into final result
            localFinally: localSum =>
            {
                // Thread-safe addition to shared total
                Interlocked.Add(ref totalSum, localSum);
            }
        );

        Console.WriteLine($"Sum of 1 to {dataSize}: {totalSum}");
        Console.WriteLine($"Expected: {(long)dataSize * (dataSize + 1) / 2}\n");
    }

    // ================================================================================================
    // USE CASE 2: PARALLEL.FOREACH - PARALLEL COLLECTION PROCESSING
    // ================================================================================================
    //
    // ┌─────────────────────────────────────────────────────────────────────────────────────────────┐
    // │ PURPOSE:                                                                                    │
    // │ Process a collection in parallel, where each item is handled independently.                │
    // │                                                                                             │
    // │ HOW IT WORKS:                                                                               │
    // │ 1. Collection is partitioned into chunks                                                    │
    // │ 2. Each chunk is processed by a different thread                                            │
    // │ 3. Items within a chunk are processed sequentially by that thread                           │
    // │ 4. Chunks are processed in parallel                                                         │
    // │                                                                                             │
    // │ WHEN TO USE:                                                                                │
    // │ • Processing files in a directory                                                           │
    // │ • Image processing for multiple images                                                      │
    // │ • Any collection where items are processed independently                                    │
    // │                                                                                             │
    // │ COMMON MISTAKES:                                                                            │
    // │ ❌ Modifying the source collection during iteration                                         │
    // │ ❌ Using for I/O-bound work (use async instead)                                             │
    // │ ❌ Not considering partitioning for small collections                                       │
    // │                                                                                             │
    // │ BEST PRACTICES:                                                                             │
    // │ ✅ Ensure items are processed independently                                                 │
    // │ ✅ Use for CPU-bound operations only                                                        │
    // │ ✅ Consider Parallel.ForEachAsync for mixed I/O scenarios                                   │
    // └─────────────────────────────────────────────────────────────────────────────────────────────┘

    /// <summary>
    /// Demonstrates Parallel.ForEach for collection processing.
    /// Simulates processing a batch of files.
    /// </summary>
    public void DemonstrateParallelForEach()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("USE CASE 2: Parallel.ForEach - Collection Processing");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        var files = Enumerable.Range(1, 20).Select(i => $"file_{i}.txt").ToList();
        var processedFiles = new ConcurrentBag<string>(); // Thread-safe collection

        Console.WriteLine($"Processing {files.Count} files in parallel...\n");

        var sw = Stopwatch.StartNew();

        // Parallel.ForEach processes collection items in parallel
        Parallel.ForEach(files, file =>
        {
            // Each file is processed by potentially different thread
            var threadId = Environment.CurrentManagedThreadId;
            Console.WriteLine($"  [{file}] Processing on Thread {threadId}");

            // Simulate CPU-intensive file processing
            SimulateCpuWork(50);

            // Add to thread-safe collection
            processedFiles.Add($"{file} processed by Thread {threadId}");
        });

        Console.WriteLine($"\nCompleted in {sw.ElapsedMilliseconds}ms");
        Console.WriteLine($"Processed {processedFiles.Count} files\n");
    }

    /// <summary>
    /// Demonstrates Parallel.ForEachAsync for mixed I/O and CPU scenarios.
    /// Available in .NET 6+
    /// </summary>
    public async Task DemonstrateParallelForEachAsyncAsync()
    {
        Console.WriteLine("--- Parallel.ForEachAsync (for mixed scenarios) ---\n");

        var urls = Enumerable.Range(1, 10).Select(i => $"https://api.example.com/data/{i}").ToList();

        // ParallelOptions controls degree of parallelism
        var options = new ParallelOptions
        {
            MaxDegreeOfParallelism = 4 // Limit concurrent operations
        };

        await Parallel.ForEachAsync(urls, options, async (url, cancellationToken) =>
        {
            Console.WriteLine($"  Fetching {url} on Thread {Environment.CurrentManagedThreadId}");
            
            // Simulates async HTTP request
            await Task.Delay(100, cancellationToken);
            
            Console.WriteLine($"  Completed {url}");
        });

        Console.WriteLine("\nAll URLs processed\n");
    }

    // ================================================================================================
    // USE CASE 3: PARALLEL.INVOKE - RUN MULTIPLE ACTIONS SIMULTANEOUSLY
    // ================================================================================================
    //
    // ┌─────────────────────────────────────────────────────────────────────────────────────────────┐
    // │ PURPOSE:                                                                                    │
    // │ Execute multiple DIFFERENT actions in parallel. Unlike For/ForEach which run               │
    // │ the same operation on different data, Invoke runs different operations.                    │
    // │                                                                                             │
    // │ HOW IT WORKS:                                                                               │
    // │ 1. Pass multiple Action delegates to Parallel.Invoke                                        │
    // │ 2. Each action runs on a separate thread (potentially)                                      │
    // │ 3. Method returns when ALL actions complete                                                 │
    // │                                                                                             │
    // │ WHEN TO USE:                                                                                │
    // │ • Running independent operations that don't share data                                      │
    // │ • Initializing multiple subsystems                                                          │
    // │ • Parallel processing of different aspects of a task                                        │
    // │                                                                                             │
    // │ EXAMPLE:                                                                                    │
    // │ Processing an order might involve:                                                          │
    // │ - Validate inventory (Action 1)                                                             │
    // │ - Calculate shipping (Action 2)                                                             │
    // │ - Apply discounts (Action 3)                                                                │
    // │ All three can run simultaneously!                                                           │
    // └─────────────────────────────────────────────────────────────────────────────────────────────┘

    /// <summary>
    /// Demonstrates Parallel.Invoke for running different actions simultaneously.
    /// </summary>
    public void DemonstrateParallelInvoke()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("USE CASE 3: Parallel.Invoke - Multiple Different Actions");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        Console.WriteLine("Running 3 different tasks in parallel...\n");

        var sw = Stopwatch.StartNew();

        // Each action runs on a potentially different thread
        Parallel.Invoke(
            // Action 1: Process data
            () =>
            {
                Console.WriteLine($"[Action 1] Processing data on Thread {Environment.CurrentManagedThreadId}");
                SimulateCpuWork(200);
                Console.WriteLine($"[Action 1] Completed");
            },
            // Action 2: Generate report
            () =>
            {
                Console.WriteLine($"[Action 2] Generating report on Thread {Environment.CurrentManagedThreadId}");
                SimulateCpuWork(150);
                Console.WriteLine($"[Action 2] Completed");
            },
            // Action 3: Update cache
            () =>
            {
                Console.WriteLine($"[Action 3] Updating cache on Thread {Environment.CurrentManagedThreadId}");
                SimulateCpuWork(100);
                Console.WriteLine($"[Action 3] Completed");
            }
        );

        Console.WriteLine($"\nAll actions completed in {sw.ElapsedMilliseconds}ms");
        Console.WriteLine("Note: Total time is ~max(200,150,100) = ~200ms, not sum!\n");
    }

    // ================================================================================================
    // USE CASE 4: PLINQ (PARALLEL LINQ)
    // ================================================================================================
    //
    // ┌─────────────────────────────────────────────────────────────────────────────────────────────┐
    // │ PURPOSE:                                                                                    │
    // │ Add parallelism to LINQ queries with minimal code changes using .AsParallel()              │
    // │                                                                                             │
    // │ HOW IT WORKS:                                                                               │
    // │ 1. Call .AsParallel() on any IEnumerable<T>                                                │
    // │ 2. Subsequent LINQ operations run in parallel                                               │
    // │ 3. Results are merged automatically                                                         │
    // │                                                                                             │
    // │ KEY METHODS:                                                                                │
    // │ • AsParallel() - Enable parallel processing                                                 │
    // │ • AsOrdered() - Preserve element order (slower)                                             │
    // │ • WithDegreeOfParallelism() - Control thread count                                          │
    // │ • ForAll() - Execute action without merging                                                 │
    // │                                                                                             │
    // │ WHEN TO USE:                                                                                │
    // │ • Complex LINQ queries on large datasets                                                    │
    // │ • When transformation per element is CPU-intensive                                          │
    // │ • When order doesn't matter (or use AsOrdered)                                              │
    // │                                                                                             │
    // │ COMMON MISTAKES:                                                                            │
    // │ ❌ Using on small collections (overhead > benefit)                                          │
    // │ ❌ Expecting ordered results without AsOrdered()                                            │
    // │ ❌ Side effects in Select/Where predicates                                                  │
    // │                                                                                             │
    // │ BEST PRACTICES:                                                                             │
    // │ ✅ Profile before and after to verify speedup                                               │
    // │ ✅ Use AsOrdered() only when necessary                                                      │
    // │ ✅ Consider WithExecutionMode(ParallelExecutionMode.ForceParallelism) for testing          │
    // └─────────────────────────────────────────────────────────────────────────────────────────────┘

    /// <summary>
    /// Demonstrates PLINQ - Parallel LINQ queries.
    /// </summary>
    public void DemonstratePlinq()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("USE CASE 4: PLINQ - Parallel LINQ Queries");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        var numbers = Enumerable.Range(1, 10000).ToArray();

        // --- Regular LINQ (Sequential) ---
        Console.WriteLine("--- Regular LINQ (Sequential) ---");
        var sw = Stopwatch.StartNew();

        var sequentialResult = numbers
            .Where(n => IsPrime(n))
            .Select(n => n * n)
            .ToList();

        Console.WriteLine($"Found {sequentialResult.Count} primes in {sw.ElapsedMilliseconds}ms\n");

        // --- PLINQ (Parallel) ---
        Console.WriteLine("--- PLINQ (Parallel) ---");
        sw.Restart();

        var parallelResult = numbers
            .AsParallel()               // Enable parallel processing
            .Where(n => IsPrime(n))     // Filter runs in parallel
            .Select(n => n * n)         // Transform runs in parallel
            .ToList();                  // Results are merged

        Console.WriteLine($"Found {parallelResult.Count} primes in {sw.ElapsedMilliseconds}ms\n");

        // --- PLINQ with Options ---
        Console.WriteLine("--- PLINQ with Options ---");
        sw.Restart();

        var orderedResult = numbers
            .AsParallel()
            .AsOrdered()                         // Preserve original order
            .WithDegreeOfParallelism(4)          // Use max 4 threads
            .Where(n => IsPrime(n))
            .Select(n => n * n)
            .ToList();

        Console.WriteLine($"Found {orderedResult.Count} primes (ordered) in {sw.ElapsedMilliseconds}ms\n");
    }

    /// <summary>
    /// Demonstrates PLINQ ForAll for side-effect operations.
    /// </summary>
    public void DemonstratePlinqForAll()
    {
        Console.WriteLine("--- PLINQ ForAll (Side Effects) ---\n");

        var items = Enumerable.Range(1, 10);

        // ForAll executes action for each item in parallel
        // Does NOT merge results - useful for side effects
        items.AsParallel().ForAll(item =>
        {
            Console.WriteLine($"Processing item {item} on Thread {Environment.CurrentManagedThreadId}");
        });

        Console.WriteLine();
    }

    // ================================================================================================
    // USE CASE 5: TASK.RUN FOR CPU-BOUND WORK
    // ================================================================================================
    //
    // ┌─────────────────────────────────────────────────────────────────────────────────────────────┐
    // │ PURPOSE:                                                                                    │
    // │ Offload CPU-bound work to a thread pool thread, keeping UI responsive or                   │
    // │ running multiple CPU operations concurrently.                                               │
    // │                                                                                             │
    // │ HOW IT DIFFERS FROM PARALLEL:                                                               │
    // │ • Task.Run: Run one operation on thread pool                                                │
    // │ • Parallel.For/ForEach: Run many iterations in parallel                                     │
    // │                                                                                             │
    // │ WHEN TO USE:                                                                                │
    // │ • Offloading CPU work from UI thread                                                        │
    // │ • Running a few independent CPU operations concurrently                                     │
    // │ • When you need to await CPU-bound work                                                     │
    // │                                                                                             │
    // │ COMMON MISTAKES:                                                                            │
    // │ ❌ Using Task.Run for I/O (wastes thread pool thread)                                       │
    // │ ❌ Using in ASP.NET for scalability (doesn't help, may hurt)                                │
    // │ ❌ Excessive nesting of Task.Run                                                            │
    // │                                                                                             │
    // │ BEST PRACTICES:                                                                             │
    // │ ✅ Use for truly CPU-bound operations                                                       │
    // │ ✅ Combine with await for responsive applications                                           │
    // │ ✅ Consider ConfigureAwait(false) for library code                                          │
    // └─────────────────────────────────────────────────────────────────────────────────────────────┘

    /// <summary>
    /// Demonstrates Task.Run for CPU-bound work.
    /// </summary>
    public async Task DemonstrateTaskRunAsync()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("USE CASE 5: Task.Run for CPU-Bound Work");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        Console.WriteLine($"Main thread: {Environment.CurrentManagedThreadId}\n");

        // Single CPU-bound operation on thread pool
        Console.WriteLine("--- Single Task.Run ---");
        var result = await Task.Run(() =>
        {
            Console.WriteLine($"CPU work running on Thread {Environment.CurrentManagedThreadId}");
            return PerformCpuIntensiveCalculation(42);
        });
        Console.WriteLine($"Result: {result}\n");

        // Multiple CPU operations in parallel
        Console.WriteLine("--- Multiple Task.Run in Parallel ---");
        var sw = Stopwatch.StartNew();

        var task1 = Task.Run(() => PerformCpuIntensiveCalculation(100));
        var task2 = Task.Run(() => PerformCpuIntensiveCalculation(200));
        var task3 = Task.Run(() => PerformCpuIntensiveCalculation(300));

        // Wait for all to complete
        var results = await Task.WhenAll(task1, task2, task3);

        Console.WriteLine($"Completed 3 calculations in {sw.ElapsedMilliseconds}ms");
        Console.WriteLine($"Results: {string.Join(", ", results)}\n");
    }

    // ================================================================================================
    // USE CASE 6: CUSTOM PARTITIONING
    // ================================================================================================
    //
    // ┌─────────────────────────────────────────────────────────────────────────────────────────────┐
    // │ PURPOSE:                                                                                    │
    // │ Control how data is divided among threads for optimal load balancing.                      │
    // │                                                                                             │
    // │ PARTITIONING STRATEGIES:                                                                    │
    // │ • Range Partitioning: Divide into contiguous chunks (good for arrays)                       │
    // │ • Chunk Partitioning: Take small chunks dynamically (good for uneven work)                  │
    // │ • Hash Partitioning: Group by hash value                                                    │
    // │                                                                                             │
    // │ WHY CUSTOM PARTITIONING:                                                                    │
    // │ • Default partitioning may not be optimal                                                   │
    // │ • Some items take longer to process than others                                             │
    // │ • Want to reduce per-iteration overhead                                                     │
    // │                                                                                             │
    // │ BEST PRACTICES:                                                                             │
    // │ ✅ Use Partitioner.Create for arrays (efficient range partitioning)                         │
    // │ ✅ Consider chunk size based on work per item                                               │
    // │ ✅ Profile different partitioning strategies                                                │
    // └─────────────────────────────────────────────────────────────────────────────────────────────┘

    /// <summary>
    /// Demonstrates custom partitioning for load balancing.
    /// </summary>
    public void DemonstrateCustomPartitioning()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("USE CASE 6: Custom Partitioning");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        var data = Enumerable.Range(1, 100).ToArray();

        // --- Default Partitioning ---
        Console.WriteLine("--- Default Partitioning ---");
        var sw = Stopwatch.StartNew();

        Parallel.ForEach(data, item =>
        {
            SimulateCpuWork(item % 10); // Varying work per item
        });

        Console.WriteLine($"Default partitioning: {sw.ElapsedMilliseconds}ms\n");

        // --- Range Partitioning (for arrays) ---
        Console.WriteLine("--- Range Partitioning ---");
        sw.Restart();

        // Partitioner.Create creates an efficient partitioner for arrays
        var rangePartitioner = Partitioner.Create(0, data.Length);

        Parallel.ForEach(rangePartitioner, range =>
        {
            // Each thread processes a contiguous range
            Console.WriteLine($"Thread {Environment.CurrentManagedThreadId}: Processing range [{range.Item1}..{range.Item2})");
            for (int i = range.Item1; i < range.Item2; i++)
            {
                SimulateCpuWork(data[i] % 10);
            }
        });

        Console.WriteLine($"Range partitioning: {sw.ElapsedMilliseconds}ms\n");

        // --- Chunk Partitioning (dynamic load balancing) ---
        Console.WriteLine("--- Chunk Partitioning (dynamic) ---");
        sw.Restart();

        // Chunk partitioning takes small chunks dynamically - better for uneven work
        var chunkPartitioner = Partitioner.Create(data, loadBalance: true);

        Parallel.ForEach(chunkPartitioner, item =>
        {
            SimulateCpuWork(item % 10);
        });

        Console.WriteLine($"Chunk partitioning: {sw.ElapsedMilliseconds}ms\n");
    }

    // ================================================================================================
    // USE CASE 7: THREAD-SAFE COLLECTIONS
    // ================================================================================================
    //
    // ┌─────────────────────────────────────────────────────────────────────────────────────────────┐
    // │ PURPOSE:                                                                                    │
    // │ Safely share data between parallel threads without explicit locking.                       │
    // │                                                                                             │
    // │ CONCURRENT COLLECTIONS:                                                                     │
    // │ • ConcurrentBag<T>: Unordered collection, efficient add/take                                │
    // │ • ConcurrentQueue<T>: Thread-safe FIFO queue                                                │
    // │ • ConcurrentStack<T>: Thread-safe LIFO stack                                                │
    // │ • ConcurrentDictionary<K,V>: Thread-safe dictionary                                         │
    // │ • BlockingCollection<T>: Bounded/blocking collection                                        │
    // │                                                                                             │
    // │ WHY USE THEM:                                                                               │
    // │ • Lock-free or minimal locking internally                                                   │
    // │ • Designed for high concurrency                                                             │
    // │ • Safer than manual locking                                                                 │
    // │                                                                                             │
    // │ COMMON MISTAKES:                                                                            │
    // │ ❌ Using regular List<T> in parallel code                                                   │
    // │ ❌ Check-then-act patterns (race conditions)                                                │
    // │                                                                                             │
    // │ BEST PRACTICES:                                                                             │
    // │ ✅ Use appropriate collection for your access pattern                                       │
    // │ ✅ Use atomic methods like GetOrAdd, AddOrUpdate                                            │
    // │ ✅ Consider capacity hints for better performance                                           │
    // └─────────────────────────────────────────────────────────────────────────────────────────────┘

    /// <summary>
    /// Demonstrates thread-safe concurrent collections.
    /// </summary>
    public void DemonstrateConcurrentCollections()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("USE CASE 7: Thread-Safe Concurrent Collections");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        // --- ConcurrentBag<T> ---
        Console.WriteLine("--- ConcurrentBag<T> (unordered collection) ---");
        var bag = new ConcurrentBag<int>();

        Parallel.For(0, 100, i =>
        {
            bag.Add(i);  // Thread-safe add
        });

        Console.WriteLine($"Bag contains {bag.Count} items\n");

        // --- ConcurrentDictionary<K,V> ---
        Console.WriteLine("--- ConcurrentDictionary<K,V> ---");
        var dict = new ConcurrentDictionary<string, int>();

        Parallel.For(0, 1000, i =>
        {
            var key = $"key_{i % 10}";

            // GetOrAdd: Atomic get-or-add operation
            dict.GetOrAdd(key, _ => 0);

            // AddOrUpdate: Atomic add-or-update operation
            dict.AddOrUpdate(
                key,
                addValue: 1,
                updateValueFactory: (k, oldValue) => oldValue + 1
            );
        });

        Console.WriteLine("Word frequencies (simulated):");
        foreach (var kvp in dict.OrderBy(x => x.Key))
        {
            Console.WriteLine($"  {kvp.Key}: {kvp.Value}");
        }
        Console.WriteLine();

        // --- ConcurrentQueue<T> ---
        Console.WriteLine("--- ConcurrentQueue<T> (FIFO) ---");
        var queue = new ConcurrentQueue<string>();

        // Producers add items
        Parallel.For(0, 10, i =>
        {
            queue.Enqueue($"Item_{i}");
        });

        // Consumer takes items
        while (queue.TryDequeue(out var item))
        {
            Console.WriteLine($"  Dequeued: {item}");
        }
        Console.WriteLine();
    }

    // ================================================================================================
    // USE CASE 8: CONTROLLING DEGREE OF PARALLELISM
    // ================================================================================================
    //
    // ┌─────────────────────────────────────────────────────────────────────────────────────────────┐
    // │ PURPOSE:                                                                                    │
    // │ Limit how many threads run in parallel to manage resources.                                │
    // │                                                                                             │
    // │ WHY LIMIT PARALLELISM:                                                                      │
    // │ • Prevent overwhelming the system                                                           │
    // │ • Share CPU with other processes                                                            │
    // │ • Limit connections to external resources                                                   │
    // │ • Memory constraints                                                                        │
    // │                                                                                             │
    // │ DEFAULT BEHAVIOR:                                                                           │
    // │ Without limits, parallel operations use as many threads as the runtime decides,            │
    // │ typically based on CPU cores.                                                               │
    // │                                                                                             │
    // │ BEST PRACTICES:                                                                             │
    // │ ✅ Use Environment.ProcessorCount as a baseline                                             │
    // │ ✅ Consider the type of work (CPU vs memory bound)                                          │
    // │ ✅ Test different values to find optimal                                                    │
    // └─────────────────────────────────────────────────────────────────────────────────────────────┘

    /// <summary>
    /// Demonstrates controlling the degree of parallelism.
    /// </summary>
    public void DemonstrateDegreeOfParallelism()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("USE CASE 8: Controlling Degree of Parallelism");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        Console.WriteLine($"Available processors: {Environment.ProcessorCount}\n");

        var data = Enumerable.Range(1, 20).ToList();

        // --- Unlimited (default) ---
        Console.WriteLine("--- Unlimited parallelism (default) ---");
        var threadsUsed = new ConcurrentBag<int>();

        Parallel.ForEach(data, item =>
        {
            threadsUsed.Add(Environment.CurrentManagedThreadId);
            SimulateCpuWork(20);
        });

        Console.WriteLine($"Threads used: {threadsUsed.Distinct().Count()}\n");

        // --- Limited to 2 threads ---
        Console.WriteLine("--- Limited to 2 threads ---");
        threadsUsed = new ConcurrentBag<int>();

        var options = new ParallelOptions
        {
            MaxDegreeOfParallelism = 2  // Only use 2 threads
        };

        Parallel.ForEach(data, options, item =>
        {
            threadsUsed.Add(Environment.CurrentManagedThreadId);
            SimulateCpuWork(20);
        });

        Console.WriteLine($"Threads used: {threadsUsed.Distinct().Count()}\n");

        // --- Sequential (MaxDegree = 1) ---
        Console.WriteLine("--- Sequential (MaxDegree = 1) ---");
        threadsUsed = new ConcurrentBag<int>();

        options = new ParallelOptions
        {
            MaxDegreeOfParallelism = 1  // Forces sequential execution
        };

        Parallel.ForEach(data, options, item =>
        {
            threadsUsed.Add(Environment.CurrentManagedThreadId);
            SimulateCpuWork(20);
        });

        Console.WriteLine($"Threads used: {threadsUsed.Distinct().Count()} (sequential)\n");
    }

    // ================================================================================================
    // USE CASE 9: PARALLEL WITH CANCELLATION
    // ================================================================================================
    //
    // ┌─────────────────────────────────────────────────────────────────────────────────────────────┐
    // │ PURPOSE:                                                                                    │
    // │ Gracefully stop parallel operations before completion.                                     │
    // │                                                                                             │
    // │ HOW IT WORKS:                                                                               │
    // │ 1. Create CancellationTokenSource                                                           │
    // │ 2. Pass token via ParallelOptions                                                           │
    // │ 3. Cancel the source when needed                                                            │
    // │ 4. OperationCanceledException is thrown                                                     │
    // │                                                                                             │
    // │ TWO WAYS TO CHECK:                                                                          │
    // │ • token.ThrowIfCancellationRequested()                                                      │
    // │ • loopState.Stop() or loopState.Break()                                                     │
    // │                                                                                             │
    // │ DIFFERENCE:                                                                                 │
    // │ • Stop(): Stop as soon as possible, don't start new iterations                              │
    // │ • Break(): Complete all iterations before current index, then stop                          │
    // │                                                                                             │
    // │ BEST PRACTICES:                                                                             │
    // │ ✅ Check cancellation at regular intervals                                                  │
    // │ ✅ Handle OperationCanceledException appropriately                                          │
    // │ ✅ Dispose CancellationTokenSource                                                          │
    // └─────────────────────────────────────────────────────────────────────────────────────────────┘

    /// <summary>
    /// Demonstrates cancellation in parallel operations.
    /// </summary>
    public void DemonstrateParallelCancellation()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("USE CASE 9: Parallel with Cancellation");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        // --- Method 1: CancellationToken ---
        Console.WriteLine("--- Cancellation with CancellationToken ---");

        using var cts = new CancellationTokenSource();

        // Cancel after 100ms
        cts.CancelAfter(100);

        var options = new ParallelOptions
        {
            CancellationToken = cts.Token
        };

        try
        {
            Parallel.For(0, 1000, options, i =>
            {
                Console.WriteLine($"Processing {i}...");
                SimulateCpuWork(50);
                options.CancellationToken.ThrowIfCancellationRequested();
            });
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Operation was cancelled!\n");
        }

        // --- Method 2: ParallelLoopState.Stop() ---
        Console.WriteLine("--- Stopping with ParallelLoopState.Stop() ---");

        var foundValue = false;
        var result = -1;

        Parallel.For(0, 1000, (i, loopState) =>
        {
            if (loopState.IsStopped)
                return; // Another iteration already stopped

            if (i == 42) // Found what we're looking for
            {
                result = i;
                foundValue = true;
                loopState.Stop(); // Stop all iterations ASAP
                Console.WriteLine($"Found target at {i}, stopping!");
                return;
            }

            SimulateCpuWork(5);
        });

        Console.WriteLine($"Found value: {foundValue}, Result: {result}\n");

        // --- Method 3: ParallelLoopState.Break() ---
        Console.WriteLine("--- Breaking with ParallelLoopState.Break() ---");

        Parallel.For(0, 100, (i, loopState) =>
        {
            Console.WriteLine($"Processing {i}");
            
            if (i >= 10)
            {
                loopState.Break(); // Complete iterations < 10, then stop
            }

            SimulateCpuWork(10);
        });

        Console.WriteLine("Break completed - iterations below break point are guaranteed complete\n");
    }

    // ================================================================================================
    // USE CASE 10: PARALLEL EXCEPTION HANDLING
    // ================================================================================================
    //
    // ┌─────────────────────────────────────────────────────────────────────────────────────────────┐
    // │ PURPOSE:                                                                                    │
    // │ Handle exceptions that occur during parallel operations.                                   │
    // │                                                                                             │
    // │ HOW IT WORKS:                                                                               │
    // │ • Multiple iterations may throw exceptions                                                  │
    // │ • All exceptions are collected into AggregateException                                      │
    // │ • AggregateException is thrown after parallel operation completes                           │
    // │                                                                                             │
    // │ HANDLING STRATEGIES:                                                                        │
    // │ • Catch AggregateException and examine InnerExceptions                                      │
    // │ • Use .Handle() to selectively handle exceptions                                            │
    // │ • Use .Flatten() for nested AggregateExceptions                                             │
    // │                                                                                             │
    // │ BEST PRACTICES:                                                                             │
    // │ ✅ Always catch AggregateException around Parallel operations                               │
    // │ ✅ Log all inner exceptions, not just the first                                             │
    // │ ✅ Consider if one failure should stop all processing                                       │
    // └─────────────────────────────────────────────────────────────────────────────────────────────┘

    /// <summary>
    /// Demonstrates exception handling in parallel operations.
    /// </summary>
    public void DemonstrateParallelExceptionHandling()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("USE CASE 10: Parallel Exception Handling");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        // --- Basic AggregateException handling ---
        Console.WriteLine("--- AggregateException handling ---");

        try
        {
            Parallel.For(0, 10, i =>
            {
                if (i == 3 || i == 7)
                {
                    throw new InvalidOperationException($"Error at iteration {i}");
                }
                Console.WriteLine($"Processed {i}");
            });
        }
        catch (AggregateException ae)
        {
            Console.WriteLine($"\nCaught AggregateException with {ae.InnerExceptions.Count} exceptions:");
            foreach (var ex in ae.InnerExceptions)
            {
                Console.WriteLine($"  - {ex.Message}");
            }
        }
        Console.WriteLine();

        // --- Using Handle() for selective handling ---
        Console.WriteLine("--- Selective handling with Handle() ---");

        try
        {
            Parallel.For(0, 10, i =>
            {
                if (i == 3)
                    throw new InvalidOperationException("Invalid op");
                if (i == 7)
                    throw new ArgumentException("Bad argument");
            });
        }
        catch (AggregateException ae)
        {
            // Handle returns true for handled exceptions
            // Exceptions where Handle returns false are re-thrown
            ae.Handle(ex =>
            {
                if (ex is InvalidOperationException)
                {
                    Console.WriteLine($"Handled InvalidOperationException: {ex.Message}");
                    return true; // Handled
                }
                return false; // Not handled, will be re-thrown
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unhandled exception: {ex.Message}");
        }
        Console.WriteLine();
    }

    // ================================================================================================
    // USE CASE 11: PRODUCER-CONSUMER PATTERN
    // ================================================================================================
    //
    // ┌─────────────────────────────────────────────────────────────────────────────────────────────┐
    // │ PURPOSE:                                                                                    │
    // │ Decouple data production from data consumption using a shared buffer.                      │
    // │                                                                                             │
    // │ HOW IT WORKS:                                                                               │
    // │ 1. Producer(s) add items to BlockingCollection                                              │
    // │ 2. Consumer(s) take items from BlockingCollection                                           │
    // │ 3. BlockingCollection handles synchronization                                               │
    // │ 4. Producer calls CompleteAdding() when done                                                │
    // │ 5. Consumers exit when collection is completed and empty                                    │
    // │                                                                                             │
    // │ WHEN TO USE:                                                                                │
    // │ • Pipeline processing                                                                       │
    // │ • Background processing with queue                                                          │
    // │ • Work distribution among multiple workers                                                  │
    // │                                                                                             │
    // │ BEST PRACTICES:                                                                             │
    // │ ✅ Set bounded capacity to control memory                                                   │
    // │ ✅ Always call CompleteAdding when producer is done                                         │
    // │ ✅ Use GetConsumingEnumerable for clean consumer loops                                      │
    // └─────────────────────────────────────────────────────────────────────────────────────────────┘

    /// <summary>
    /// Demonstrates the producer-consumer pattern with BlockingCollection.
    /// </summary>
    public async Task DemonstrateProducerConsumerAsync()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("USE CASE 11: Producer-Consumer Pattern");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        // Bounded collection - blocks producer if full
        using var collection = new BlockingCollection<int>(boundedCapacity: 5);

        // Start producer task
        var producerTask = Task.Run(() =>
        {
            Console.WriteLine("[Producer] Starting...");
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"[Producer] Adding item {i}");
                collection.Add(i); // Blocks if collection is full
                Thread.Sleep(100); // Simulate work
            }
            collection.CompleteAdding(); // Signal no more items
            Console.WriteLine("[Producer] Completed adding");
        });

        // Start consumer tasks
        var consumerTask1 = Task.Run(() =>
        {
            Console.WriteLine("[Consumer 1] Starting...");
            foreach (var item in collection.GetConsumingEnumerable())
            {
                Console.WriteLine($"[Consumer 1] Processing item {item}");
                Thread.Sleep(200); // Simulate processing
            }
            Console.WriteLine("[Consumer 1] Done");
        });

        var consumerTask2 = Task.Run(() =>
        {
            Console.WriteLine("[Consumer 2] Starting...");
            foreach (var item in collection.GetConsumingEnumerable())
            {
                Console.WriteLine($"[Consumer 2] Processing item {item}");
                Thread.Sleep(200); // Simulate processing
            }
            Console.WriteLine("[Consumer 2] Done");
        });

        await Task.WhenAll(producerTask, consumerTask1, consumerTask2);
        Console.WriteLine("\nProducer-Consumer completed\n");
    }

    // ================================================================================================
    // USE CASE 12: MAPREDUCE PATTERN
    // ================================================================================================
    //
    // ┌─────────────────────────────────────────────────────────────────────────────────────────────┐
    // │ PURPOSE:                                                                                    │
    // │ Process large datasets in parallel using Map (transform) and Reduce (aggregate) phases.   │
    // │                                                                                             │
    // │ HOW IT WORKS:                                                                               │
    // │ 1. Map Phase: Transform each item independently (parallel)                                  │
    // │ 2. Reduce Phase: Combine/aggregate results                                                  │
    // │                                                                                             │
    // │ EXAMPLE: Word Count                                                                         │
    // │ Map: Each document → count words in that document                                           │
    // │ Reduce: Combine all word counts into final totals                                           │
    // │                                                                                             │
    // │ IMPLEMENTATION IN .NET:                                                                     │
    // │ • Use PLINQ for simple MapReduce                                                            │
    // │ • Use Parallel.For with thread-local state for custom reduction                             │
    // │                                                                                             │
    // │ BEST PRACTICES:                                                                             │
    // │ ✅ Make map operations independent                                                          │
    // │ ✅ Use efficient merge strategies for reduce                                                │
    // │ ✅ Consider partitioning for large datasets                                                 │
    // └─────────────────────────────────────────────────────────────────────────────────────────────┘

    /// <summary>
    /// Demonstrates MapReduce pattern for word counting.
    /// </summary>
    public void DemonstrateMapReducePattern()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("USE CASE 12: MapReduce Pattern");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        // Sample documents
        var documents = new[]
        {
            "the quick brown fox jumps over the lazy dog",
            "the dog barked at the fox",
            "a quick brown dog ran fast",
            "the lazy fox sleeps all day"
        };

        Console.WriteLine("--- Word Count using MapReduce ---\n");

        // PHASE 1: MAP - Transform each document into word counts (parallel)
        var mappedResults = documents
            .AsParallel()
            .SelectMany(doc =>
            {
                // Each document is processed independently
                Console.WriteLine($"[Map] Processing on Thread {Environment.CurrentManagedThreadId}: \"{doc.Substring(0, Math.Min(20, doc.Length))}...\"");
                
                return doc.Split(' ')
                    .GroupBy(word => word.ToLower())
                    .Select(g => new KeyValuePair<string, int>(g.Key, g.Count()));
            });

        // PHASE 2: REDUCE - Combine all word counts
        var finalCounts = mappedResults
            .GroupBy(kvp => kvp.Key)
            .ToDictionary(
                g => g.Key,
                g => g.Sum(kvp => kvp.Value)
            );

        Console.WriteLine("\n[Reduce] Final word counts:");
        foreach (var kvp in finalCounts.OrderByDescending(x => x.Value).Take(10))
        {
            Console.WriteLine($"  '{kvp.Key}': {kvp.Value}");
        }
        Console.WriteLine();

        // --- Using Parallel.For with local state (more efficient reduce) ---
        Console.WriteLine("--- Efficient reduction with Parallel.For ---");

        var localCounts = new ConcurrentDictionary<string, int>();

        Parallel.ForEach(
            documents,
            // Local init: each thread gets its own dictionary
            () => new Dictionary<string, int>(),
            // Body: count words into local dictionary
            (doc, loopState, localDict) =>
            {
                foreach (var word in doc.Split(' '))
                {
                    var key = word.ToLower();
                    localDict[key] = localDict.GetValueOrDefault(key) + 1;
                }
                return localDict;
            },
            // Finally: merge local dictionary into concurrent dictionary
            localDict =>
            {
                foreach (var kvp in localDict)
                {
                    localCounts.AddOrUpdate(kvp.Key, kvp.Value, (k, v) => v + kvp.Value);
                }
            }
        );

        Console.WriteLine("Parallel.For word counts:");
        foreach (var kvp in localCounts.OrderByDescending(x => x.Value).Take(5))
        {
            Console.WriteLine($"  '{kvp.Key}': {kvp.Value}");
        }
        Console.WriteLine();
    }

    // ================================================================================================
    // HELPER METHODS
    // ================================================================================================

    /// <summary>
    /// Simulates CPU-intensive work by spinning for approximately the specified milliseconds.
    /// </summary>
    private void SimulateCpuWork(int approximateMilliseconds)
    {
        var sw = Stopwatch.StartNew();
        while (sw.ElapsedMilliseconds < approximateMilliseconds)
        {
            // Busy-wait to simulate CPU work
            var x = Math.Sqrt(DateTime.Now.Ticks);
        }
    }

    /// <summary>
    /// Performs a CPU-intensive calculation.
    /// </summary>
    private double PerformCpuIntensiveCalculation(double input)
    {
        double result = input;
        for (int i = 0; i < 100000; i++)
        {
            result = Math.Sqrt(result * result + i);
        }
        return result;
    }

    /// <summary>
    /// Checks if a number is prime (CPU-intensive for large numbers).
    /// </summary>
    private bool IsPrime(int number)
    {
        if (number < 2) return false;
        if (number == 2) return true;
        if (number % 2 == 0) return false;

        for (int i = 3; i <= Math.Sqrt(number); i += 2)
        {
            if (number % i == 0) return false;
        }
        return true;
    }

    // ================================================================================================
    // RUN ALL DEMOS
    // ================================================================================================

    /// <summary>
    /// Runs all parallel programming demonstrations.
    /// </summary>
    public async Task RunAllDemosAsync()
    {
        Console.Clear();
        Console.WriteLine("╔══════════════════════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║           PARALLEL PROGRAMMING PATTERNS - COMPLETE GUIDE                    ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════════════════════╝\n");

        void WaitForKey()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            Console.WriteLine("\n");
        }

        DemonstrateParallelFor();
        DemonstrateParallelForWithLocalState();
        WaitForKey();

        DemonstrateParallelForEach();
        await DemonstrateParallelForEachAsyncAsync();
        WaitForKey();

        DemonstrateParallelInvoke();
        WaitForKey();

        DemonstratePlinq();
        DemonstratePlinqForAll();
        WaitForKey();

        await DemonstrateTaskRunAsync();
        WaitForKey();

        DemonstrateCustomPartitioning();
        WaitForKey();

        DemonstrateConcurrentCollections();
        WaitForKey();

        DemonstrateDegreeOfParallelism();
        WaitForKey();

        DemonstrateParallelCancellation();
        WaitForKey();

        DemonstrateParallelExceptionHandling();
        WaitForKey();

        await DemonstrateProducerConsumerAsync();
        WaitForKey();

        DemonstrateMapReducePattern();

        Console.WriteLine("\n✅ All parallel programming demos completed!\n");
    }
}
