using System.Collections.ObjectModel;
using System.Windows;
using PixelShop.Models;
using PixelShop.Services;

namespace PixelShop.Views
{
    public partial class ProductsWindow : Window
    {
        public ProductsWindow()
        {
            UserCaption = Session.DisplayName;
            if (Session.IsGuest)
            {
                RoleCaption = "Просмотр товаров";
            }
            else
            {
                RoleCaption = Session.RoleName;
            }

            InitializeComponent();
            DataContext = this;
        }

        public string UserCaption { get; }

        public string RoleCaption { get; }

        public ObservableCollection<ProductCard> Products { get; } = new ObservableCollection<ProductCard>();

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                IReadOnlyList<ProductCard> loaded = PixelRepository.LoadProducts();
                foreach (ProductCard card in loaded)
                {
                    Products.Add(card);
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    exception.Message,
                    "Список товаров",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            Session.SignOut();
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            Close();
        }
    }
}
