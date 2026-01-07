using System.Collections.Generic;

namespace QuizSystem
{
    public class Question
    {
        public int QuestionID { get; }
        public string QuestionText { get; set; }
        public List<string> QuestionOptions { get; set; }
        public string QuestionCorrectAnswer { get; set; }
        public string QuestionDifficultyLevel { get; set; }

        private static int nextId = 1;

        public Question()
        {
            QuestionID = nextId++;
        }

        public Question(string text, List<string> options, string answer, string difficulty) : this()
        {
            QuestionText = text;
            QuestionOptions = options;
            QuestionCorrectAnswer = answer;
            QuestionDifficultyLevel = difficulty;
        }
    }
}
