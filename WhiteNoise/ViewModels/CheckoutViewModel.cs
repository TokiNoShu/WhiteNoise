using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using WhiteNoise.Model;

namespace WhiteNoise.ViewModels
{
    public class CheckoutViewModel : BaseViewModel
    {
        private ObservableCollection<CartItem> _cartItems;
        public ObservableCollection<CartItem> CartItems
        {
            get => _cartItems;
            set { _cartItems = value; OnPropertyChanged(); OnPropertyChanged(nameof(TotalAmount)); }
        }
        private string _login;
        public string Login
        {
            get => _login;
            set { _login = value; OnPropertyChanged(); }
        }

        private string _phone;
        public string Phone
        {
            get => _phone;
            set { _phone = value; OnPropertyChanged(); }
        }

        private string _email;
        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(); }
        }

        public decimal TotalAmount => CartItems?.Sum(ci => ci.Product.Price * ci.Quantity) ?? 0;

        public CheckoutViewModel()
        {
            LoadCart();
            if (Session.CurrentUser != null)
            {
                Login = Session.CurrentUser.Login;
                Phone = Session.CurrentUser.Phone ?? string.Empty;
                Email = Session.CurrentUser.Email;
            }
        }

        private void LoadCart()
        {
            if(Session.CurrentUser == null)
            {
                CartItems = new ObservableCollection<CartItem>();
                return;
            }

            using(var db = new ModelContext())
            {
                var cart = db.Carts.Include(c => c.CartItems)
                                   .ThenInclude(ci => ci.Product)
                                   .FirstOrDefault(c => c.UserId == Session.CurrentUser.UserId);
                if(cart != null)
                {
                    CartItems = new ObservableCollection<CartItem>(cart.CartItems);
                }
                else
                {
                    CartItems = new ObservableCollection<CartItem>();
                }
            }
        }
    }
}
