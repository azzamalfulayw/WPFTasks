using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows;
using ThreeTasksWpfApp.Data;
using ThreeTasksWpfApp.Models;
using System.Net.Mail;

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

            ShowAllEmployees();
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

            IdTextBox.Text = employee.Id.ToString();

            ShowAllEmployees();

            MessageBox.Show(
                $"Employee added successfully. Employee ID is {employee.Id}.",
                "Success",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void Retrieve_Click(object sender, RoutedEventArgs e)
        {
            if (!TryGetEmployeeId(out int employeeId))
            {
                return;
            }

            using var db = new AppDbContext();

            var employee = db.Employees
                             .AsNoTracking()
                             .FirstOrDefault(e => e.Id == employeeId);

            if (employee == null)
            {
                MessageBox.Show(
                    "Employee not found.",
                    "Not Found",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            FillForm(employee);

            EmployeesOutputTextBox.Text =
                $"Retrieved Employee:\nID: {employee.Id}\nName: {employee.Name}\nEmail: {employee.Email}\nDepartment: {employee.Department}\nSalary: {employee.Salary}";
        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            if (!TryGetEmployeeId(out int employeeId))
            {
                return;
            }

            if (!ValidateForm(out decimal salary, employeeId))
            {
                return;
            }

            using var db = new AppDbContext();

            var employee = db.Employees.Find(employeeId);

            if (employee == null)
            {
                MessageBox.Show(
                    "Employee not found.",
                    "Not Found",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            employee.Name = NameTextBox.Text.Trim();
            employee.Email = EmailTextBox.Text.Trim();
            employee.Department = DepartmentTextBox.Text.Trim();
            employee.Salary = salary;

            db.SaveChanges();

            ShowAllEmployees();

            MessageBox.Show(
                "Employee updated successfully.",
                "Success",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (!TryGetEmployeeId(out int employeeId))
            {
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

            var employee = db.Employees.Find(employeeId);

            if (employee == null)
            {
                MessageBox.Show(
                    "Employee not found.",
                    "Not Found",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            db.Employees.Remove(employee);
            db.SaveChanges();

            ClearForm();
            ShowAllEmployees();

            MessageBox.Show(
                "Employee deleted successfully.",
                "Success",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void ShowAll_Click(object sender, RoutedEventArgs e)
        {
            ShowAllEmployees();
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
        }

        private void ShowAllEmployees()
        {
            using var db = new AppDbContext();

            var employees = db.Employees
                              .AsNoTracking()
                              .OrderBy(e => e.Id)
                              .ToList();

            if (!employees.Any())
            {
                EmployeesOutputTextBox.Text = "No employees found.";
                return;
            }

            EmployeesOutputTextBox.Text = string.Join(
                Environment.NewLine,
                employees.Select(e =>
                    $"ID: {e.Id} | {e.Name} | {e.Email} | {e.Department} | Salary: {e.Salary}"));
        }

        private void FillForm(Employee employee)
        {
            IdTextBox.Text = employee.Id.ToString();
            NameTextBox.Text = employee.Name;
            EmailTextBox.Text = employee.Email;
            DepartmentTextBox.Text = employee.Department;
            SalaryTextBox.Text = employee.Salary.ToString();
        }

        private bool TryGetEmployeeId(out int employeeId)
        {
            if (!int.TryParse(IdTextBox.Text, out employeeId) || employeeId <= 0)
            {
                MessageBox.Show(
                    "Please enter a valid Employee ID.",
                    "Validation",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return false;
            }

            return true;
        }

        private bool ValidateForm(out decimal salary, int? employeeIdToIgnore = null)
        {
            salary = 0;

            string name = NameTextBox.Text.Trim();
            string email = EmailTextBox.Text.Trim();
            string department = DepartmentTextBox.Text.Trim();

            if (name.Length < 2)
            {
                MessageBox.Show(
                    "Employee name must be at least 2 characters.",
                    "Validation",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return false;
            }

            if (!IsValidEmail(email))
            {
                MessageBox.Show(
                    "Please enter a valid email address.",
                    "Validation",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return false;
            }

            if (IsEmailAlreadyUsed(email, employeeIdToIgnore))
            {
                MessageBox.Show(
                    "This email is already used by another employee.",
                    "Validation",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return false;
            }

            if (string.IsNullOrWhiteSpace(department))
            {
                MessageBox.Show(
                    "Please enter employee department.",
                    "Validation",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return false;
            }

            if (!decimal.TryParse(SalaryTextBox.Text, out salary) || salary <= 0)
            {
                MessageBox.Show(
                    "Please enter a valid salary greater than 0.",
                    "Validation",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            IdTextBox.Clear();
            NameTextBox.Clear();
            EmailTextBox.Clear();
            DepartmentTextBox.Clear();
            SalaryTextBox.Clear();
        }

        private static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return false;
            }

            try
            {
                var mailAddress = new MailAddress(email.Trim());

                return mailAddress.Address.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase)
                    && mailAddress.Host.Contains('.');
            }
            catch
            {
                return false;
            }
        }

        private static bool IsEmailAlreadyUsed(string email, int? employeeIdToIgnore = null)
        {
            string normalizedEmail = email.Trim().ToLower();

            using var db = new AppDbContext();

            return db.Employees.Any(e =>
                e.Email.Trim().ToLower() == normalizedEmail &&
                (!employeeIdToIgnore.HasValue || e.Id != employeeIdToIgnore.Value));
        }
    }
}