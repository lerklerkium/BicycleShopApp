using System;
using System.Linq;
using System.Windows;
using BicycleShopApp.Data;
using BicycleShopApp.Models;

namespace BicycleShopApp.Views
{
    public partial class OrderEditWindow : Window
    {
        private readonly OrdersWindow _parentWindow;

        public OrderEditWindow(OrdersWindow parent)
        {
            InitializeComponent();
            _parentWindow = parent;

            using var db = new BicycleDbContext();
            CmbStatus.ItemsSource = db.OrderStatuses.ToList();
            CmbStatus.SelectedValuePath = "StatusId";

            CmbPickup.ItemsSource = db.PickupPoints.ToList();
            CmbPickup.SelectedValuePath = "PickupPointId";

            DpDeliveryDate.SelectedDate = DateTime.Now.AddDays(3);
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            using var db = new BicycleDbContext();
            Order newOrder = new Order
            {
                OrderDate = DateTime.Now,
                OrderDeliveryDate = DpDeliveryDate.SelectedDate ?? DateTime.Now.AddDays(3),
                OrderStatusId = (int)(CmbStatus.SelectedValue ?? 1),
                OrderPickupPointId = (int)(CmbPickup.SelectedValue ?? 1),
                OrderReceiveCode = new Random().Next(100, 999)
            };

            db.Orders.Add(newOrder);
            db.SaveChanges();

            _parentWindow.LoadOrders();
            this.Close();
        }
    }
}
