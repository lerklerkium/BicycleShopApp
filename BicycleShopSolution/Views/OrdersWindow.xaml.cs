using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using BicycleShopApp.Data;
using BicycleShopApp.Models;

namespace BicycleShopApp.Views
{
    public partial class OrdersWindow : Window
    {
        private readonly User? _currentUser;

        public OrdersWindow(User? user)
        {
            InitializeComponent();
            _currentUser = user;

            if (_currentUser?.UserRoleId != 1)
            {
                BtnAddOrder.Visibility = Visibility.Collapsed;
            }

            LoadOrders();
        }

        public void LoadOrders()
        {
            using var db = new BicycleDbContext();
            LsbOrders.ItemsSource = db.Orders
            .Include(o => o.OrderStatus)
            .Include(o => o.PickupPoint)
            .ToList();
        }

        private void BtnAddOrder_Click(object sender, RoutedEventArgs e)
        {
            new OrderEditWindow(this).ShowDialog();
        }
    }
}
