using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace QuizGame
{
    public partial class MainWindow : Window
    {
        private QuizManager quizManager;
        private StackPanel questionsPanel;

        public MainWindow()
        {
            InitializeComponent();
            InitializeQuiz();
        }

        private void InitializeQuiz()
        {
            quizManager = new QuizManager();

            questionsPanel = FindName("questionsStackPanel") as StackPanel;

            ShowQuestion();
            UpdateQuestionButtons();
        }

        private void ShowQuestion()
        {
            if (quizManager.IsGameFinished())
                return;

            var questionPage = new QuestionPage();
            questionPage.OnAnswerSelected += OnAnswerSelected;

            var currentQuestion = quizManager.GetCurrentQuestion();
            if (currentQuestion != null)
            {
                questionPage.SetQuestion(currentQuestion);
            }

            questionFrame.Content = questionPage;
            UpdateNavigationButtons();
        }

        private void OnAnswerSelected(string selectedImage)
        {
            if (quizManager.IsGameFinished())
                return;

            if (quizManager.Answers[quizManager.CurrentQuestionIndex])
                return;

            bool isCorrect = quizManager.CheckAnswer(selectedImage);

            UpdateQuestionButtons();

            UpdateNavigationButtons();

            if (!quizManager.IsGameFinished())
            {
                GoToNextUnansweredQuestion();
                ShowQuestion();
            }
            else
            {
                ShowFinalResults();
            }
        }

        private void GoToNextUnansweredQuestion()
        {
            for (int i = quizManager.CurrentQuestionIndex + 1; i < 5; i++)
            {
                if (!quizManager.Answers[i])
                {
                    quizManager.CurrentQuestionIndex = i;
                    return;
                }
            }

            for (int i = 0; i < quizManager.CurrentQuestionIndex; i++)
            {
                if (!quizManager.Answers[i])
                {
                    quizManager.CurrentQuestionIndex = i;
                    return;
                }
            }
        }

        private void UpdateQuestionButtons()
        {
            if (questionsPanel == null) return;

            for (int i = 0; i < 5; i++)
            {
                var button = questionsPanel.Children[i] as Button;
                if (button == null) continue;

                if (quizManager.Answers[i])
                {
                    bool isCorrect = quizManager.GetAnswerCorrectness(i);

                    button.Background = isCorrect ?
                        new SolidColorBrush(Colors.LightGreen) : new SolidColorBrush(Colors.LightCoral);
                    button.IsEnabled = false;
                }
                else if (i == quizManager.CurrentQuestionIndex)
                {
                    button.Background = new SolidColorBrush(Colors.LightBlue);
                    button.IsEnabled = true;
                }
                else
                {
                    button.Background = new SolidColorBrush(SystemColors.ControlColor);
                    button.IsEnabled = true;
                }
            }
        }

        private void UpdateNavigationButtons()
        {
            var restartButton = FindName("btnRestart") as Button;
            if (restartButton != null)
            {
                bool hasAnyAnswer = quizManager.Answers.Any(answer => answer);
                restartButton.IsEnabled = hasAnyAnswer || quizManager.IsGameFinished();
            }
        }

        private void ShowFinalResults()
        {
            string result = $"Квиз завершен!\n\nБратишка твой результат: {quizManager.Score} из 5\n";

            if (quizManager.Score == 5)
                result += "Красава! Ты шаришь в этой теме!!!!!";
            else if (quizManager.Score >= 3)
                result += "Хорошо, но можно и лучше броу.";
            else
                result += "Братан, ты не шаришь. Попробуй еще раз...";

            MessageBox.Show(result, "Итоги нашего квиза", MessageBoxButton.OK, MessageBoxImage.Information);

            UpdateQuestionButtons();
        }

        private void btnRestart_Click(object sender, RoutedEventArgs e)
        {
            quizManager.ResetGame();
            ShowQuestion();
            UpdateQuestionButtons();
            UpdateNavigationButtons();
        }

        private void QuestionButton_Click(object sender, RoutedEventArgs e)
        {
            if (quizManager.IsGameFinished())
                return;

            Button clickedButton = (Button)sender;

            if (questionsPanel == null) return;

            int questionIndex = questionsPanel.Children.IndexOf(clickedButton);

            if (questionIndex >= 0)
            {
                if (!quizManager.Answers[questionIndex])
                {
                    quizManager.CurrentQuestionIndex = questionIndex;
                    ShowQuestion();
                    UpdateQuestionButtons();
                }
            }
        }
    }
}