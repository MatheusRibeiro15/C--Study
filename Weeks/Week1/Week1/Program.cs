using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

/*
 * ============================================================
 * WEEK 1 - ADVANCED C# FUNDAMENTALS
 *
 * Topics:
 * - async / await
 * - Task and concurrency
 * - Advanced LINQ
 * - Records (advanced usage)
 * - Pattern Matching
 * - Nullable Reference Types
 *
 * Target: International .NET backend interviews
 * ============================================================
 */

namespace Week1
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== ADVANCED C# REVIEW ===\n");

            await AsyncAwaitExample();
            TaskCompositionExample();
            AdvancedLinqExample();
            RecordsAdvancedExample();
            PatternMatchingExample();
            NullableReferenceTypesExample();

            Console.WriteLine("\n=== END ===");
            Console.ReadLine();
        }

        // ============================================================
        // 1. ASYNC / AWAIT
        // ============================================================

        static async Task AsyncAwaitExample()
        {
            Console.WriteLine("1) ASYNC / AWAIT");

            /*
             * async/await is used to handle I/O-bound operations
             * without blocking threads.
             */
            var result = await SimulateApiCallAsync();

            Console.WriteLine($"API result: {result}\n");
        }

        static async Task<string> SimulateApiCallAsync()
        {
            await Task.Delay(1000); // Simulates network latency
            return "Success";
        }


        // ============================================================
        // 2. TASK & CONCURRENCY
        // ============================================================

        static void TaskCompositionExample()
        {
            Console.WriteLine("2) TASK & CONCURRENCY");

            /*
             * Tasks represent asynchronous operations.
             * They can be executed in parallel and composed.
             */
            var task1 = FetchDataAsync("Users");
            var task2 = FetchDataAsync("Orders");

            Task.WaitAll(task1, task2);

            Console.WriteLine(task1.Result);
            Console.WriteLine(task2.Result);
            Console.WriteLine();
        }

        static async Task<string> FetchDataAsync(string resource)
        {
            await Task.Delay(800);
            return $"{resource} data loaded";
        }


        // ============================================================
        // 3. ADVANCED LINQ
        // ============================================================

        static void AdvancedLinqExample()
        {
            Console.WriteLine("3) ADVANCED LINQ");

            var developers = new List<Developer>
            {
                new("Ana", ".NET", 3),
                new("John", "Java", 6),
                new("Matheus", ".NET", 5),
                new("Sara", "Node", 4)
            };

            /*
             * GroupBy groups elements by a key
             */
            var groupedByStack = developers.GroupBy(d => d.Stack);

            foreach (var group in groupedByStack)
            {
                Console.WriteLine($"Stack: {group.Key}");
                foreach (var dev in group)
                {
                    Console.WriteLine($" - {dev.Name}");
                }
            }

            /*
             * Aggregate allows custom accumulation logic
             */
            var totalExperience = developers.Aggregate(
                0,
                (total, dev) => total + dev.YearsExperience
            );

            Console.WriteLine($"Total experience years: {totalExperience}\n");
        }


        // ============================================================
        // 4. RECORDS (ADVANCED)
        // ============================================================

        static void RecordsAdvancedExample()
        {
            Console.WriteLine("4) RECORDS (ADVANCED)");

            /*
             * Records support value-based equality
             * and non-destructive mutation using 'with'
             */
            var dev = new DeveloperRecord("Matheus", ".NET", 5);
            var promotedDev = dev with { YearsExperience = 6 };

            Console.WriteLine(dev);
            Console.WriteLine(promotedDev);
            Console.WriteLine();
        }

        public record DeveloperRecord(string Name, string Stack, int YearsExperience);


        // ============================================================
        // 5. PATTERN MATCHING
        // ============================================================

        static void PatternMatchingExample()
        {
            Console.WriteLine("5) PATTERN MATCHING");

            object input = new Developer("Matheus", ".NET", 5);

            /*
             * Pattern matching simplifies complex conditionals
             * by combining type checks and conditions.
             */
            var result = input switch
            {
                Developer d when d.YearsExperience >= 5 => "Senior Developer",
                Developer => "Junior Developer",
                int number when number > 0 => "Positive number",
                null => "Null value",
                _ => "Unknown type"
            };

            Console.WriteLine(result);
            Console.WriteLine();
        }

        // ============================================================
        // 6. NULLABLE REFERENCE TYPES
        // ============================================================

        static void NullableReferenceTypesExample()
        {
            Console.WriteLine("6) NULLABLE REFERENCE TYPES");

            /*
             * Nullable Reference Types help prevent NullReferenceException
             * by making nullability explicit at compile time.
             */

            string? optionalName = GetName(false);

            if (optionalName is not null)
            {
                Console.WriteLine($"Name length: {optionalName.Length}");
            }
            else
            {
                Console.WriteLine("Name not provided");
            }

            Console.WriteLine();
        }

        static string? GetName(bool returnName)
        {
            return returnName ? "Matheus" : null;
        }
    }

    // ============================================================
    // SUPPORTING TYPES
    // ============================================================

    public class Developer
    {
        public string Name { get; }
        public string Stack { get; }
        public int YearsExperience { get; }

        public Developer(string name, string stack, int yearsExperience)
        {
            Name = name;
            Stack = stack;
            YearsExperience = yearsExperience;
        }
    }
}

