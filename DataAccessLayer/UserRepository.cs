using DataAccessLayer;
using Models;

namespace DataAccessLayer
{
    public class UserRepository : AbstractRepository<int, User>
    {
        //public UserRepository()
        //{
        //    _items = new Dictionary<int, User>();
        //}
        //public User this[int index]
        //{
        //    get { return _items[index]; }
        //    set { _items[index] = value; }
        //}
        //int id = 0;
        //public override User Create(User user)
        //{
        //    user.Id = (++id);
        //    _items.Add(id, user);
        //    return user;
        //}

        public override User? Get(int key)
        {
            var user = context.Users
                .SingleOrDefault(u => u.Id == key);
            return user;
        }
    }
}