using System.Windows;
using System.Windows.Input;
using WhiteNoise.Core;
using WhiteNoise.View.Pages;
using WhiteNoise.View.Windows;

namespace WhiteNoise
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            CheckProfile();
            Util.UtilFrame = MainFrame;
            MainFrame.Navigate(new CatalogPage());
            UpdateAdminButtonVisibility();
        }

        public void CheckProfile()
        {
            if (Session.CurrentUser == null)
            {
                RegWindow regWindow = new();
                regWindow.Show();
                Close();
            }
        }
        private void UpdateAdminButtonVisibility()
        {
            if (Session.CurrentUser != null && Session.CurrentUser.Role == "Admin")
                adminBtn.Visibility = Visibility.Visible;
            else
                adminBtn.Visibility = Visibility.Collapsed;
        }
        private void CatalogBtn_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new CatalogPage());
        }

        private void CartBtn_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new CartPage());
        }

        private void ProfileBtn_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ProfilePage());
        }

        private void AdminBtn_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new AdminPage());
        }
        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void AppBar_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                DragMove();
            }
        }
    }
}