using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using BicycleShopApp.Data;
using BicycleShopApp.Models;

namespace BicycleShopApp.Views
{
    /// <summary>
    /// Управление каталогом товаров, поиском и фильтрацией.
    /// </summary>
    public partial class ProductsWindow : Window
    {
        private readonly User? _currentUser;
        private List<Product> _allProducts = new();
        private ProductEditWindow? _editWindow = null;

        public ProductsWindow(User? user)
        {
            InitializeComponent();
            _currentUser = user;
            TxtUserInfo.Text = _currentUser != null ? _currentUser.FullName : "Гость";

            ConfigurePermissions();
            LoadProducts();
        }

        public void LoadProducts()
        {
            using var db = new BicycleDbContext();
            _allProducts = db.Products
            .Include(p => p.Category)
            .Include(p => p.Manufacturer)
            .Include(p => p.Supplier)
            .ToList();

            ApplyFilters();
        }

        private void FilterChanged(object sender, RoutedEventArgs e) => ApplyFilters();

        /// <summary>
        /// Выполняет комбинированную фильтрацию, поиск и сортировку в реальном времени.
        /// </summary>
        private void ApplyFilters()
        {
            // Защита от вызова во время выполнения InitializeComponent(), пока элементы еще null
            if (CmbSort == null || CmbDiscountFilter == null || TxtSearch == null || LsbProducts == null)
                return;

            var list = _allProducts.AsEnumerable();

            // 1. Поиск в реальном времени
            string search = TxtSearch.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(search))
            {
                list = list.Where(p => p.ProductName.ToLower().Contains(search)
                                    || (p.ProductDescription != null && p.ProductDescription.ToLower().Contains(search))
                                    || (p.Category != null && p.Category.CategoryName.ToLower().Contains(search))
                                    || (p.Manufacturer != null && p.Manufacturer.ManufacturerName.ToLower().Contains(search)));
            }

            // 2. Фильтрация по скидкам
            switch (CmbDiscountFilter.SelectedIndex)
            {
                case 1: list = list.Where(p => (p.ProductDiscountAmount ?? 0) < 12); break;
                case 2: list = list.Where(p => (p.ProductDiscountAmount ?? 0) >= 12 && (p.ProductDiscountAmount ?? 0) < 19); break;
                case 3: list = list.Where(p => (p.ProductDiscountAmount ?? 0) >= 19); break;
            }

            // 3. Сортировка
            switch (CmbSort.SelectedIndex)
            {
                case 1: list = list.OrderBy(p => p.FinalCost); break;
                case 2: list = list.OrderByDescending(p => p.FinalCost); break;
                case 3: list = list.OrderBy(p => p.ProductQuantityInStock); break;
                case 4: list = list.OrderByDescending(p => p.ProductQuantityInStock); break;
            }

            var result = list.ToList();
            LsbProducts.ItemsSource = result;

            if (TxtStatus != null)
            {
                TxtStatus.Text = $"Отображено элементов: {result.Count} из {_allProducts.Count}";
            }
        }

        private void ConfigurePermissions()
        {
            bool isGuestOrClient = _currentUser == null || _currentUser.UserRoleId == 3;
            if (isGuestOrClient)
            {
                PanelFilters.Visibility = Visibility.Collapsed;
                BtnAddProduct.Visibility = Visibility.Collapsed;
                BtnOrders.Visibility = Visibility.Collapsed;
            }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            this.Close();
        }

        private void BtnOrders_Click(object sender, RoutedEventArgs e)
        {
            new OrdersWindow(_currentUser).ShowDialog();
        }

        private void BtnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            OpenEditWindow(null);
        }

        private void LsbProducts_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (_currentUser?.UserRoleId == 1 && LsbProducts.SelectedItem is Product selected)
            {
                OpenEditWindow(selected);
            }
        }

        private void OpenEditWindow(Product? product)
        {
            if (_editWindow != null && _editWindow.IsLoaded)
            {
                MessageBox.Show("Нельзя открыть более одного окна редактирования!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                _editWindow.Focus();
                return;
            }

            _editWindow = new ProductEditWindow(product, this);
            _editWindow.Show();
        }
    }
}
