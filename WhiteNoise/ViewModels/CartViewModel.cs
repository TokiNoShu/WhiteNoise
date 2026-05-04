using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using WhiteNoise.Core;
using WhiteNoise.Model;
using WhiteNoise.View.Pages;

namespace WhiteNoise.ViewModels
{
    class CartViewModel : BaseViewModel
    {
        private ModelContext _db;
        private ObservableCollection<CartItem> _cartItems;
        public ObservableCollection<CartItem> CartItems
        {
            get => _cartItems;
            set { _cartItems = value; OnPropertyChanged(); OnPropertyChanged(nameof(TotalAmount)); }
        }

        public decimal TotalAmount => CartItems?.Sum(item => item.Product.Price * item.Quantity) ?? 0;

        public ICommand IncreaseQuantityCommand { get; }
        public ICommand DecreaseQuantityCommand { get; }
        public ICommand RemoveFromCartCommand { get; }
        public ICommand CheckoutCommand {  get; }

        public CartViewModel()
        {
            _db = new ModelContext();
            LoadCart();
            IncreaseQuantityCommand = new RelayCommand(IncreaseQuantity);
            DecreaseQuantityCommand = new RelayCommand(DecreaseQuantity);
            RemoveFromCartCommand = new RelayCommand(RemoveFromCart);
            CheckoutCommand = new RelayCommand(_ => Checkout());
        }

        private void LoadCart()
        {
            if(Session.CurrentUser == null)
            {
                CartItems = new ObservableCollection<CartItem>();
                return;
            }
            var cart = _db.Carts.Include(c => c.CartItems)
                                .ThenInclude(ci => ci.Product)
                                .FirstOrDefault(c => c.UserId == Session.CurrentUser.UserId);

            if(cart == null)
            {
                CartItems = [];
            }
            else
            {
                CartItems = new ObservableCollection<CartItem>(cart.CartItems);
            }
            OnPropertyChanged(nameof(CartItems));
            OnPropertyChanged(nameof(TotalAmount));
        }

        private void IncreaseQuantity(object parameter)
        {
            var cartItem = parameter as CartItem;
            if (cartItem == null) return;
            cartItem.Quantity++;

            var dbItem = _db.CartItems.FirstOrDefault(ci => ci.CartItemId == cartItem.CartItemId);
            if (dbItem != null)
            {
                dbItem.Quantity = cartItem.Quantity;
                _db.SaveChanges();
            }
            OnPropertyChanged(nameof(CartItems));
            OnPropertyChanged(nameof(TotalAmount));
            LoadCart();
        }
        private void DecreaseQuantity(object parameter)
        {
            var cartItem = parameter as CartItem;
            if (cartItem == null) return;
            if(cartItem.Quantity > 1)
            {
                cartItem.Quantity--;
                var dbItem = _db.CartItems.FirstOrDefault(ci => ci.CartItemId == cartItem.CartItemId);
                if (dbItem != null)
                {
                    dbItem.Quantity = cartItem.Quantity;
                    _db.SaveChanges();
                }
                OnPropertyChanged(nameof(CartItems));
                OnPropertyChanged(nameof(TotalAmount));
            }
            else
            {
                RemoveFromCart(cartItem);
            }
            LoadCart();
        }

        private void RemoveFromCart(object parameter)
        {
            var cartItem = parameter as CartItem;
            if(cartItem == null) return;

            var dbItem = _db.CartItems.FirstOrDefault(ci => ci.CartItemId == cartItem.CartItemId);
            if(dbItem != null)
            {
                _db.CartItems.Remove(dbItem);
                _db.SaveChanges();
            }
            CartItems.Remove(cartItem);
            OnPropertyChanged(nameof(CartItems));
            OnPropertyChanged(nameof(TotalAmount));
            LoadCart();
        }

        private void Checkout()
        {
            try
            {
                if (CartItems.Count == 0)
                {
                    MessageBox.Show("Корзина пуста.", "Оформление заказа", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (Session.CurrentUser == null)
                {
                    MessageBox.Show("Для оформления заказа необходимо войти.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (Util.UtilFrame == null)
                {
                    MessageBox.Show("Ошибка навигации: UtilFrame не инициализирован.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                var mainWindow = Application.Current.Windows.OfType<MainWindow>().FirstOrDefault();
                if (mainWindow != null)
                {
                    mainWindow.MainFrame.UpdateLayout();
                    mainWindow.MainFrame.Navigate(new CheckoutPage());
                    mainWindow.Activate();
                }
                else
                {
                    MessageBox.Show("Ошибка: главное окно не найдено.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при переходе: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
