using System;
using System.Collections.Generic;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace QuizGame
{
    /// <summary>
    /// Interaction logic for PlayQuizView.xaml
    /// </summary>
    public partial class PlayQuizView : UserControl
    {
        private MainWindow main;
        public PlayQuizViewModel ViewModel { get; set; }

        public PlayQuizView(MainWindow window, Quiz quiz)
        {
            InitializeComponent();
            main = window;
            ViewModel = new PlayQuizViewModel(quiz);
            DataContext = ViewModel;
        }

        private void MainMenu_Click(object sender, RoutedEventArgs e)
        {
            main.ShowMainMenu();
        }
        private void AnswerButton_Click(object sender, RoutedEventArgs e)
        {
            int selectedIndex = 0;

            Button btn = sender as Button;
            if (btn != null && btn.Tag != null)
            {
                string tag = btn.Tag.ToString();

                if (tag == "0")
                {
                    selectedIndex = 0;
                }
                else if (tag == "1")
                {
                    selectedIndex = 1;
                }
                else if (tag == "2")
                {
                    selectedIndex = 2;
                }
            }

            ViewModel.SelectedAnswerIndex = selectedIndex;
            ViewModel.NextQuestion(selectedIndex);
        }
    }
}
