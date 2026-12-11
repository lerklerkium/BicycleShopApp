using System.Linq;
using System.Windows;
using BicycleShopApp.Data;
using BicycleShopApp.Models;

namespace BicycleShopApp.Views
{
    /// <summary>
    /// Логика входа в систему и разграничения прав.
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            CheckDatabaseConnection();
        }

        private void CheckDatabaseConnection()
        {
            try
            {
                using var db = new BicycleDbContext();
                if (!db.Database.CanConnect())
                {
                    MessageBox.Show("Не удалось подключиться к БД BicycleShopDb! Проверьте строку подключения.",
                                    "Ошибка подключения", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка БД: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = TxtLogin.Text.Trim();
            string password = PwdPassword.Password.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Заполните логин и пароль!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using var db = new BicycleDbContext();
            User? user = db.Users.FirstOrDefault(u => u.UserLogin == login && u.UserPassword == password);

            if (user != null)
            {
                ProductsWindow mainWindow = new ProductsWindow(user);
                mainWindow.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnGuest_Click(object sender, RoutedEventArgs e)
        {
            ProductsWindow mainWindow = new ProductsWindow(null);
            mainWindow.Show();
            this.Close();
        }
    }
}
