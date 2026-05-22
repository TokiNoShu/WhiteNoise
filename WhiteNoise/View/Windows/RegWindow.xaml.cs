using System.Windows;
using System.Windows.Input;
using WhiteNoise.Core;
using WhiteNoise.View.Pages;

namespace WhiteNoise.View.Windows
{
    public partial class RegWindow : Window
    {
        public RegWindow()
        {
            InitializeComponent();
            CheckAccount();
            Util.UtilFrame = MainFrame;
            MainFrame.Navigate(new LoginPage());
        }
        private void CheckAccount()
        {
            if (Session.CurrentUser != null)
            {
                MainWindow mainWindow = new();
                mainWindow.Show();
                Close();
            }
        }
        private void AppBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                DragMove();
            }
        }
    }
}
