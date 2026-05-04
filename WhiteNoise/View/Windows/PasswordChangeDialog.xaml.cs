using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WhiteNoise.View.Windows
{
    /// <summary>
    /// Логика взаимодействия для PasswordChangeDialog.xaml
    /// </summary>
    public partial class PasswordChangeDialog : Window
    {
        public string CurrentPassword { get; private set; }
        public string NewPassword { get; private set; }
        public string ConfirmPassword { get; private set; }

        public PasswordChangeDialog()
        {
            InitializeComponent();
            Owner = Application.Current.MainWindow;
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            CurrentPassword = CurrentPasswordBox.Password;
            NewPassword = NewPasswordBox.Password;
            ConfirmPassword = ConfirmPasswordBox.Password;

            if (string.IsNullOrWhiteSpace(CurrentPassword))
            {
                MessageBox.Show("Введите текущий пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(NewPassword))
            {
                MessageBox.Show("Введите новый пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (NewPassword != ConfirmPassword)
            {
                MessageBox.Show("Новый пароль и подтверждение не совпадают.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
