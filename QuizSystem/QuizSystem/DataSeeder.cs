using QuizSystem;
using System;
using System.Collections.Generic;

namespace QuizSystem
{
    public static class DataSeeder
    {
        public static void Seed(List<User> users, List<Category> categories, List<Quiz> quizzes)
        {
            // Users
            users.Add(new Admin("admin", "admin123", "admin@ulster.ac.uk"));
            users.Add(new Student("student1", "pass", "student@ulster.ac.uk"));

            // Category
            Category programming = new Category(
                "Programming Concepts",
                "Concepts of object-oriented programming and coding principles"
            );

            categories.Add(programming);

            // Questions (MANDATORY 10)
            List<Question> questions = new List<Question>
            {
                new Question(
                    "What does OOP stand for?",
                    new List<string>
                    {
                        "Object-Oriented Programming",
                        "Operational Output Processing",
                        "Open Order Protocol",
                        "Overloaded Operator Procedure"
                    },
                    "Object-Oriented Programming",
                    "Easy"
                ),

                new Question(
                    "Which of the following is NOT a core principle of OOP?",
                    new List<string>
                    {
                        "Encapsulation",
                        "Polymorphism",
                        "Abstraction",
                        "Compilation"
                    },
                    "Compilation",
                    "Easy"
                ),

                new Question(
                    "What is encapsulation in object-oriented programming?",
                    new List<string>
                    {
                        "Binding data and methods",
                        "Inheritance",
                        "Overloading",
                        "Creating objects"
                    },
                    "Binding data and methods",
                    "Medium"
                ),

                new Question(
                    "Which keyword is used in C# to inherit a class?",
                    new List<string>
                    {
                        "extends",
                        "inherits",
                        ":",
                        "base"
                    },
                    ":",
                    "Medium"
                ),

                new Question(
                    "What is the purpose of a constructor in a class?",
                    new List<string>
                    {
                        "To destroy objects",
                        "To initialize objects",
                        "To inherit methods",
                        "To override properties"
                    },
                    "To initialize objects",
                    "Easy"
                ),

                new Question(
                    "Which concept allows multiple methods with the same name but different parameters?",
                    new List<string>
                    {
                        "Inheritance",
                        "Polymorphism",
                        "Overloading",
                        "Encapsulation"
                    },
                    "Overloading",
                    "Medium"
                ),

                new Question(
                    "What is the base class for all classes in C#?",
                    new List<string>
                    {
                        "System.Object",
                        "BaseClass",
                        "RootClass",
                        "MainClass"
                    },
                    "System.Object",
                    "Hard"
                ),

                new Question(
                    "What is the difference between a class and an object?",
                    new List<string>
                    {
                        "Class is an instance, object is a blueprint",
                        "Class is a blueprint, object is an instance",
                        "They are the same",
                        "Object inherits class"
                    },
                    "Class is a blueprint, object is an instance",
                    "Medium"
                ),

                new Question(
                    "Which access modifier makes a member accessible only within its own class?",
                    new List<string>
                    {
                        "public",
                        "private",
                        "protected",
                        "internal"
                    },
                    "private",
                    "Easy"
                ),

                new Question(
                    "What is polymorphism in OOP?",
                    new List<string>
                    {
                        "Ability to hide data",
                        "Ability to inherit methods",
                        "Ability to take many forms",
                        "Ability to override constructors"
                    },
                    "Ability to take many forms",
                    "Medium"
                )
            };

            // Quiz
            quizzes.Add(
                new Quiz(
                    "OOP Fundamentals",
                    "Covers basics of object-oriented programming",
                    programming,
                    questions,
                    new DateTime(2025, 9, 1)
                )
            );
        }
    }
}
