using Microsoft.EntityFrameworkCore;
using QRCoder;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using WhiteNoise.Core;
using WhiteNoise.Model;
using WhiteNoise.ViewModels;

namespace WhiteNoise.View.Pages
{
    public partial class CheckoutPage : Page
    {
        private CheckoutViewModel _viewModel;
        public CheckoutPage()
        {
            InitializeComponent();
            _viewModel = new CheckoutViewModel();
            DataContext = _viewModel;

            CardRadio.Checked += (s, e) => { CardPanel.Visibility = Visibility.Visible; SbpPanel.Visibility = Visibility.Collapsed; };
            SbpRadio.Checked += (s, e) => { CardPanel.Visibility = Visibility.Collapsed; SbpPanel.Visibility = Visibility.Visible; GenerateQrCode(); };
        }

        private void GenerateQrCode()
        {
            if (_viewModel.TotalAmount > 0)
            {
                string qrText = $"https://vkvideo.ru/video-192685178_456244109";
                using (var qrGenerator = new QRCodeGenerator())
                {
                    var qrCodeData = qrGenerator.CreateQrCode(qrText, QRCodeGenerator.ECCLevel.Q);
                    var qrCode = new QRCode(qrCodeData);
                    var qrBitmap = qrCode.GetGraphic(20);
                    using (var ms = new System.IO.MemoryStream())
                    {
                        qrBitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                        ms.Position = 0;
                        var bitmapImage = new BitmapImage();
                        bitmapImage.BeginInit();
                        bitmapImage.StreamSource = ms;
                        bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                        bitmapImage.EndInit();
                        QrCodeImage.Source = bitmapImage;
                    }
                }
            }
        }

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            Util.UtilFrame?.Navigate(new CartPage());
        }

        private async void ConfirmOrderBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(CustomerNameBox.Text) ||
                string.IsNullOrWhiteSpace(AddressBox.Text) ||
                string.IsNullOrWhiteSpace(PhoneBox.Text))
            {
                MessageBox.Show("Заполните все обязательные поля(Никнейм, телефон, адрес)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_viewModel.CartItems.Count == 0)
            {
                MessageBox.Show("Корзина пуста.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            using (var db = new ModelContext())
            {
                var order = new Order
                {
                    UserId = Session.CurrentUser?.UserId,
                    OrderDate = DateTime.Now,
                    CustomerName = CustomerNameBox.Text,
                    ShippingAddress = AddressBox.Text,
                    ContactPhone = PhoneBox.Text,
                    Email = EmailBox.Text,
                    TotalAmount = _viewModel.TotalAmount,
                    Status = "Pending",
                    PaymentMethod = CardRadio.IsChecked == true ? "Card" : "SBP"
                };
                db.Orders.Add(order);
                db.SaveChanges();

                foreach (var cartItem in _viewModel.CartItems)
                {
                    for (int i = 0; i < cartItem.Quantity; i++)
                    {
                        var orderItem = new OrderItem
                        {
                            OrderId = order.OrderId,
                            ProductId = cartItem.ProductId,
                            Quantity = 1,
                            PriceAtPurchase = cartItem.Product.Price
                        };
                        db.OrderItems.Add(orderItem);
                        db.SaveChanges();

                        string serialNumber = GenerateSerialNumber(cartItem.ProductId);
                        var productSerial = new ProductSerialNumber
                        {
                            ProductId = cartItem.ProductId,
                            SerialNumber = serialNumber,
                            IsAvailable = false,
                            OrderItemId = orderItem.OrderItemId,
                            SoldDate = DateTime.Now
                        };
                        db.ProductSerialNumbers.Add(productSerial);
                        db.SaveChanges();

                        orderItem.ProductSerialNumberId = productSerial.ProductSerialNumberId;
                        db.SaveChanges();

                        var product = db.Products.Find(cartItem.ProductId);
                        if (product != null) product.StockQuantity--;
                    }
                }


                var cart = db.Carts.Include(c => c.CartItems).FirstOrDefault(c => c.UserId == Session.CurrentUser.UserId);
                if (cart != null)
                {
                    db.CartItems.RemoveRange(cart.CartItems);
                    db.Carts.Remove(cart);
                }

                db.SaveChanges();
            }
            if (CardRadio.IsChecked == true)
            {
                await SimulateCardPayment();
            }
            else
            {
                var result = MessageBox.Show("После оплаты нажмите ОК", "СБП", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            using (var db = new ModelContext())
            {
                var lastOrder = db.Orders.OrderByDescending(o => o.OrderId).FirstOrDefault();
                if (lastOrder != null)
                {
                    lastOrder.Status = "Paid";
                    db.SaveChanges();
                }
            }

            MessageBox.Show("Заказ успешно оформлен и оплачен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            var mainWindow = Application.Current.Windows.OfType<MainWindow>().FirstOrDefault();
            if (mainWindow != null)
            {
                mainWindow.MainFrame.UpdateLayout();
                mainWindow.MainFrame.Navigate(new CatalogPage());
                mainWindow.Activate();
            }
            else
            {
                MessageBox.Show("Ошибка: главное окно не найдено.");
            }
        }
        private async Task SimulateCardPayment()
        {
            await Task.Delay(500);
            MessageBox.Show("Оплата по карте прошла успешно (симуляция).", "Оплата", MessageBoxButton.OK, MessageBoxImage.Information);
            
        }
        private string GenerateSerialNumber(int productId)
        {
            return $"SN-{productId}-{DateTime.Now:yyyyMMddHHmmss}-{Guid.NewGuid().ToString().Substring(0, 4)}";
        }
    }
}
