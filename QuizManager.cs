using System;
using System.Collections.Generic;
using System.Linq;

namespace QuizGame
{
    public class QuizManager
    {
        public List<Question> Questions { get; private set; }
        public List<Question> CurrentQuestions { get; private set; }
        public int CurrentQuestionIndex { get; set; }
        public int Score { get; private set; }
        public bool[] Answers { get; private set; }
        public bool[] AnswerCorrectness { get; private set; }
        public bool IsQuizCompleted { get; private set; }

        public QuizManager()
        {
            InitializeQuestions();
            ShuffleQuestions();
            ResetGame();
        }

        private void InitializeQuestions()
        {
            Questions = new List<Question>
            {
                new Question("Париж", "C:\\Users\\user\\source\\repos\\QuizGame\\cities\\paris.jpg",
                    new List<string> { "C:\\Users\\user\\source\\repos\\QuizGame\\cities\\london.jpg", "C:\\Users\\user\\source\\repos\\QuizGame\\cities\\berlin.jpg", "C:\\Users\\user\\source\\repos\\QuizGame\\cities\\rome.jpg" }),
                new Question("Лондон", "C:\\Users\\user\\source\\repos\\QuizGame\\cities\\london.jpg",
                    new List<string> { "C:\\Users\\user\\source\\repos\\QuizGame\\cities\\paris.jpg", "C:\\Users\\user\\source\\repos\\QuizGame\\cities\\berlin.jpg", "C:\\Users\\user\\source\\repos\\QuizGame\\cities\\rome.jpg" }),
                new Question("Берлин", "C:\\Users\\user\\source\\repos\\QuizGame\\cities\\berlin.jpg",
                    new List<string> { "C:\\Users\\user\\source\\repos\\QuizGame\\cities\\paris.jpg", "C:\\Users\\user\\source\\repos\\QuizGame\\cities\\london.jpg", "C:\\Users\\user\\source\\repos\\QuizGame\\cities\\rome.jpg" }),
                new Question("Рим", "C:\\Users\\user\\source\\repos\\QuizGame\\cities\\rome.jpg",
                    new List<string> { "C:\\Users\\user\\source\\repos\\QuizGame\\cities\\paris.jpg", "C:\\Users\\user\\source\\repos\\QuizGame\\cities\\london.jpg", "C:\\Users\\user\\source\\repos\\QuizGame\\cities\\berlin.jpg" }),
                new Question("Мадрид", "C:\\Users\\user\\source\\repos\\QuizGame\\cities\\madrid.jpg",
                    new List<string> { "C:\\Users\\user\\source\\repos\\QuizGame\\cities\\paris.jpg", "C:\\Users\\user\\source\\repos\\QuizGame\\cities\\london.jpg", "C:\\Users\\user\\source\\repos\\QuizGame\\cities\\berlin.jpg" })
            };
        }

        public void ShuffleQuestions()
        {
            Random rng = new Random();
            CurrentQuestions = Questions.OrderBy(x => rng.Next()).ToList();
        }

        public void ResetGame()
        {
            CurrentQuestionIndex = 0;
            Score = 0;
            Answers = new bool[5];
            AnswerCorrectness = new bool[5];
            IsQuizCompleted = false;
            ShuffleQuestions();
        }

        public Question GetCurrentQuestion()
        {
            if (CurrentQuestionIndex < CurrentQuestions.Count)
                return CurrentQuestions[CurrentQuestionIndex];
            return null;
        }

        public bool CheckAnswer(string selectedImage)
        {
            if (IsQuizCompleted)
                return false;

            if (Answers[CurrentQuestionIndex])
                return false;

            bool isCorrect = selectedImage == CurrentQuestions[CurrentQuestionIndex].CorrectImage;

            if (isCorrect)
            {
                Score++;
            }

            Answers[CurrentQuestionIndex] = true;
            AnswerCorrectness[CurrentQuestionIndex] = isCorrect;

            IsQuizCompleted = Answers.All(answer => answer);

            return isCorrect;
        }

        public bool IsGameFinished()
        {
            return IsQuizCompleted;
        }

        public bool GetAnswerCorrectness(int questionIndex)
        {
            if (questionIndex >= 0 && questionIndex < AnswerCorrectness.Length)
                return AnswerCorrectness[questionIndex];
            return false;
        }

        public bool HasAnyAnswer()
        {
            return Answers.Any(answer => answer);
        }
    }
}