using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CSharpFundamentalsWeek0
{
    /*
     * ============================================================
     * WEEK 0 - C# FUNDAMENTALS REVIEW
     *
     * This file demonstrates the core concepts of C#:
     * - Basic types and variables
     * - Classes and objects
     * - Records and immutability
     * - Collections and LINQ
     * - Async / Await
     *
     * Target audience: Backend developers preparing for
     * international (.NET) job interviews.
     * ============================================================
     */

    internal class Program
    {
        /*
         * Entry point of the application.
         * 
         * async Task Main is commonly used in modern .NET applications
         * to allow asynchronous operations at the top level.
         */
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== C# FUNDAMENTALS - WEEK 0 REVIEW ===\n");

            // Demonstrates basic data types and variables
            BasicTypes();

            // Demonstrates object-oriented programming basics
            ClassesAndMethods();

            // Demonstrates records and immutability
            RecordsExample();

            // Demonstrates collections and LINQ queries
            LinqExample();

            // Demonstrates asynchronous programming
            await AsyncAwaitExample();

            Console.WriteLine("\n=== END OF REVIEW ===");
        }

        // ------------------------------------------------------------
        // 1. BASIC TYPES AND VARIABLES
        // ------------------------------------------------------------
        static void BasicTypes()
        {
            Console.WriteLine("1) BASIC TYPES AND VARIABLES");

            // Value types
            int age = 30;                 // Integer number
            double salary = 8500.50;      // Floating-point number
            bool isRemote = true;         // Boolean (true / false)

            // Reference type
            string name = "Matheus";      // String is immutable in C#

            /*
             * 'var' allows the compiler to infer the type at compile time.
             * It does NOT mean dynamic typing.
             * The type is still strongly typed.
             */
            var country = "Brazil";       // Compiler infers string
            var experienceYears = 5;      // Compiler infers int

            Console.WriteLine($"{name}, {age} years old, from {country}");
            Console.WriteLine($"Experience: {experienceYears} years | Remote: {isRemote}");
            Console.WriteLine();
        }

        // ------------------------------------------------------------
        // 2. CLASSES, OBJECTS AND METHODS
        // ------------------------------------------------------------
        static void ClassesAndMethods()
        {
            Console.WriteLine("2) CLASSES, OBJECTS AND METHODS");

            /*
             * Creating an instance of a class (object).
             * This allocates memory for a reference type.
             */
            var developer = new Developer(
                name: "Matheus",
                mainStack: ".NET",
                experienceYears: 5
            );

            /*
             * Calling an instance method.
             * Encapsulation: behavior belongs to the object.
             */
            developer.Introduce();
            Console.WriteLine();
        }

        // ------------------------------------------------------------
        // 3. RECORDS (IMMUTABILITY & VALUE OBJECTS)
        // ------------------------------------------------------------
        static void RecordsExample()
        {
            Console.WriteLine("3) RECORDS AND IMMUTABILITY");

            /*
             * Records are reference types with value-based equality.
             * They are commonly used for DTOs and value objects.
             */
            var job1 = new Job("Backend Developer", "USA", true);

            /*
             * 'with' expression creates a copy with modified values.
             * This keeps immutability, which is important for
             * thread safety and predictable behavior.
             */
            var job2 = job1 with { IsRemote = false };

            Console.WriteLine(job1);
            Console.WriteLine(job2);
            Console.WriteLine();
        }

        // ------------------------------------------------------------
        // 4. COLLECTIONS AND LINQ
        // ------------------------------------------------------------
        static void LinqExample()
        {
            Console.WriteLine("4) COLLECTIONS AND LINQ");

            /*
             * List<T> is a generic collection.
             * Generics provide type safety and performance.
             */
            var developers = new List<Developer>
            {
                new Developer("Ana", ".NET", 3),
                new Developer("John", "Java", 6),
                new Developer("Matheus", ".NET", 5),
                new Developer("Sara", "Node.js", 4)
            };

            /*
             * LINQ allows querying collections using a functional style.
             * Where   -> filtering
             * Select  -> projection
             * ToList  -> materialization
             */
            var dotNetDevelopers = developers
                .Where(d => d.MainStack == ".NET")
                .Select(d => d.Name)
                .ToList();

            Console.WriteLine("Developers with .NET stack:");
            dotNetDevelopers.ForEach(Console.WriteLine);

            /*
             * Any() checks if at least one element
             * matches the given condition.
             */
            bool hasSeniorDeveloper = developers.Any(d => d.ExperienceYears >= 5);

            Console.WriteLine($"Has senior developer? {hasSeniorDeveloper}");
            Console.WriteLine();
        }

        // ------------------------------------------------------------
        // 5. ASYNC / AWAIT AND TASK
        // ------------------------------------------------------------
        static async Task AsyncAwaitExample()
        {
            Console.WriteLine("5) ASYNC / AWAIT");

            Console.WriteLine("Fetching data...");

            /*
             * await releases the thread while the task is running.
             * This is critical for scalability in web applications.
             */
            var result = await FetchDataAsync();

            Console.WriteLine($"Result: {result}");
            Console.WriteLine();
        }

        static async Task<string> FetchDataAsync()
        {
            /*
             * Simulates an I/O-bound operation, such as:
             * - HTTP request
             * - Database call
             * - File access
             */
            await Task.Delay(1500);

            return "Data loaded successfully";
        }
    }

    // ------------------------------------------------------------
    // SUPPORTING TYPES
    // ------------------------------------------------------------

    /*
     * Class example:
     * - Reference type
     * - Encapsulates data and behavior
     */
    public class Developer
    {
        // Read-only properties (immutable after construction)
        public string Name { get; }
        public string MainStack { get; }
        public int ExperienceYears { get; }

        /*
         * Constructor initializes the object state.
         */
        public Developer(string name, string mainStack, int experienceYears)
        {
            Name = name;
            MainStack = mainStack;
            ExperienceYears = experienceYears;
        }

        /*
         * Instance method representing behavior.
         */
        public void Introduce()
        {
            Console.WriteLine(
                $"Hi, I'm {Name}, a {MainStack} developer with {ExperienceYears} years of experience."
            );
        }
    }

    /*
     * Record example:
     * - Immutable by default
     * - Value-based equality
     * - Very common for DTOs and API responses
     */
    public record Job(string Title, string Country, bool IsRemote);
}
