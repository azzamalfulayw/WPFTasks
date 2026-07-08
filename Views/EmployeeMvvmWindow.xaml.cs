using System.Windows;
using ThreeTasksWpfApp.ViewModels;

namespace ThreeTasksWpfApp.Views
{
    public partial class EmployeeMvvmWindow : Window
    {
        public EmployeeMvvmWindow()
        {
            InitializeComponent();
            DataContext = new EmployeeViewModel();
        }
    }
}