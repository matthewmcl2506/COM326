using System;
using System.Collections.Generic;

namespace QuizSystem
{
    public class QuizSystem
    {
        private List<User> users;
        private List<Category> categories;
        private List<Quiz> quizzes;

        public QuizSystem()
        {
            users = new List<User>();
            categories = new List<Category>();
            quizzes = new List<Quiz>();

            DataSeeder.Seed(users, categories, quizzes);
        }

        public void Run()
        {
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("=== ONLINE QUIZ SYSTEM ===");
                Console.WriteLine("1. Admin");
                Console.WriteLine("2. Student");
                Console.WriteLine("3. Exit");
                Console.Write("Select option: ");

                try
                {
                    int choice = int.Parse(Console.ReadLine());

                    switch (choice)
                    {
                        case 1:
                            AdminLogin();
                            break;
                        case 2:
                            StudentMenu();
                            break;
                        case 3:
                            running = false;
                            break;
                        default:
                            Console.WriteLine("Invalid option.");
                            Console.ReadKey();
                            break;
                    }
                }
                catch
                {
                    Console.WriteLine("Invalid input.");
                    Console.ReadKey();
                }
            }
        }

        private void AdminLogin()
        {
            Console.Clear();
            Console.Write("Admin ID: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Password: ");
            string password = Console.ReadLine();

            foreach (User user in users)
            {
                if (user is Admin admin && admin.ID == id && admin.Password == password)
                {
                    admin.LoginDate = DateTime.Now;
                    AdminMenu(admin);
                    return;
                }
            }

            Console.WriteLine("Authentication failed.");
            Console.ReadKey();
        }

        private void AdminMenu(Admin admin)
        {
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("=== ADMIN MENU ===");
                Console.WriteLine("1. Show all questions");
                Console.WriteLine("2. Add category");
                Console.WriteLine("3. Add student");
                Console.WriteLine("4. Save quizzes to CSV");
                Console.WriteLine("5. Logout");

                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        foreach (Quiz quiz in quizzes)
                            quiz.DisplayQuestions();
                        Console.ReadKey();
                        break;

                    case 2:
                        Console.Write("Category name: ");
                        string name = Console.ReadLine();
                        Console.Write("Description: ");
                        string desc = Console.ReadLine();
                        categories.Add(new Category(name, desc));
                        break;

                    case 3:
                        users.Add(new Student("student", "pass", "email@test.com"));
                        break;

                    case 4:
                        CsvExporter.Export(quizzes);
                        Console.WriteLine("Saved to questions.csv");
                        Console.ReadKey();
                        break;

                    case 5:
                        running = false;
                        break;
                }
            }
        }

        private void StudentMenu()
        {
            Console.Clear();
            Console.WriteLine("=== STUDENT MENU ===");

            for (int i = 0; i < quizzes.Count; i++)
                Console.WriteLine($"{i + 1}. {quizzes[i].QuizTitle}");

            Console.Write("Choose quiz: ");
            int choice = int.Parse(Console.ReadLine()) - 1;

            quizzes[choice].Play();
            Console.ReadKey();
        }
    }
}
