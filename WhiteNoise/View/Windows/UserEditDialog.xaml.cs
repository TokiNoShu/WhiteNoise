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
using WhiteNoise.Model;

namespace WhiteNoise.View.Windows
{
    public partial class UserEditDialog : Window
    {
        private User? _editingUser;
        public User? NewUser { get; private set; }
        private bool IsEditMode => _editingUser != null;
        public UserEditDialog(User? user = null)
        {
            InitializeComponent();
            _editingUser = user;
            Owner = Application.Current.MainWindow;
            LoadData();
        }

        private void LoadData()
        {
            if(IsEditMode && _editingUser != null)
            {
                Title = "Редактирование пользователя";
                LoginBox.Text = _editingUser.Login;
                EmailBox.Text = _editingUser.Email;
                PhoneBox.Text = _editingUser.Phone;
                UserPasswordBox.Password = _editingUser.Password;
                RoleCombo.SelectedIndex = _editingUser.Role == "Admin" ? 1 : 0;
            }
            else Title = "Добавление пользователя";
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LoginBox.Text))
            {
                MessageBox.Show("Логин обязателен.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(EmailBox.Text))
            {
                MessageBox.Show("Email обязателен.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!IsEditMode && string.IsNullOrWhiteSpace(UserPasswordBox.Password))
            {
                MessageBox.Show("При добавлении нового пользователя пароль обязателен.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var selectedRoleItem = RoleCombo.SelectedItem as ComboBoxItem;
            string role = selectedRoleItem?.Content.ToString() ?? "Customer";

            if (IsEditMode)
            {
                _editingUser!.Login = LoginBox.Text;
                _editingUser.Email = EmailBox.Text;
                _editingUser.Phone = PhoneBox.Text;
                _editingUser.Role = role;
                if (string.IsNullOrEmpty(UserPasswordBox.Password))
                    _editingUser.Password = UserPasswordBox.Password;
                NewUser = _editingUser;
            }
            else
            {
                NewUser = new User
                {
                    Login = LoginBox.Text,
                    Email = EmailBox.Text,
                    Phone = PhoneBox.Text,
                    Password = UserPasswordBox.Password,
                    Role = role,
                    CreatedAt = DateTime.Now
                };
            }
            DialogResult = true;
            Close();
        }
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
