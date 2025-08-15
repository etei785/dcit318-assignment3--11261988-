using System;

namespace Assignment3
{
    class Program_Q5
    {
        static void Main(string[] args)
        {
            string filePath = "inventory_data.json";

            InventoryApp app = new InventoryApp(filePath);

            // Seed sample data
            app.SeedSampleData();

            // Save to file
            app.SaveData();
            Console.WriteLine("Data saved to file.");

            // Clear memory simulation by creating a new app instance
            app = new InventoryApp(filePath);

            // Load data from file
            app.LoadData();
            Console.WriteLine("Data loaded from file.");

            // Print all items
            app.PrintAllItems();

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
