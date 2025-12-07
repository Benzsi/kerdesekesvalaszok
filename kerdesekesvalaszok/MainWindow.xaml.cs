using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;

namespace kerdesekesvalaszok
{
    public partial class MainWindow : Window
    {
        class Question
        {
            public string Text { get; set; }
            public List<string> Options { get; set; }
            public string Correct { get; set; }
        }

        List<Question> questions = new List<Question>();
        int currentQuestionIndex = 0;
        int score = 0;
        string playerName = "";
        List<Question> quizQuestions;

        public MainWindow()
        {
            InitializeComponent();
            LoadQuestions();
        }
        void LoadQuestions()
        {
            string path = "kerdesek.txt";

            foreach (var line in File.ReadAllLines(path))
            {
                var parts = line.Split(';');
                questions.Add(new Question
                {
                    Text = parts[0],
                    Options = parts.Skip(1).Take(parts.Length - 2).ToList(),
                    Correct = parts.Last()
                });
            }
        }
        private void StartQuiz_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Add meg a neved!");
                return;
            }

            playerName = NameBox.Text.Trim();
            quizQuestions = questions.OrderBy(x => Guid.NewGuid()).Take(10).ToList();

            NamePanel.Visibility = Visibility.Collapsed;
            QuizPanel.Visibility = Visibility.Visible;

            ShowQuestion();
        }
        void ShowQuestion()
        {
            if (currentQuestionIndex >= quizQuestions.Count)
            {
                EndGame();
                return;
            }

            var q = quizQuestions[currentQuestionIndex];

            QuestionText.Text = $"({currentQuestionIndex + 1}/10) " + q.Text;
            var shuffled = q.Options.OrderBy(x => Guid.NewGuid()).ToList();

            OptionA.Content = shuffled.ElementAtOrDefault(0);
            OptionB.Content = shuffled.ElementAtOrDefault(1);
            OptionC.Content = shuffled.ElementAtOrDefault(2);
            OptionD.Content = shuffled.ElementAtOrDefault(3);

            OptionA.IsChecked = false;
            OptionB.IsChecked = false;
            OptionC.IsChecked = false;
            OptionD.IsChecked = false;
        }
        private void SubmitAnswer_Click(object sender, RoutedEventArgs e)
        {
            string selected = null;

            if (OptionA.IsChecked == true) selected = OptionA.Content.ToString();
            if (OptionB.IsChecked == true) selected = OptionB.Content.ToString();
            if (OptionC.IsChecked == true) selected = OptionC.Content.ToString();
            if (OptionD.IsChecked == true) selected = OptionD.Content.ToString();

            if (selected == null)
            {
                MessageBox.Show("Válassz egy lehetőséget!");
                return;
            }

            var q = quizQuestions[currentQuestionIndex];

            if (selected == q.Correct)
            {
                score++;
                currentQuestionIndex++;
                ShowQuestion();
            }
            else
            {
                MessageBox.Show("Hibás válasz! Véget ért a játék.");
                EndGame();
            }
        }
        void EndGame()
        {
            MessageBox.Show($"Vége a játéknak!\nHelyes válaszok száma: {score}/10");

            File.AppendAllText("eredmenyek.txt",
                $"{playerName}: {score}/10{Environment.NewLine}");

            Close();
        }
    }
}
