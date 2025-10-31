using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace QuizGame
{
    /// <summary>
    /// Interaction logic for EditQuizView.xaml
    /// </summary>
    public partial class EditQuizView : UserControl
    {
        private MainWindow main;
        private Quiz quiz;
        private Question current;

        public EditQuizView(MainWindow window, Quiz q)
        {
            InitializeComponent();
            main = window;
            quiz = q;

            TitleBox.Text = quiz.Title;
            List.ItemsSource = quiz.Questions;

            if (quiz.Questions.Count > 0)
            {
                List.SelectedIndex = 0;
            }
        }

        private void MainMenu_Click(object sender, RoutedEventArgs e)
        {
            main.ShowMainMenu();
        }

        private void List_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            current = List.SelectedItem as Question;
            if (current == null)
            {
                return;
            }

            QText.Text = current.Statement;

            A1.Text = "";
            A2.Text = "";
            A3.Text = "";

            if (current.Answers.Length > 0)
            {
                A1.Text = current.Answers[0];
            }
            if (current.Answers.Length > 1)
            {
                A2.Text = current.Answers[1];
            }
            if (current.Answers.Length > 2)
            {
                A3.Text = current.Answers[2];
            }

            R1.IsChecked = current.CorrectAnswer == 0;
            R2.IsChecked = current.CorrectAnswer == 1;
            R3.IsChecked = current.CorrectAnswer == 2;
        }

        private void SaveChanges_Click(object sender, RoutedEventArgs e)
        {
            if (current == null)
            {
                return;
            }

            current.Statement = QText.Text;
            current.Answers = new[] { A1.Text, A2.Text, A3.Text };

            if (R1.IsChecked == true)
            {
                current.CorrectAnswer = 0;
            }
            else if (R2.IsChecked == true)
            {
                current.CorrectAnswer = 1;
            }
            else if (R3.IsChecked == true)
            {
                current.CorrectAnswer = 2;
            }

            List.Items.Refresh();
        }

        private void SaveQuiz_Click(object sender, RoutedEventArgs e)
        {
            quiz.Title = TitleBox.Text;
            MainWindow.SaveQuizToJson(quiz, TitleBox.Text);
        }
    }
}
