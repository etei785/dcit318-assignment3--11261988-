using System;
using System.Collections.Generic;
using System.Linq;

namespace Assignment3
{
    public class Repository<T>
    {
        private List<T> items = new List<T>();

        // Add a new item
        public void Add(T item)
        {
            items.Add(item);
        }

        // Get all items
        public List<T> GetAll()
        {
            return items;
        }

        // Get item by a condition (e.g., ID)
        public T? GetById(Func<T, bool> predicate)
        {
            return items.FirstOrDefault(predicate);
        }

        // Remove item by a condition
        public bool Remove(Func<T, bool> predicate)
        {
            var item = items.FirstOrDefault(predicate);
            if (item != null)
            {
                items.Remove(item);
                return true;
            }
            return false;
        }
    }
}
