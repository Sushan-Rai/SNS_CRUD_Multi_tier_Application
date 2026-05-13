using Interfaces;
using Models;
using DataAccessLayer;
using BusinessLayer.Exceptions;

namespace BusinessLayer
{
    public class UserService : IUserService<User>
    {
        // int id = 0;

        private readonly UserRepository users;

        public UserService(UserRepository userRepository)
        {
            users = userRepository;
        }

        public User CreateUser()
        {
            try
            {
                User user = TakeUserDetails();
                ValidateUser(user);
                user = users.Create(user);
                return user;
            }
            catch (UserValidationException ex)
            {
                Console.WriteLine($"Validation Failed: {ex.Message}");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                return null;
            }
        }

        public void GetUser(int id)
        {
            var user = users.Get(id);
            if (user == null)
            {
                System.Console.WriteLine("No user found with this id");
                return;
            }
            System.Console.WriteLine(user);
        }

        public void GetAllUsers()
        {
            var uservalues = users.GetValues();
            if (uservalues == null)
            {
                System.Console.WriteLine("No users found");
                return;
            }
            System.Console.WriteLine($"{uservalues.Count} entries found");
            foreach (var user in uservalues)
            {
                System.Console.WriteLine("---------------------");
                System.Console.WriteLine(user);
                System.Console.WriteLine("---------------------");
            }
        }

        public void UpdateUser(int id)
        {
            var existingUser = users.Get(id);

            if (existingUser == null)
            {
                Console.WriteLine("User id not found");
                return;
            }

            Console.WriteLine("Enter new details:");

            try
            {
                User updatedData = TakeUserDetails();

                ValidateUser(updatedData);

                existingUser.FirstName = updatedData.FirstName;
                existingUser.LastName = updatedData.LastName;
                existingUser.Email = updatedData.Email;
                existingUser.Phone = updatedData.Phone;

                var userUpdate = users.Update(id, existingUser);

                Console.WriteLine("User updated successfully");
                Console.WriteLine(userUpdate);
            }
            catch (UserValidationException ex)
            {
                Console.WriteLine($"Validation Failed: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }

        public void DeleteUser(int id)
        {
            try
            {
                var user = users.Delete(id);
                if (user == null)
                {
                    System.Console.WriteLine("No records found");
                    return;
                }
                System.Console.WriteLine($"Deleted record {user}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Cannot delete user. {ex.InnerException?.Message ?? ex.Message}");
            }
        }

        private void ValidateUser(User user)
        {
            if (string.IsNullOrWhiteSpace(user.FirstName))
            {
                throw new UserValidationException("First name cannot be empty.");
            }

            if (string.IsNullOrWhiteSpace(user.LastName))
            {
                throw new UserValidationException("Last name cannot be empty.");
            }

            if (string.IsNullOrWhiteSpace(user.Email) || !user.Email.Contains("@"))
            {
                throw new UserValidationException("Invalid email format.");
            }

            if (string.IsNullOrWhiteSpace(user.Phone) || user.Phone.Length < 10)
            {
                throw new UserValidationException("Phone number should be at least 10 characters.");
            }
        }

        private User TakeUserDetails()
        {
            User user = new User();

            System.Console.WriteLine("Please enter your FirstName");
            user.FirstName = ReadChoice();

            System.Console.WriteLine("Please enter your LastName");
            user.LastName = ReadChoice();

            System.Console.WriteLine("Please enter your emailaddress");
            user.Email = ReadChoice();

            System.Console.WriteLine("Please enter your PhoneNumber");
            user.Phone = ReadChoice();

            return user;
        }

        private string ReadChoice()
        {
            string input;
            while (true)
            {
                input = Console.ReadLine() ?? "";
                if (input == "")
                {
                    System.Console.WriteLine("Please enter the correct details");
                }
                else
                {
                    break;
                }
            }
            return input;
        }
    }
}