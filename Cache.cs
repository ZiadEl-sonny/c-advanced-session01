using System;
using System.Collections.Generic;
using System.Text;

namespace c_advanced_session01
{
    public class Cache<TKey, TValue> where TKey : notnull
    {
        private class CacheItem
        {
            public TValue Value { get; set; }
            public DateTime ExpirationTime { get; set; }
        }

         private  Dictionary<TKey, CacheItem> items =
            new Dictionary<TKey, CacheItem>();

        public void Add(TKey key, TValue value, TimeSpan timeToLive)
        {
            items[key] = new CacheItem
            {
                Value = value,
                ExpirationTime = DateTime.UtcNow.Add(timeToLive)
            };
        }

        public bool Get(TKey key, out TValue value)
        {
            if (items.TryGetValue(key, out CacheItem item))
            {
                if (item.ExpirationTime > DateTime.UtcNow)
                {
                    value = item.Value;
                    return true;
                }

                items.Remove(key);
            }

            value = default(TValue);
            return false;
        }

        public bool Contains(TKey key)
        {
            return Get(key, out _);
        }

        public bool Remove(TKey key)
        {
            return items.Remove(key);
        }
    }
}

