using System;
using System.Threading.Tasks;

public class Program
{
    public static async Task Main()
    {
        Console.WriteLine("Cycle started");

        // Start the I/O operation without blocking the thread
        var sensorTask = ReadSensorAsync();

        Console.WriteLine("System continues running...");

        // Await the result when it's ready
        var result = await sensorTask;

        Console.WriteLine($"Result: {result}");
    }

    static async Task<string> ReadSensorAsync()
    {
        // Simulates an external I/O operation
        await Task.Delay(1000);

        return "Signal received";
    }
}

/*
 * OUTPUT:
 * Cycle started
 * System continues running...
 * Result: Signal received
*/