using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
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
    /// Interaction logic for CreateQuizView.xaml
    /// </summary>
    public partial class CreateQuizView : UserControl
    {
        private MainWindow main;
        private Quiz quiz = new Quiz();

        public CreateQuizView(MainWindow window)
        {
            InitializeComponent();
            main = window;
            List.ItemsSource = quiz.Questions;
        }

        private void MainMenu_Click(object sender, RoutedEventArgs e)
        {
            main.ShowMainMenu();
        }

        private void AddQuestion_Click(object sender, RoutedEventArgs e)
        {
            string questionText = QuestionTextBox.Text;
            string answer1 = A1.Text;
            string answer2 = A2.Text;
            string answer3 = A3.Text;

            int correct = 0;
            if (R1.IsChecked == true)
            {
                correct = 0;
            }
            else if (R2.IsChecked == true)
            {
                correct = 1;
            }
            else if (R3.IsChecked == true)
            {
                correct = 2;
            }

            quiz.AddQuestion(questionText, correct, answer1, answer2, answer3);

            QuestionTextBox.Text = "";
            A1.Text = "";
            A2.Text = "";
            A3.Text = "";
            R1.IsChecked = false;
            R2.IsChecked = false;
            R3.IsChecked = false;

            List.Items.Refresh();
        }

        private void SaveQuiz_Click(object sender, RoutedEventArgs e)
        {
            quiz.Title = TitleBox.Text;
            MainWindow.SaveQuizToJson(quiz, TitleBox.Text);
        }
    }
}

