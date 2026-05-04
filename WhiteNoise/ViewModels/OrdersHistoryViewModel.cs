using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;
using WhiteNoise.Model;

namespace WhiteNoise.ViewModels
{
    public class OrdersHistoryViewModel : BaseViewModel
    {
        private ObservableCollection<Order> _orders;
        public ObservableCollection<Order> Orders
        {
            get => _orders;
            set { _orders = value; OnPropertyChanged(); }
        }

        public OrdersHistoryViewModel()
        {
            LoadOrders();
        }

        private void LoadOrders()
        {
            if(Session.CurrentUser == null)
            {
                Orders = new ObservableCollection<Order>();
                return;
            }

            using(var db = new ModelContext())
            {
                var userOrders = db.Orders.Where(o => o.UserId == Session.CurrentUser.UserId)
                                          .Include(o => o.OrderItems)
                                          .ThenInclude(oi => oi.Product)
                                          .OrderByDescending(o => o.OrderDate)
                                          .ToList();
                Orders = new ObservableCollection<Order>(userOrders);
            }
        }
    }
}
