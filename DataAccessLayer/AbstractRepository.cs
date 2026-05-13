using Interfaces;
using DataAccessLayer.Contexts;

namespace DataAccessLayer
{
    public abstract class AbstractRepository<K, T> : IRepository<K, T> where T : class
    {
        protected NotificationContext context;
        protected AbstractRepository()
        {
            context = new NotificationContext();
        }

        //protected Dictionary<K, T> _items = new Dictionary<K, T>();

        public T Create(T item) 
        {
            context.Add(item);
            context.SaveChanges();
            return item;
        }

        public abstract T? Get(K key);
        //{
        //    return _items.TryGetValue(key, out var item) ? item : null;
        //}

        public virtual List<T> GetValues()
        {
            //return _items.Values.ToList();
            return context.Set<T>().ToList();
        }

        public T? Update(K key, T item)
        {
            //if (!_items.ContainsKey(key))
            //    return null;

            //_items[key] = item;
            //return item;
            var myitem = Get(key);
            if (myitem == null)
            {
                return null;
            }
            context.Update(item);
            context.SaveChanges();
            return item;
        }

        public T? Delete(K key)
        {
            //if (!_items.TryGetValue(key, out var item))
            //    return null;

            //_items.Remove(key);
            //return item;
            var item = Get(key);
            if (item == null)
            {
                return null;
            }
            context.Remove(item);
            context.SaveChanges();
            return item;
        }
    }
}