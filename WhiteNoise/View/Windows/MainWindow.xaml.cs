using System.Windows;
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
    }
}