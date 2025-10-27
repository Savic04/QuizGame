
using System.Windows.Controls;


namespace QuizGame.Views
{

    public partial class MainMenuControl : UserControl
    {

        public MainMenuControl(MainWindow mainWindowQuiz)
        {
            InitializeComponent();
            mainWindowQuiz = mainWindow;
        }

        private void PlayButtonClick(object sender, System.Windows.RoutedEventArgs e)
        {
            mainWindow.ShowPlayQuiz();
        }

        private void EditButtonClick(object sender, System.Windows.RoutedEventArgs e)
        {
            mainWindow.ShowCreateEditQuiz(fileNameToEdit: "VäljFil");
        }

        private void CreateButtonClick(object sender, System.Windows.RoutedEventArgs e)
        {
            mainWindow.ShowCreateEditQuiz(fileNameToEdit: null);
        }
    }
}