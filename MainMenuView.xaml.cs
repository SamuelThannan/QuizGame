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
using System.Windows.Shapes;

namespace QuizGame
{
    /// <summary>
    /// Interaction logic for MainMenuView.xaml
    /// </summary>
    public partial class MainMenuView : UserControl
    {
        private MainWindow mainWindow;

        public MainMenuView(MainWindow window)
        {
            InitializeComponent();
            mainWindow = window;
        }

        private void PlayQuiz_Click(object sender, RoutedEventArgs e)
        {
            mainWindow.ShowPlayQuiz();
        }

        private void CreateQuiz_Click(Object sender, RoutedEventArgs e)
        {
            mainWindow.ShowCreateQuiz();
        }

        private void EditQuiz_Click(Object sender, RoutedEventArgs e)
        {
            mainWindow.ShowEditQuiz();
        }
    }
}
