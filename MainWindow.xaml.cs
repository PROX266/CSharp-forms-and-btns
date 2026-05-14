using System;
using System.Windows;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private int currentFontSize = 14;

        public MainWindow()
        {
            InitializeComponent();
            UpdateUI();
        }

        private void btnPlus_Click(object sender, RoutedEventArgs e)
        {
            if (currentFontSize < 24)
            {
                currentFontSize += 2;
                UpdateUI();
            }
        }

        private void btnMinus_Click(object sender, RoutedEventArgs e)
        {
            if (currentFontSize > 10)
            {
                currentFontSize -= 2;
                UpdateUI();
            }
        }

        private void UpdateUI()
        {
            txtDisplay.FontSize = currentFontSize;

            sizeDisplay.Content = currentFontSize.ToString();

            btnPlus.IsEnabled = (currentFontSize < 24);
            btnMinus.IsEnabled = (currentFontSize > 10);
        }
    }
}