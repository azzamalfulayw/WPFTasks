using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using ThreeTasksWpfApp.Data;
using ThreeTasksWpfApp.Models;
using System.Net.Mail;

namespace ThreeTasksWpfApp.ViewModels
{
    public partial class EmployeeViewModel : ObservableObject
    {
        public ObservableCollection<Employee> Employees { get; } = new();

        [ObservableProperty]
        private Employee selectedEmployee = new Employee();

        public EmployeeViewModel()
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();

            LoadEmployees();
        }

        [RelayCommand]
        private void LoadEmployees()
        {
            Employees.Clear();

            using var db = new AppDbContext();

            var employees = db.Employees
                              .AsNoTracking()
                              .OrderBy(e => e.Id)
                              .ToList();

            foreach (var employee in employees)
            {
                Employees.Add(employee);
            }
        }

        [RelayCommand]
        private void AddEmployee()
        {
            if (!ValidateEmployee())
            {
                return;
            }

            var employee = new Employee
            {
                Name = SelectedEmployee.Name.Trim(),
                Email = SelectedEmployee.Email.Trim(),
                Department = SelectedEmployee.Department.Trim(),
                Salary = SelectedEmployee.Salary
            };

            using var db = new AppDbContext();

            db.Employees.Add(employee);
            db.SaveChanges();

            LoadEmployees();
            ClearForm();

            MessageBox.Show("Employee added successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        [RelayCommand]
        private void UpdateEmployee()
        {
            if (SelectedEmployee.Id == 0)
            {
                MessageBox.Show("Please select an employee to update.", "No Selection", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!ValidateEmployee())
            {
                return;
            }

            using var db = new AppDbContext();

            var employee = db.Employees.Find(SelectedEmployee.Id);

            if (employee == null)
            {
                MessageBox.Show("Employee not found.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            employee.Name = SelectedEmployee.Name.Trim();
            employee.Email = SelectedEmployee.Email.Trim();
            employee.Department = SelectedEmployee.Department.Trim();
            employee.Salary = SelectedEmployee.Salary;

            db.SaveChanges();

            LoadEmployees();
            ClearForm();

            MessageBox.Show("Employee updated successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        [RelayCommand]
        private void DeleteEmployee()
        {
            if (SelectedEmployee.Id == 0)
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

            var employee = db.Employees.Find(SelectedEmployee.Id);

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

        [RelayCommand]
        private void ClearForm()
        {
            SelectedEmployee = new Employee();
        }

        private bool ValidateEmployee()
        {
            string name = SelectedEmployee.Name?.Trim() ?? string.Empty;
            string email = SelectedEmployee.Email?.Trim() ?? string.Empty;
            string department = SelectedEmployee.Department?.Trim() ?? string.Empty;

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

            if (IsEmailAlreadyUsed(email, SelectedEmployee.Id))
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

            if (SelectedEmployee.Salary <= 0)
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

        private static bool IsEmailAlreadyUsed(string email, int employeeIdToIgnore = 0)
        {
            string normalizedEmail = email.Trim().ToLower();

            using var db = new AppDbContext();

            return db.Employees.Any(e =>
                e.Email.Trim().ToLower() == normalizedEmail &&
                e.Id != employeeIdToIgnore);
        }
    }
}