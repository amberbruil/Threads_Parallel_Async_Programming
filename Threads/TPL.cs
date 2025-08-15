using System;
using System.Threading.Tasks;

public class TPL
{
    public static void MainTPL()
    {
        Console.WriteLine("Starting tasks...");

        // Define three tasks to run in parallel
        Task task1 = Task.Run(() => DoWork("Task 1", 2000));
        Task task2 = Task.Run(() => DoWork("Task 2", 1000));
        Task task3 = Task.Run(() => DoWork("Task 3", 1500));

        // Wait for all tasks to complete
        Task.WaitAll(task1, task2, task3);

        Console.WriteLine("All tasks completed!");
    }

    static void DoWork(string taskName, int delay)
    {
        Console.WriteLine($"{taskName} started.");
        Task.Delay(delay).Wait(); // Simulate work with a delay
        Console.WriteLine($"{taskName} finished after {delay}ms.");
    }
}
