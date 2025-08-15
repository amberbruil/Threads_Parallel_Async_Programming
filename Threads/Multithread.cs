using System;
using System.Threading;

public class Multithread
{
    // Method that will run on a separate thread
    static void PrintNumbers()
    {
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine($"Number {i} on thread {Thread.CurrentThread.ManagedThreadId}");
            Thread.Sleep(500); // Pause to simulate work
        }
    }

    public static void RunMultithread()
    {
        // Create a new thread that runs the PrintNumbers method
        Thread workerThread = new Thread(PrintNumbers);

        // Start the new thread
        workerThread.Start();

        // Main thread keeps doing its own work
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine($"Main thread {Thread.CurrentThread.ManagedThreadId} is working...");
            Thread.Sleep(500);
        }

        Console.WriteLine("Main thread finished!");
    }
}
