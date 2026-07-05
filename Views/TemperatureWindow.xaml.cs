using System;
using System.Windows;

namespace ThreeTasksWpfApp.Views
{
    public partial class TemperatureWindow : Window
    {
        public TemperatureWindow()
        {
            InitializeComponent();
        }

        private void FahrenheitToCelsius_Click(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(TemperatureTextBox.Text, out double fahrenheit))
            {
                MessageBox.Show("Please enter a valid number.", "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            double celsius = (fahrenheit - 32) * 5 / 9;

            ResultTextBlock.Text = $"{fahrenheit} °F = {Math.Round(celsius, 2)} °C";
        }

        private void CelsiusToFahrenheit_Click(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(TemperatureTextBox.Text, out double celsius))
            {
                MessageBox.Show("Please enter a valid number.", "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            double fahrenheit = (celsius * 9 / 5) + 32;

            ResultTextBlock.Text = $"{celsius} °C = {Math.Round(fahrenheit, 2)} °F";
        }
    }
}