using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Text.Json;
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
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ShowMainMenu();
        }

        public void ShowMainMenu()
        {
            MainContent.Content = new MainMenuView(this);
        }

        public void ShowCreateQuiz()
        {
            MainContent.Content = new CreateQuizView(this);
        }

        public void ShowEditQuiz()
        {
            Quiz quiz = LoadQuizFromFile();
            if (quiz != null)
            {
                MainContent.Content = new EditQuizView(this, quiz);
            }
        }

        public void ShowPlayQuiz()
        {
            Quiz quiz = LoadQuizFromFile();

            if (quiz != null)
            {
                MainContent.Content = new PlayQuizView(this, quiz);
            }
            else
            {
                MainContent.Content = new PlayQuizView(this, new PlayQuizViewModel().Quiz);
            }
        }

        public static string AppFolder()
        {
            string folder = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "QuizGame");
            Directory.CreateDirectory(folder);
            return folder;
        }



        public static void SaveQuizToJson(Quiz quiz, string name)
        {
            string folder = AppFolder();
            string file = System.IO.Path.Combine(folder, name + ".json");

            string json = JsonSerializer.Serialize(quiz, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(file, json);
            MessageBox.Show("Quiz saved: " + file);
        }

        public static Quiz LoadQuizFromFile()
        {
            string folder = AppFolder();

            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Title = "Choose a quiz";
            openFile.Filter = "Quiz (*.json)|*.json";
            openFile.InitialDirectory = folder;

            if (openFile.ShowDialog() == true)
            {
                string json = File.ReadAllText(openFile.FileName);
                Quiz quiz = JsonSerializer.Deserialize<Quiz>(json);
                return quiz;
            }

            return null;
        }
    }
}