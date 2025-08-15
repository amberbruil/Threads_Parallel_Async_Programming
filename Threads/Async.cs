using Microsoft.EntityFrameworkCore.Diagnostics;

public class RestaurantAsync
{
    public static async Task MainAsync()
    {
        Console.WriteLine("Customers placing their orders...");

        // Start cooking multiple dishes asynchronously
        Task<string> order1 = CookDishAsync("Pizza", 3000);
        Task<string> order2 = CookDishAsync("Pasta", 2000);
        Task<string> order3 = CookDishAsync("Salad", 1000);

        // Wait for all dishes to be ready (non-blocking)
        string[] dishes = await Task.WhenAll(order1, order2, order3);

        // Serve the dishes
        foreach (var dish in dishes)
        {
            Console.WriteLine($"Serving {dish}");
        }

        Console.WriteLine("All orders served!");
    }

    static async Task<string> CookDishAsync(string dishName, int cookingTime)
    {
        Console.WriteLine($"Cooking {dishName}...");

        // Simulate cooking time with a delay
        await Task.Delay(cookingTime);

        Console.WriteLine($"{dishName} is ready!");
        return $"{dishName} served to customer.";
    }
}