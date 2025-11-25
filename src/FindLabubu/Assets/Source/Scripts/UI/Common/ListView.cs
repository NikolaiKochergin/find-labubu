using System.Collections.Generic;
using UnityEngine;

namespace Source.Scripts.UI.Common
{
    public class ListView<T> : MonoBehaviour where T : Component
    {
        [SerializeField] private T _itemPrefab;
        [SerializeField] private Transform _container;

        private readonly List<T> _items = new();
        private readonly Queue<T> _freeItems = new();

        public T GetItem()
        {
            if(_freeItems.TryDequeue(out T item))
                item.gameObject.SetActive(true);
            else
                item = Instantiate(_itemPrefab, _container);
            
            _items.Add(item);
            return item;
        }

        public void ReleaseItem(T item)
        {
            if (item is null || !_items.Remove(item)) 
                return;
            item.gameObject.SetActive(false);
            _freeItems.Enqueue(item);
        }

        public void Cleanup()
        {
            foreach (T item in _items)
            {
                item.gameObject.SetActive(false);
                _freeItems.Enqueue(item);
            }
            
            _items.Clear();
        }
    }
}