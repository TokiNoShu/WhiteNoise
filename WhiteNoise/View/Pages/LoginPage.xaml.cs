using System.Windows;
using System.Windows.Controls;
using WhiteNoise.Core;
using WhiteNoise.Model;

namespace WhiteNoise.View.Pages
{
    public partial class LoginPage : Page
    {
        private ModelContext _db;
        public LoginPage()
        {
            InitializeComponent();
            _db = new ModelContext();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TbLogin.Text) || string.IsNullOrEmpty(PbPassword.Password))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            try
            {
                User? user = _db.Users.FirstOrDefault(u => u.Login.ToLower() == TbLogin.Text.ToLower() &&
                                                         u.Password == PbPassword.Password);
                if (user == null)
                {
                    MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (Properties.Settings.Default.UserId > 0)
                {
                    using (var db = new ModelContext())
                    {
                        Session.CurrentUser = db.Users.Find(Properties.Settings.Default.UserId);
                    }
                }

                Session.CurrentUser = user;
                Properties.Settings.Default.UserId = Session.CurrentUser.UserId;
                Properties.Settings.Default.Save();

                MainWindow mainWindow = new();
                mainWindow.Show();
                Window currentWindow = Window.GetWindow(this);
                currentWindow.Close();
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Ошибка при входе: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnRegistration_Click(object sender, RoutedEventArgs e)
        {
            Util.UtilFrame?.Navigate(new RegPage());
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
