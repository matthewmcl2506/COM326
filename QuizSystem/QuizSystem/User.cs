namespace QuizSystem
{
    public class User
    {
        public int ID { get; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }

        private static int nextId = 1;

        public User()
        {
            ID = nextId++;
        }

        public User(string username, string password, string email, string role) : this()
        {
            Username = username;
            Password = password;
            Email = email;
            Role = role;
        }
    }
}
