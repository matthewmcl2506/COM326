using QuizSystem;
using System;
using System.Collections.Generic;

namespace QuizSystem
{
    public class Quiz
    {
        public int QuizID { get; }
        public string QuizTitle { get; set; }
        public string QuizDescription { get; set; }
        public Category QuizCategory { get; set; }
        public List<Question> QuizQuestions { get; set; }
        public DateTime QuizDate { get; set; }

        private static int nextId = 1;

        public Quiz()
        {
            QuizID = nextId++;
        }

        public Quiz(string title, string description, Category category, List<Question> questions, DateTime date)
            : this()
        {
            QuizTitle = title;
            QuizDescription = description;
            QuizCategory = category;
            QuizQuestions = questions;
            QuizDate = date;
        }

        public void DisplayQuestions()
        {
            Console.WriteLine($"Quiz: {QuizTitle}");
            foreach (var q in QuizQuestions)
                Console.WriteLine(q.QuestionText);
        }

        public void Play()
        {
            int score = 0;

            foreach (Question q in QuizQuestions)
            {
                Console.WriteLine(q.QuestionText);
                foreach (string opt in q.QuestionOptions)
                    Console.WriteLine($"- {opt}");

                string answer = Console.ReadLine();
                if (answer == q.QuestionCorrectAnswer)
                    score++;
            }

            Console.WriteLine($"Score: {score}/{QuizQuestions.Count}");
        }
    }
}
