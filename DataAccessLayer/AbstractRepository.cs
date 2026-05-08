using Interfaces;

namespace DataAccessLayer
{
    public abstract class AbstractRepository<K, T> : IRepository<K, T> where T : class
    {
        protected Dictionary<K, T> _items = new Dictionary<K, T>();

        public abstract T Create(T item);

        public T? Get(K key)
        {
            return _items.TryGetValue(key, out var item) ? item : null;
        }

        public List<T> GetValues()
        {
            return _items.Values.ToList();
        }

        public T? Update(K key, T item)
        {
            if (!_items.ContainsKey(key))
                return null;

            _items[key] = item;
            return item;
        }

        public T? Delete(K key)
        {
            if (!_items.TryGetValue(key, out var item))
                return null;

            _items.Remove(key);
            return item;
        }
    }
}