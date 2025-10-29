using System;
using System.Windows;
using System.Windows.Media;

namespace BMIKalkulator
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnOblicz_Click(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(txtWzrost.Text, out double wzrost) ||
                !double.TryParse(txtMasa.Text, out double masa))
            {
                MessageBox.Show("Proszę wprowadzić poprawne wartości liczbowe.",
                    "Błąd danych", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (wzrost <= 0 || masa <= 0)
            {
                MessageBox.Show("Wzrost i masa muszą być większe od zera.",
                    "Błąd danych", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            double wzrostWMetrach = wzrost / 100.0;
            double bmi = masa / (wzrostWMetrach * wzrostWMetrach);
            bmi = Math.Round(bmi, 2);

            lblBMI.Text = $"BMI: {bmi}";

            string interpretacja;
            Brush kolor;

            if (bmi < 16)
            {
                interpretacja = "Wygłodzenie";
                kolor = Brushes.DarkRed;
            }
            else if (bmi < 17)
            {
                interpretacja = "Wychudzenie";
                kolor = Brushes.Red;
            }
            else if (bmi < 18.5)
            {
                interpretacja = "Niedowaga";
                kolor = Brushes.Orange;
            }
            else if (bmi < 25)
            {
                interpretacja = "Waga prawidłowa";
                kolor = Brushes.Green;
            }
            else if (bmi < 30)
            {
                interpretacja = "Nadwaga";
                kolor = Brushes.Orange;
            }
            else if (bmi < 35)
            {
                interpretacja = "Otyłość I stopnia";
                kolor = Brushes.Red;
            }
            else if (bmi < 40)
            {
                interpretacja = "Otyłość II stopnia";
                kolor = Brushes.DarkRed;
            }
            else
            {
                interpretacja = "Otyłość III stopnia (chorobliwa)";
                kolor = Brushes.Maroon;
            }

            lblInterpretacja.Text = interpretacja;
            lblInterpretacja.Foreground = kolor;
            lblBMI.Foreground = kolor;
        }
    }
}