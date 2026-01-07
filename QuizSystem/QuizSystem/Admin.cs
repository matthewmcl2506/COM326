using QuizSystem;
using System;

namespace QuizSystem
{
    public class Admin : User
    {
        public DateTime LoginDate { get; set; }

        public Admin() : base() { }

        public Admin(string username, string password, string email)
            : base(username, password, email, "Admin")
        {
            LoginDate = DateTime.Now;
        }
    }
}
