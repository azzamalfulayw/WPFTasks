using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ThreeTasksWpfApp.Data;
using ThreeTasksWpfApp.Models;

namespace ThreeTasksWpfApp.Views
{
    public partial class EmployeeCrudWindow : Window
    {
        public EmployeeCrudWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();

            LoadEmployees();
        }

        private void LoadEmployees()
        {
            using var db = new AppDbContext();

            EmployeeGrid.ItemsSource = db.Employees
                                         .AsNoTracking()
                                         .OrderBy(e => e.Id)
                                         .ToList();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateForm(out decimal salary))
            {
                return;
            }

            var employee = new Employee
            {
                Name = NameTextBox.Text.Trim(),
                Email = EmailTextBox.Text.Trim(),
                Department = DepartmentTextBox.Text.Trim(),
                Salary = salary
            };

            using var db = new AppDbContext();

            db.Employees.Add(employee);
            db.SaveChanges();

            LoadEmployees();
            ClearForm();

            MessageBox.Show("Employee added successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            if (EmployeeGrid.SelectedItem is not Employee selectedEmployee)
            {
                MessageBox.Show("Please select an employee to update.", "No Selection", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!ValidateForm(out decimal salary))
            {
                return;
            }

            using var db = new AppDbContext();

            var employee = db.Employees.Find(selectedEmployee.Id);

            if (employee == null)
            {
                MessageBox.Show("Employee not found.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            employee.Name = NameTextBox.Text.Trim();
            employee.Email = EmailTextBox.Text.Trim();
            employee.Department = DepartmentTextBox.Text.Trim();
            employee.Salary = salary;

            db.SaveChanges();

            LoadEmployees();
            ClearForm();

            MessageBox.Show("Employee updated successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (EmployeeGrid.SelectedItem is not Employee selectedEmployee)
            {
                MessageBox.Show("Please select an employee to delete.", "No Selection", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                "Are you sure you want to delete this employee?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            using var db = new AppDbContext();

            var employee = db.Employees.Find(selectedEmployee.Id);

            if (employee == null)
            {
                MessageBox.Show("Employee not found.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            db.Employees.Remove(employee);
            db.SaveChanges();

            LoadEmployees();
            ClearForm();

            MessageBox.Show("Employee deleted successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Retrieve_Click(object sender, RoutedEventArgs e)
        {
            LoadEmployees();

            MessageBox.Show("Employees retrieved successfully.", "Retrieved", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
        }

        private void EmployeeGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (EmployeeGrid.SelectedItem is Employee employee)
            {
                NameTextBox.Text = employee.Name;
                EmailTextBox.Text = employee.Email;
                DepartmentTextBox.Text = employee.Department;
                SalaryTextBox.Text = employee.Salary.ToString();
            }
        }

        private bool ValidateForm(out decimal salary)
        {
            salary = 0;

            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Please enter employee name.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(EmailTextBox.Text))
            {
                MessageBox.Show("Please enter employee email.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(DepartmentTextBox.Text))
            {
                MessageBox.Show("Please enter employee department.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!decimal.TryParse(SalaryTextBox.Text, out salary))
            {
                MessageBox.Show("Please enter a valid salary.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            NameTextBox.Clear();
            EmailTextBox.Clear();
            DepartmentTextBox.Clear();
            SalaryTextBox.Clear();

            EmployeeGrid.SelectedItem = null;
        }
    }
}