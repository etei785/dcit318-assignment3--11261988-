using System;

namespace Assignment3
{
    internal class Program_Q3
    {
        /*
        static void Main(string[] args)
        {
            // Instantiate the warehouse manager
            var manager = new WareHouseManager();

            // Seed initial data
            manager.SeedData();

            // Print all grocery items
            Console.WriteLine("Grocery Items:");
            manager.PrintAllItems(manager.GetGroceriesRepo());

            // Print all electronic items
            Console.WriteLine("Electronic Items:");
            manager.PrintAllItems(manager.GetElectronicsRepo());

            Console.WriteLine("\n-- Testing Exceptions --");

            // 1. Add duplicate item
            try
            {
                var duplicateItem = new ElectronicItem(1, "Laptop", 5, "Dell", 24);
                manager.GetElectronicsRepo().AddItem(duplicateItem);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Duplicate test: {ex.Message}");
            }

            // 2. Remove non-existent item
            manager.RemoveItemById(manager.GetGroceriesRepo(), 999); // invalid ID

            // 3. Update with invalid quantity
            try
            {
                manager.GetElectronicsRepo().UpdateQuantity(2, -10); // negative quantity
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Invalid quantity test: {ex.Message}");
            }

            Console.WriteLine("\nTest Completed!");
            Console.ReadLine(); // Keep console window open
        }
        */
    }
}
