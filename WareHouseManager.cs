using System;
using System.Collections.Generic;

namespace Assignment3
{
    public class WareHouseManager
    {
        // Keep fields private
        private InventoryRepository<ElectronicItem> _electronics = new InventoryRepository<ElectronicItem>();
        private InventoryRepository<GroceryItem> _groceries = new InventoryRepository<GroceryItem>();

        // Getter methods for controlled access
        public InventoryRepository<ElectronicItem> GetElectronicsRepo()
        {
            return _electronics;
        }

        public InventoryRepository<GroceryItem> GetGroceriesRepo()
        {
            return _groceries;
        }

        // Seed initial data
        public void SeedData()
        {
            try
            {
                // Electronics
                _electronics.AddItem(new ElectronicItem(1, "Laptop", 10, "Dell", 24));
                _electronics.AddItem(new ElectronicItem(2, "Smartphone", 20, "Samsung", 12));
                _electronics.AddItem(new ElectronicItem(3, "Tablet", 15, "Apple", 18));

                // Groceries
                _groceries.AddItem(new GroceryItem(101, "Milk", 50, DateTime.Now.AddDays(10)));
                _groceries.AddItem(new GroceryItem(102, "Bread", 30, DateTime.Now.AddDays(3)));
                _groceries.AddItem(new GroceryItem(103, "Eggs", 100, DateTime.Now.AddDays(14)));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error seeding data: {ex.Message}");
            }
        }

        // Print all items in a repository
        public void PrintAllItems<T>(InventoryRepository<T> repo) where T : IInventoryItem
        {
            var items = repo.GetAllItems();
            foreach (var item in items)
            {
                Console.WriteLine($"ID: {item.Id}, Name: {item.Name}, Quantity: {item.Quantity}");
            }
            Console.WriteLine(); // Blank line
        }

        // Increase stock quantity
        public void IncreaseStock<T>(InventoryRepository<T> repo, int id, int quantity) where T : IInventoryItem
        {
            try
            {
                var item = repo.GetItemById(id);
                repo.UpdateQuantity(id, item.Quantity + quantity);
                Console.WriteLine($"Updated {item.Name} quantity to {item.Quantity}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating stock: {ex.Message}");
            }
        }

        // Remove item by ID
        public void RemoveItemById<T>(InventoryRepository<T> repo, int id) where T : IInventoryItem
        {
            try
            {
                repo.RemoveItem(id);
                Console.WriteLine($"Item with ID {id} removed successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error removing item: {ex.Message}");
            }
        }
    }
}
