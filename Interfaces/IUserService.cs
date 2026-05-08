namespace Interfaces
{
    public interface IUserService<T> where T : class
    {
        public T CreateUser();
        public void GetUser(int id);
        public void GetAllUsers();
        public void UpdateUser(int id);
        public void DeleteUser(int id);
    }
}