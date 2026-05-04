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
using System.Windows.Shapes;
using WhiteNoise.Model;

namespace WhiteNoise.View.Windows
{
    /// <summary>
    /// Логика взаимодействия для OrdersDetailsDialog.xaml
    /// </summary>
    public partial class OrderDetailsDialog : Window
    {
        public Order Order { get; }
        public OrderDetailsDialog(Order order)
        {
            InitializeComponent();
            Owner = Application.Current.MainWindow;
            Order = order;
            DataContext = this;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
