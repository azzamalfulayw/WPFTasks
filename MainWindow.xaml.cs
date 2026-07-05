using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ThreeTasksWpfApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Task1Button_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Task 1 - Temperature Converter will be added next.",
                "Coming Soon",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void Task2Button_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Task 2 - Employee CRUD will be added later.",
                "Coming Soon",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void Task3Button_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Task 3 - Employee DataGrid with MVVM will be added later.",
                "Coming Soon",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}