using System;
using System.Collections.Generic;
using System.Linq;

namespace VBMG.Content
{
    public sealed class ContentRegistry<T> where T : class
    {
        private readonly Dictionary<string, T> _items = new(StringComparer.OrdinalIgnoreCase);
        public int Count => _items.Count;
        public IEnumerable<string> Ids => _items.Keys.OrderBy(x => x);

        public void Register(string id, T item)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Content id is required.", nameof(id));
            _items[id] = item ?? throw new ArgumentNullException(nameof(item));
        }

        public bool TryGet(string id, out T item) => _items.TryGetValue(id, out item);
        public bool Contains(string id) => _items.ContainsKey(id);
    }
}
