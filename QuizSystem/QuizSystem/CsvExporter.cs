using QuizSystem;
using System.Collections.Generic;
using System.IO;

namespace QuizSystem
{
    public static class CsvExporter
    {
        public static void Export(List<Quiz> quizzes)
        {
            using (StreamWriter sw = new StreamWriter("questions.csv"))
            {
                foreach (Quiz quiz in quizzes)
                {
                    foreach (Question q in quiz.QuizQuestions)
                    {
                        sw.WriteLine($"{quiz.QuizTitle},{q.QuestionText},{q.QuestionCorrectAnswer}");
                    }
                }
            }
        }
    }
}
