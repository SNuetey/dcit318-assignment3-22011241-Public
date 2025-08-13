using System;
using System.Collections.Generic;
using System.Linq;

namespace HealthcareSystem
{
    public class Repository<T> where T : class
    {
        private readonly List<T> items = new();
        private readonly object _lock = new();

        public void Add(T item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            lock (_lock)
            {
                items.Add(item);
            }
        }

        public List<T> GetAll()
        {
            lock (_lock)
            {
                return new List<T>(items);
            }
        }

        public T? GetById(Func<T, bool> predicate)
        {
            if (predicate == null) throw new ArgumentNullException(nameof(predicate));
            lock (_lock)
            {
                return items.FirstOrDefault(predicate);
            }
        }

        public bool Remove(Func<T, bool> predicate)
        {
            if (predicate == null) throw new ArgumentNullException(nameof(predicate));
            lock (_lock)
            {
                var index = items.FindIndex(predicate);
                if (index < 0) return false;
                items.RemoveAt(index);
                return true;
            }
        }
    }
}
