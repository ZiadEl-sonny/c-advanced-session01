using System;
using System.Collections.Generic;
using System.Text;

namespace c_advanced_session01
{
    internal class SafeList<T> : IRepository<T>
    {
        private readonly List<T> items = new List<T>();

        public void Add(T item)
        {
            items.Add(item);
        }

        public T Get(int index)
        {
            if (index < 0 || index >= items.Count)
            {
                return default(T);
            }

            return items[index];
        }
    
}
}
