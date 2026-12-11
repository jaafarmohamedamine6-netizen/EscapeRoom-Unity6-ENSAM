using System;
using System.Collections.Generic;

namespace EscapeRoom
{
    public class InventoryModel
    {
        private readonly Dictionary<string, int> _items = new Dictionary<string, int>();

        public event Action<string, int> ItemAdded;

        public IReadOnlyDictionary<string, int> Items => _items;

        public void AddItem(string itemId, int quantity = 1)
        {
            if (string.IsNullOrWhiteSpace(itemId) || quantity <= 0)
            {
                return;
            }

            if (_items.ContainsKey(itemId))
            {
                _items[itemId] += quantity;
            }
            else
            {
                _items[itemId] = quantity;
            }

            ItemAdded?.Invoke(itemId, _items[itemId]);
        }

        public bool HasItem(string itemId, int minimumQuantity = 1)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return true;
            }

            return _items.TryGetValue(itemId, out int count) && count >= minimumQuantity;
        }

        public int GetQuantity(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return 0;
            }

            return _items.TryGetValue(itemId, out int count) ? count : 0;
        }

        public void Clear()
        {
            _items.Clear();
        }
    }
}
