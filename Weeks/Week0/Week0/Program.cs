using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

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

// ============================================================
// ENTRY POINT (Top-Level Statements)
// ============================================================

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
Console.ReadLine(); // Keeps console open

// ============================================================
// 1. BASIC TYPES AND VARIABLES
// ============================================================

static void BasicTypes()
{
    Console.WriteLine("1) BASIC TYPES AND VARIABLES");

    // Value types
    int age = 30;
    double salary = 8500.50;
    bool isRemote = true;

    // Reference type
    string name = "Matheus";

    /*
     * 'var' lets the compiler infer the type at compile time.
     * The variable is still strongly typed.
     */
    var country = "Brazil";
    var experienceYears = 5;

    Console.WriteLine($"{name}, {age} years old, from {country}, earns ${salary}");
    Console.WriteLine($"Experience: {experienceYears} years | Remote: {isRemote}");
    Console.WriteLine();
}

// ============================================================
// 2. CLASSES, OBJECTS AND METHODS
// ============================================================

static void ClassesAndMethods()
{
    Console.WriteLine("2) CLASSES, OBJECTS AND METHODS");

    var developer = new Developer(
        name: "Matheus",
        mainStack: ".NET",
        experienceYears: 5
    );

    developer.Introduce();
    Console.WriteLine();
}

// ============================================================
// 3. RECORDS (IMMUTABILITY & VALUE OBJECTS)
// ============================================================

static void RecordsExample()
{
    Console.WriteLine("3) RECORDS AND IMMUTABILITY");

    var job1 = new Job("Backend Developer", "USA", true);

    /*
     * 'with' creates a copy while preserving immutability
     */
    var job2 = job1 with { IsRemote = false };

    Console.WriteLine(job1);
    Console.WriteLine(job2);
    Console.WriteLine();
}

// ============================================================
// 4. COLLECTIONS AND LINQ
// ============================================================

static void LinqExample()
{
    Console.WriteLine("4) COLLECTIONS AND LINQ");

    var developers = new List<Developer>
    {
        new Developer("Ana", ".NET", 3),
        new Developer("John", "Java", 6),
        new Developer("Matheus", ".NET", 5),
        new Developer("Sara", "Node.js", 4)
    };

    /*
     * LINQ pipeline:
     * - Where: filter
     * - Select: projection
     * - ToList: execution
     */
    var dotNetDevelopers = developers
        .Where(d => d.MainStack == ".NET")
        .Select(d => d.Name)
        .ToList();

    Console.WriteLine("Developers with .NET stack:");
    dotNetDevelopers.ForEach(Console.WriteLine);

    bool hasSeniorDeveloper = developers.Any(d => d.ExperienceYears >= 5);

    Console.WriteLine($"Has senior developer? {hasSeniorDeveloper}");
    Console.WriteLine();
}

// ============================================================
// 5. ASYNC / AWAIT AND TASK
// ============================================================

static async Task AsyncAwaitExample()
{
    Console.WriteLine("5) ASYNC / AWAIT");

    Console.WriteLine("Fetching data...");

    /*
     * await frees the thread while waiting for I/O
     * This is essential for scalable applications
     */
    var result = await FetchDataAsync();

    Console.WriteLine($"Result: {result}");
    Console.WriteLine();
}

static async Task<string> FetchDataAsync()
{
    /*
     * Simulates an I/O-bound operation:
     * API call, database access, etc.
     */
    await Task.Delay(1500);

    return "Data loaded successfully";
}

// ============================================================
// SUPPORTING TYPES
// ============================================================

public class Developer
{
    public string Name { get; }
    public string MainStack { get; }
    public int ExperienceYears { get; }

    public Developer(string name, string mainStack, int experienceYears)
    {
        Name = name;
        MainStack = mainStack;
        ExperienceYears = experienceYears;
    }

    public void Introduce()
    {
        Console.WriteLine(
            $"Hi, I'm {Name}, a {MainStack} developer with {ExperienceYears} years of experience."
        );
    }
}

/*
 * Record:
 * - Immutable by default
 * - Value-based equality
 * - Ideal for DTOs
 */
public record Job(string Title, string Country, bool IsRemote);
