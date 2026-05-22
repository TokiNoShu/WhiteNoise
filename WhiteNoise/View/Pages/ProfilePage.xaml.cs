using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using WhiteNoise.Core;
using WhiteNoise.Model;
using WhiteNoise.View.Windows;
using static QRCoder.PayloadGenerator;

namespace WhiteNoise.View.Pages
{
    public partial class ProfilePage : Page
    {
        public ProfilePage()
        {
            InitializeComponent();
        }

        private void OrderBtn_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Application.Current.Windows.OfType<MainWindow>().FirstOrDefault();
            if (mainWindow != null)
            {
                mainWindow.MainFrame.UpdateLayout();
                mainWindow.MainFrame.Navigate(new OrdersPage());
                mainWindow.Activate();
            }
        }

        private void CartBtn_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Application.Current.Windows.OfType<MainWindow>().FirstOrDefault();
            if (mainWindow != null)
            {
                mainWindow.MainFrame.UpdateLayout();
                mainWindow.MainFrame.Navigate(new CartPage());
                mainWindow.Activate();
            }
        }

        private void ReviewsBtn_Click(object sender, RoutedEventArgs e)
        {
            Util.UtilFrame?.Navigate(new ReviewsPage());
        }

        private void WishlistBtn_Click(object sender, RoutedEventArgs e)
        {
            Util.UtilFrame?.Navigate(new WishlistPage());
        }

        private void SettingsBtn_Click(object sender, RoutedEventArgs e)
        {
            Util.UtilFrame?.Navigate(new ProfilePage());
        }

        private void SupportBtn_Click(object sender, RoutedEventArgs e)
        {
            Util.UtilFrame?.Navigate(new SupportPage());
        }

        private void LogOutBtn_Click(object sender, RoutedEventArgs e)
        {
            Session.CurrentUser = null;
            Properties.Settings.Default.UserId = 0;
            Properties.Settings.Default.Save();

            Window window = Window.GetWindow(this);
            window.Close();

            RegWindow regWindow = new();
            regWindow.Show();
        }

        private void ChangePasswordBtn_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new PasswordChangeDialog();
            if(dialog.ShowDialog() == true)
            {
                string currentPassword = dialog.CurrentPassword;
                string newPassword = dialog.NewPassword;
                string confirmPassword = dialog.ConfirmPassword;

                if(string.IsNullOrWhiteSpace(currentPassword) ||
                   string.IsNullOrWhiteSpace(newPassword) ||
                   newPassword != confirmPassword)
                {
                    MessageBox.Show("Пароли не совпадают или пустые", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                using(ModelContext db = new())
                {
                    var user = db.Users.Find(Session.CurrentUser.UserId);
                    if(user == null)
                    {
                        MessageBox.Show("Пользователь не найден", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    
                    if(user.Password != currentPassword)
                    {
                        MessageBox.Show("Неверный текущий пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    user.Password = newPassword;
                    db.SaveChanges();

                    MessageBox.Show("Пароль успешно изменён", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void DeleteProfileBtn_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите удалить аккаунт? Все ваши данные будут безвозвратно удалены.",
                                  "Удаление аккаунта",
                                  MessageBoxButton.YesNo,
                                  MessageBoxImage.Warning);
            if (result != MessageBoxResult.Yes)
                return;

            using (ModelContext db = new())
            {
                var user = db.Users.Include(u => u.Cart)
                                        .ThenInclude(c => c.CartItems)
                                    .Include(u => u.Wishlist)
                                        .ThenInclude(w => w.WishlistItems)
                                     .Include(u => u.Reviews)
                                     .Include(u => u.Orders)
                                     .FirstOrDefault(u => u.UserId == Session.CurrentUser.UserId);

                if (user == null)
                {
                    MessageBox.Show("Пользователь не найден", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if(user.Cart != null)
                {
                    db.CartItems.RemoveRange(user.Cart.CartItems);
                    db.Carts.Remove(user.Cart);
                }
                if(user.Wishlist != null)
                {
                    db.WishlistItems.RemoveRange(user.Wishlist.WishlistItems);
                    db.Wishlists.Remove(user.Wishlist);
                }
                db.Reviews.RemoveRange(user.Reviews);
                foreach (var order in user.Orders)
                {
                    order.UserId = null;
                }

                db.Users.Remove(user);
                db.SaveChanges();
            }

            Session.CurrentUser = null;
            Properties.Settings.Default.UserId = 0;
            Properties.Settings.Default.Save();

            RegWindow regWindow = new();
            regWindow.Show();

            Window window = Window.GetWindow(this);
            window.Close();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            NicknameTextBlock.Text = Session.CurrentUser.Login;
            ChangeData();
        }

        private void ChangeData()
        {
            NicknameTextBlock.Text = Session.CurrentUser.Login;
            DateOfRegTextBlock.Text = Session.CurrentUser.CreatedAt.ToShortDateString();
            NicknameTb.Text = Session.CurrentUser.Login;
            PhoneTb.Text = Session.CurrentUser.Phone;
            MailTb.Text = Session.CurrentUser.Email;
        }

        private void ChangePhone(object sender, RoutedEventArgs e)
        {
            string phone = PhoneTb.Text.Trim();
            string pattern = @"^(\+7|8)[\s\-]?\(?[0-9]{3}\)?[\s\-]?[0-9]{3}[\s\-]?[0-9]{2}[\s\-]?[0-9]{2}$";
            if (string.IsNullOrWhiteSpace(PhoneTb.Text))
            {
                MessageBox.Show("Введите номер телефона", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            else if (!Regex.IsMatch(phone, pattern))
            {
                MessageBox.Show("Введите корректный номер телефона", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            using (ModelContext db = new())
            {
                var user = db.Users.Find(Session.CurrentUser.UserId);
                bool phoneExists = db.Users.Any(u => u.UserId != user.UserId && u.Phone == phone);
                if (phoneExists)
                {
                    MessageBox.Show("Этот номер телефона уже используется другим пользователем", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                user.Phone = phone;
                db.SaveChanges();
                MessageBox.Show("Телефон успешно изменён", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            ChangeData();
        }

        private void ChangeMail(object sender, RoutedEventArgs e)
        {
            string mail = MailTb.Text.Trim();
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (string.IsNullOrWhiteSpace(MailTb.Text))
            {
                MessageBox.Show("Введите электронную почту", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            else if (!Regex.IsMatch(mail, pattern))
            {
                MessageBox.Show("Введите корректную электронную почту", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            using (ModelContext db = new())
            {
                var user = db.Users.Find(Session.CurrentUser.UserId);
                bool mailExists = db.Users.Any(u => u.UserId != user.UserId && u.Email == mail);
                if (mailExists)
                {
                    MessageBox.Show("Эта электронная почта уже используется другим пользователем", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                user.Email = mail;
                db.SaveChanges();
                MessageBox.Show("Электронная почта успешно изменена", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            ChangeData();
        }

        private void ChangeNicname(object sender, RoutedEventArgs e)
        {
            string nickname = NicknameTb.Text.Trim();
            if (string.IsNullOrWhiteSpace(PhoneTb.Text))
            {
                MessageBox.Show("Введите никнейм", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            using (ModelContext db = new())
            {
                var user = db.Users.Find(Session.CurrentUser.UserId);
                bool phoneExists = db.Users.Any(u => u.UserId != user.UserId && u.Login == nickname);
                if (phoneExists)
                {
                    MessageBox.Show("Эта электронная почта уже используется другим пользователем", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                user.Login = nickname;
                db.SaveChanges();
                MessageBox.Show("Телефон успешно изменён", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            ChangeData();
        }
    }
}
