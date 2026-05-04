using System.Windows.Controls;
using WhiteNoise.ViewModels;

namespace WhiteNoise.View.Pages
{
    public partial class CartPage : Page
    {
        public CartPage()
        {
            InitializeComponent();
            DataContext = new CartViewModel();
        }
    }
}
