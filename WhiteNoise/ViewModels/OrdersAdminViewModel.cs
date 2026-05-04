using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using WhiteNoise.Model;
using WhiteNoise.View.Windows;

namespace WhiteNoise.ViewModels
{
    public class OrdersAdminViewModel : BaseViewModel
    {
        private ModelContext _db;
        private ObservableCollection<Order> _allOrders;
        private ObservableCollection<Order> _orders;
        public ObservableCollection<Order> Orders
        {
            get => _orders;
            set { _orders = value; OnPropertyChanged(); }
        }
        private string _searchSerialNumber;
        public string SearchSerialNumber
        {
            get => _searchSerialNumber;
            set { _searchSerialNumber = value; OnPropertyChanged(); }
        }

        public ICommand ViewDetailsCommand { get; }
        public ICommand SearchCommand { get; }

        public OrdersAdminViewModel()
        {
            _db = new ModelContext();
            LoadOrders();
            ViewDetailsCommand = new RelayCommand(ViewDetails);
            SearchCommand = new RelayCommand(ExecuteSearch);
        }

        private void LoadOrders()
        {
            var loaded = _db.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                        .ThenInclude(p => p.Warranty)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.ProductSerialNumber)
                .OrderByDescending(o => o.OrderDate)
                .ToList();
            _allOrders = new ObservableCollection<Order>(loaded);
            Orders = _allOrders;
            OnPropertyChanged(nameof(Orders));
        }

        private void ExecuteSearch(object parameter)
        {
            if (parameter?.ToString() == "reset")
            {
                SearchSerialNumber = "";
                Orders = _allOrders;
                return;
            }

            if (string.IsNullOrWhiteSpace(SearchSerialNumber))
            {
                Orders = _allOrders;
                return;
            }

            var trimmed = SearchSerialNumber.Trim();
            var filtered = _allOrders.Where(order => order.OrderItems
                                     .Any(oi => oi.ProductSerialNumber != null &&
                                                oi.ProductSerialNumber.SerialNumber.Contains(trimmed)))
                                     .ToList();
            Orders = new ObservableCollection<Order>(filtered);
            OnPropertyChanged(nameof(Orders));
        }

        private void ViewDetails(object parameter)
        {
            if(parameter is Order order)
            {
                var detailsDialog = new OrderDetailsDialog(order);
                detailsDialog.ShowDialog();
            }
        }
    }
}
