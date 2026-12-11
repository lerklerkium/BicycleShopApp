using System;
using System.IO;
using System.Linq;
using System.Windows;
using Microsoft.Win32;
using BicycleShopApp.Data;
using BicycleShopApp.Models;

namespace BicycleShopApp.Views
{
    public partial class ProductEditWindow : Window
    {
        private readonly Product? _currentProduct;
        private readonly ProductsWindow _parentWindow;
        private string? _selectedPhotoFileName = null;

        public ProductEditWindow(Product? product, ProductsWindow parent)
        {
            InitializeComponent();
            _currentProduct = product;
            _parentWindow = parent;

            LoadDictionaries();

            if (_currentProduct != null)
            {
                TxtArticle.Text = _currentProduct.ProductArticleNumber;
                TxtArticle.IsEnabled = false;
                TxtName.Text = _currentProduct.ProductName;
                TxtCost.Text = _currentProduct.ProductCost.ToString();
                TxtDiscount.Text = _currentProduct.ProductDiscountAmount?.ToString() ?? "0";
                TxtStock.Text = _currentProduct.ProductQuantityInStock.ToString();
                TxtDescription.Text = _currentProduct.ProductDescription;
                _selectedPhotoFileName = _currentProduct.ProductPhoto;

                CmbCategory.SelectedValue = _currentProduct.ProductCategoryId;
                CmbManufacturer.SelectedValue = _currentProduct.ProductManufacturerId;
                CmbSupplier.SelectedValue = _currentProduct.ProductSupplierId;
            }
            else
            {
                BtnDelete.Visibility = Visibility.Collapsed;
            }
        }

        private void LoadDictionaries()
        {
            using var db = new BicycleDbContext();
            CmbCategory.ItemsSource = db.Categories.ToList();
            CmbCategory.SelectedValuePath = "CategoryId";

            CmbManufacturer.ItemsSource = db.Manufacturers.ToList();
            CmbManufacturer.SelectedValuePath = "ManufacturerId";

            CmbSupplier.ItemsSource = db.Suppliers.ToList();
            CmbSupplier.SelectedValuePath = "SupplierId";
        }

        private void BtnSelectPhoto_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog { Filter = "Изображения|*.jpg;*.jpeg;*.png" };
            if (dlg.ShowDialog() == true)
            {
                string destDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");
                Directory.CreateDirectory(destDir);

                string newFileName = Path.GetFileName(dlg.FileName);
                string destPath = Path.Combine(destDir, newFileName);

                File.Copy(dlg.FileName, destPath, true);
                _selectedPhotoFileName = newFileName;
                MessageBox.Show("Изображение успешно загружено!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!decimal.TryParse(TxtCost.Text, out decimal cost) || cost < 0 ||
                !int.TryParse(TxtStock.Text, out int stock) || stock < 0)
            {
                MessageBox.Show("Укажите корректные неотрицательные значения стоимости и количества!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            using var db = new BicycleDbContext();
            if (_currentProduct == null)
            {
                Product newProduct = new Product
                {
                    ProductArticleNumber = TxtArticle.Text.Trim(),
                    ProductName = TxtName.Text.Trim(),
                    ProductCategoryId = (int)(CmbCategory.SelectedValue ?? 1),
                    ProductManufacturerId = (int)(CmbManufacturer.SelectedValue ?? 1),
                    ProductSupplierId = (int)(CmbSupplier.SelectedValue ?? 1),
                    ProductCost = cost,
                    ProductDiscountAmount = byte.TryParse(TxtDiscount.Text, out byte d) ? d : (byte)0,
                    ProductQuantityInStock = stock,
                    ProductDescription = TxtDescription.Text.Trim(),
                    ProductPhoto = _selectedPhotoFileName
                };
                db.Products.Add(newProduct);
            }
            else
            {
                var target = db.Products.First(p => p.ProductArticleNumber == _currentProduct.ProductArticleNumber);
                target.ProductName = TxtName.Text.Trim();
                target.ProductCategoryId = (int)(CmbCategory.SelectedValue ?? 1);
                target.ProductManufacturerId = (int)(CmbManufacturer.SelectedValue ?? 1);
                target.ProductSupplierId = (int)(CmbSupplier.SelectedValue ?? 1);
                target.ProductCost = cost;
                target.ProductDiscountAmount = byte.TryParse(TxtDiscount.Text, out byte d) ? d : (byte)0;
                target.ProductQuantityInStock = stock;
                target.ProductDescription = TxtDescription.Text.Trim();
                target.ProductPhoto = _selectedPhotoFileName;
            }

            db.SaveChanges();
            _parentWindow.LoadProducts();
            this.Close();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_currentProduct == null) return;

            using var db = new BicycleDbContext();
            bool hasOrders = db.OrderProducts.Any(op => op.ProductArticleNumber == _currentProduct.ProductArticleNumber);

            if (hasOrders)
            {
                MessageBox.Show("Нельзя удалить товар, который присутствует в заказе!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (MessageBox.Show("Удалить выбранный товар?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                var target = db.Products.First(p => p.ProductArticleNumber == _currentProduct.ProductArticleNumber);
                db.Products.Remove(target);
                db.SaveChanges();

                _parentWindow.LoadProducts();
                this.Close();
            }
        }
    }
}
