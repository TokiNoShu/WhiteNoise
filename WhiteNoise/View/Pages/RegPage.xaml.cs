using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using WhiteNoise.Core;
using WhiteNoise.Model;
using static QRCoder.PayloadGenerator;

namespace WhiteNoise.View.Pages
{
    public partial class RegPage : Page
    {
        private ModelContext _db;
        public RegPage()
        {
            InitializeComponent();
            _db = new ModelContext();
            this.Unloaded += (s, e) => _db?.Dispose();
        }

        private void BtnRegistration_Click(object sender, RoutedEventArgs e)
        {
            if (_db == null) return;
            if (string.IsNullOrEmpty(TbLogin.Text) ||
               string.IsNullOrEmpty(PbPassword.Password) ||
               string.IsNullOrEmpty(TbMail.Text))
            {
                MessageBox.Show("Ошибка ввода данных",
                                "Системное сообщение",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
            else if (PbPassword.Password != PbPasswordConfirm.Password)
            {
                MessageBox.Show("Пароли отличаются",
                                "Системное сообщение",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
            else
            {
                try
                {
                    bool exists = _db.Users.Any(u => u.Login.ToLower() == TbLogin.Text.ToLower());
                    if (exists)
                    {
                        MessageBox.Show("Пользователь с таким логином уже существует");
                        return;
                    }
                    string mail = TbMail.Text.Trim();
                    string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                    if (string.IsNullOrWhiteSpace(TbMail.Text))
                    {
                        MessageBox.Show("Введите электронную почту", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    else if (!Regex.IsMatch(mail, pattern))
                    {
                        MessageBox.Show("Введите корректную электронную почту", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    bool mailExists = _db.Users.Any(u => u.Email.ToLower() == TbMail.Text.ToLower());
                    if (mailExists)
                    {
                        MessageBox.Show("Эта электронная почта уже используется");
                        return;
                    }

                    var newUser = new User
                    {
                        Login = TbLogin.Text,
                        Password = PbPassword.Password,
                        Email = TbMail.Text,
                    };

                    _db?.Users.Add(newUser);
                    _db?.SaveChanges();
                    MessageBox.Show("Аккаунт пользователя успешно создан",
                                    "Системное сообщение",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Information);

                    Util.UtilFrame?.Navigate(new LoginPage());
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message.ToString(),
                                    "Системное сообщение",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Error);
                }
            }
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            Util.UtilFrame?.Navigate(new LoginPage());
        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            Window window = Window.GetWindow(this);
            window.WindowState = WindowState.Minimized;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Window window = Window.GetWindow(this);
            window.Close();
        }
    }
}
