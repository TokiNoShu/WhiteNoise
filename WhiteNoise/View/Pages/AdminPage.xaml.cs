using System.Windows.Controls;
using WhiteNoise.Model;
using WhiteNoise.ViewModels;

namespace WhiteNoise.View.Pages
{
    public partial class AdminPage : Page
    {
        public AdminPage()
        {
            InitializeComponent();
            DataContext = new AdminPageViewModel();
        }
        private void StatusCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var combo = sender as ComboBox;
            var order = combo?.DataContext as Order;
            if (order != null && combo.SelectedItem is ComboBoxItem selectedItem)
            {
                string newStatus = selectedItem.Content.ToString();
                if (order.Status != newStatus)
                {
                    order.Status = newStatus;
                    using (var db = new ModelContext())
                    {
                        db.Orders.Attach(order);
                        db.Entry(order).Property(x => x.Status).IsModified = true;
                        db.SaveChanges();
                    }
                }
            }
        }
    }
}
