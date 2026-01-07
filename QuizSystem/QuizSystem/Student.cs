using QuizSystem;

namespace QuizSystem
{
    public class Student : User
    {
        public string Status { get; private set; }

        public Student() : base() { }

        public Student(string username, string password, string email)
            : base(username, password, email, "Student")
        {
            Status = "active";
        }

        public void SetStatus(string status)
        {
            Status = status;
        }
    }
}
