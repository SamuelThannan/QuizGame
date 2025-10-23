using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuizGame
{
    public class Quiz
    {
        public string Title { get; set; }
        public List<Question> Questions { get; set; }
        public Random Randomizer { get; set; }


        public Quiz(string title = "")
        {
            Title = title;
            Questions = new List<Question>();
            Randomizer = new Random();
        }

        public Question GetRandomQuestion()
        {
            int index = Randomizer.Next(Questions.Count);
            return Questions[index];
        }

        public void AddQuestion(string statement, int correctAnswer, params string[] answers)
        {
            Question q = new Question(statement, correctAnswer, answers);
            Questions.Add(q);
        }

        public void RemoveQuestion(int index)
        {

        }
    }
}
