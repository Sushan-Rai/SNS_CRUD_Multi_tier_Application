namespace Models
{
    public class User
    {
        public int Id;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;

        public User()
        {

        }

        public User(int id, string firstName, string lastName, string email, string phone)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Phone = phone;
        }

        public override string ToString()
        {
            return $"id : {Id}\nUserName : {FirstName} {LastName}\nEmail : {Email}\nPhone : {Phone}";
        }
    }
}