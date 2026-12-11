using System;
using System.Collections.Generic;
using UnityEngine;

namespace EscapeRoom
{
    public class Inventory : MonoBehaviour
    {
        private InventoryModel _model;

        public event Action<string, int> ItemAdded;

        public IReadOnlyDictionary<string, int> Items
        {
            get
            {
                EnsureInitialized();
                return _model.Items;
            }
        }

        private void Awake()
        {
            EnsureInitialized();
        }

        private void EnsureInitialized()
        {
            if (_model == null)
            {
                _model = new InventoryModel();
                _model.ItemAdded += HandleModelItemAdded;
            }
        }

        private void OnDestroy()
        {
            if (_model != null)
            {
                _model.ItemAdded -= HandleModelItemAdded;
            }
        }

        public void AddItem(string itemId, int quantity = 1)
        {
            EnsureInitialized();
            _model.AddItem(itemId, quantity);
        }

        public bool HasItem(string itemId, int minimumQuantity = 1)
        {
            EnsureInitialized();
            return _model.HasItem(itemId, minimumQuantity);
        }

        public int GetQuantity(string itemId)
        {
            EnsureInitialized();
            return _model.GetQuantity(itemId);
        }

        private void HandleModelItemAdded(string itemId, int newTotal)
        {
            ItemAdded?.Invoke(itemId, newTotal);
        }
    }
}
