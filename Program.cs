// ====================================================================================================
// FILE: Program.cs
// PURPOSE: Entry point demonstrating all async/await patterns
// ====================================================================================================

namespace AsyncPatterns;

/// <summary>
/// Main program demonstrating all async use cases.
/// Run this to see each pattern in action with explanatory output.
/// </summary>
class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("╔══════════════════════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║           .NET Core Async/Await Patterns - Complete Guide                   ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════════════════════╝");
        Console.WriteLine();

        var useCases = new AsyncUseCases();

        while (true)
        {
            PrintMenu();
            var choice = Console.ReadLine();

            if (choice == "0" || choice?.ToLower() == "exit")
            {
                Console.WriteLine("\nGoodbye! Happy async coding! 🚀");
                break;
            }

            Console.WriteLine("\n" + new string('─', 80));

            try
            {
                await RunDemoAsync(useCases, choice);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n❌ Error: {ex.Message}");
            }

            Console.WriteLine("\n" + new string('─', 80));
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            Console.Clear();
        }
    }

    static void PrintMenu()
    {
        Console.WriteLine(@"
┌──────────────────────────────────────────────────────────────────────────────┐
│                         SELECT A USE CASE TO DEMO                           │
├──────────────────────────────────────────────────────────────────────────────┤
│  1. Basic Async/Await Pattern                                                │
│  2. Task<T> - Async with Return Values                                       │
│  3. Task.WhenAll - Parallel Execution                                        │
│  4. Task.WhenAny - Racing Operations                                         │
│  5. Sequential Async Operations                                              │
│  6. Cancellation Tokens                                                      │
│  7. Exception Handling in Async                                              │
│  8. Timeout Pattern                                                          │
│  9. IAsyncEnumerable - Async Streams                                         │
│ 10. ConfigureAwait Pattern                                                   │
│ 11. Progress Reporting                                                       │
│ 12. Async Lock with SemaphoreSlim                                            │
│ 13. ValueTask Optimization                                                   │
│ 14. Async Initialization Pattern                                             │
│ 15. Run ALL Demos                                                            │
│ 16. ⭐ Async vs Parallel Comparison                                          │
│ 17. ⭐ Parallel Programming (12 Use Cases)                                   │
├──────────────────────────────────────────────────────────────────────────────┤
│  0. Exit                                                                     │
└──────────────────────────────────────────────────────────────────────────────┘

Enter your choice: ");
    }

    static async Task RunDemoAsync(AsyncUseCases useCases, string? choice)
    {
        switch (choice)
        {
            case "1":
                Console.WriteLine("📌 USE CASE 1: Basic Async/Await Pattern\n");
                await useCases.BasicAsyncAwaitAsync();
                break;

            case "2":
                Console.WriteLine("📌 USE CASE 2: Task<T> - Async with Return Values\n");
                var name = await useCases.GetUserNameAsync(1);
                Console.WriteLine($"\nFinal result: {name}");
                var user = await useCases.GetUserAsync(2);
                Console.WriteLine($"User object: {user?.Name} ({user?.Email})");
                break;

            case "3":
                Console.WriteLine("📌 USE CASE 3: Task.WhenAll - Parallel Execution\n");
                await useCases.ParallelExecutionWithWhenAllAsync();
                break;

            case "4":
                Console.WriteLine("📌 USE CASE 4: Task.WhenAny - Racing Operations\n");
                var winner = await useCases.RaceOperationsWithWhenAnyAsync();
                Console.WriteLine($"\nWinner: {winner}");
                break;

            case "5":
                Console.WriteLine("📌 USE CASE 5: Sequential Async Operations\n");
                var result = await useCases.ProcessOrderSequentiallyAsync(42);
                Console.WriteLine($"\nOrder result: {result.Message} (${result.TotalPrice})");
                break;

            case "6":
                Console.WriteLine("📌 USE CASE 6: Cancellation Tokens\n");
                await useCases.DemonstrateCancellationAsync();
                break;

            case "7":
                Console.WriteLine("📌 USE CASE 7: Exception Handling in Async\n");
                await useCases.ExceptionHandlingDemoAsync();
                break;

            case "8":
                Console.WriteLine("📌 USE CASE 8: Timeout Pattern\n");
                // Demo with short timeout (will timeout)
                await useCases.OperationWithTimeoutAsync(TimeSpan.FromSeconds(1));
                Console.WriteLine();
                // Demo with WaitAsync
                await useCases.OperationWithWaitAsyncTimeoutAsync(TimeSpan.FromSeconds(1));
                break;

            case "9":
                Console.WriteLine("📌 USE CASE 9: IAsyncEnumerable - Async Streams\n");
                await useCases.ConsumeAsyncStreamAsync();
                break;

            case "10":
                Console.WriteLine("📌 USE CASE 10: ConfigureAwait Pattern\n");
                await useCases.ConfigureAwaitComparisonAsync();
                break;

            case "11":
                Console.WriteLine("📌 USE CASE 11: Progress Reporting\n");
                await useCases.DemonstrateProgressReportingAsync();
                break;

            case "12":
                Console.WriteLine("📌 USE CASE 12: Async Lock with SemaphoreSlim\n");
                await useCases.DemonstrateRaceConditionAsync();
                break;

            case "13":
                Console.WriteLine("📌 USE CASE 13: ValueTask Optimization\n");
                await useCases.DemonstrateValueTaskAsync();
                break;

            case "14":
                Console.WriteLine("📌 USE CASE 14: Async Initialization Pattern\n");
                await useCases.DemonstrateAsyncInitializationAsync();
                break;

            case "15":
                await RunAllDemosAsync(useCases);
                break;

            case "16":
                Console.WriteLine("📌 USE CASE 16: Async vs Parallel Comparison\n");
                var comparison = new AsyncVsParallelComparison();
                await comparison.RunAllDemosAsync();
                break;

            case "17":
                Console.WriteLine("📌 USE CASE 17: Parallel Programming (12 Use Cases)\n");
                var parallelUseCases = new ParallelProgrammingUseCases();
                await parallelUseCases.RunAllDemosAsync();
                break;

            default:
                Console.WriteLine("Invalid choice. Please try again.");
                break;
        }
    }

    static async Task RunAllDemosAsync(AsyncUseCases useCases)
    {
        Console.WriteLine("🚀 Running ALL demos...\n");

        for (int i = 1; i <= 14; i++)
        {
            Console.WriteLine($"\n{'═'.ToString().PadRight(80, '═')}");
            await RunDemoAsync(useCases, i.ToString());
            Console.WriteLine();
        }

        Console.WriteLine("\n✅ All demos completed!");
    }
}
