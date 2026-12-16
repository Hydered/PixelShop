using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Data;
using PixelShop.Models;
using PixelShop.Services;

namespace PixelShop.Views
{
    public partial class ProductsWindow : Window
    {
        private bool _isReady;

        public ProductsWindow()
        {
            UserCaption = Session.DisplayName;
            RoleCaption = Session.IsGuest ? "Просмотр товаров" : Session.RoleName;

            InitializeComponent();
            ProductsView = CollectionViewSource.GetDefaultView(Products);
            ProductsView.Filter = ProductFilter;
            DataContext = this;
            _isReady = true;
        }

        public string UserCaption { get; }

        public string RoleCaption { get; }

        public ObservableCollection<ProductCard> Products { get; } = new ObservableCollection<ProductCard>();

        public ICollectionView ProductsView { get; private set; } = null!;

        public Visibility ManagerToolsVisibility
        {
            get
            {
                return IsManagerOrAdmin ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        public Visibility AdminVisibility
        {
            get
            {
                return IsAdministrator ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        public Visibility OrdersVisibility
        {
            get
            {
                return IsManagerOrAdmin ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        private bool IsManagerOrAdmin
        {
            get
            {
                return IsAdministrator || string.Equals(
                    Session.RoleName,
                    "Менеджер",
                    StringComparison.OrdinalIgnoreCase);
            }
        }

        private bool IsAdministrator
        {
            get
            {
                return !Session.IsGuest && string.Equals(
                    Session.RoleName,
                    "Администратор",
                    StringComparison.OrdinalIgnoreCase);
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            RefreshProducts();
        }

        private void Filters_Changed(object sender, RoutedEventArgs e)
        {
            if (_isReady)
            {
                ApplyProductView();
            }
        }

        private bool ProductFilter(object item)
        {
            if (item is not ProductCard product)
            {
                return false;
            }

            string searchText = SearchTextBox.Text.Trim();
            if (searchText.Length > 0
                && product.SearchableText.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) < 0)
            {
                return false;
            }

            return DiscountFilterComboBox.SelectedIndex switch
            {
                1 => product.DiscountPercent >= 0m && product.DiscountPercent < 10m,
                2 => product.DiscountPercent >= 10m && product.DiscountPercent < 20m,
                3 => product.DiscountPercent >= 20m,
                _ => true,
            };
        }

        private void ApplyProductView()
        {
            ProductsView.SortDescriptions.Clear();
            switch (SortComboBox.SelectedIndex)
            {
                case 1:
                    ProductsView.SortDescriptions.Add(
                        new SortDescription(nameof(ProductCard.Price), ListSortDirection.Ascending));
                    break;
                case 2:
                    ProductsView.SortDescriptions.Add(
                        new SortDescription(nameof(ProductCard.Price), ListSortDirection.Descending));
                    break;
                case 3:
                    ProductsView.SortDescriptions.Add(
                        new SortDescription(nameof(ProductCard.StockQuantity), ListSortDirection.Ascending));
                    break;
                case 4:
                    ProductsView.SortDescriptions.Add(
                        new SortDescription(nameof(ProductCard.StockQuantity), ListSortDirection.Descending));
                    break;
            }

            ProductsView.Refresh();
        }

        private void RefreshProducts()
        {
            try
            {
                IReadOnlyList<ProductCard> loaded = PixelRepository.LoadProducts();
                Products.Clear();
                foreach (ProductCard card in loaded)
                {
                    Products.Add(card);
                }

                ApplyProductView();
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

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            if (!EnsureAdministrator())
            {
                return;
            }

            OpenProductEditor(null);
        }

        private void EditProductButton_Click(object sender, RoutedEventArgs e)
        {
            if (!EnsureAdministrator())
            {
                return;
            }

            if (sender is FrameworkElement element && element.DataContext is ProductCard product)
            {
                OpenProductEditor(product.ProductId);
            }
        }

        private void DeleteProductButton_Click(object sender, RoutedEventArgs e)
        {
            if (!EnsureAdministrator()
                || sender is not FrameworkElement element
                || element.DataContext is not ProductCard product)
            {
                return;
            }

            MessageBoxResult confirmation = MessageBox.Show(
                "Удалить товар «" + product.ProductName + "»? Это действие нельзя отменить.",
                "Удаление товара",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);
            if (confirmation != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                ProductDeletionResult result = PixelRepository.DeleteProduct(product.ProductId);
                if (result == ProductDeletionResult.InUseByOrder)
                {
                    MessageBox.Show(
                        "Нельзя удалить товар, который входит в заказ.",
                        "Удаление товара запрещено",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                if (result == ProductDeletionResult.NotFound)
                {
                    MessageBox.Show(
                        "Товар уже удален. Список будет обновлен.",
                        "Товар не найден",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show(
                        "Товар удален.",
                        "Удаление товара",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }

                RefreshProducts();
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    exception.Message,
                    "Удаление товара",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void OpenProductEditor(int? productId)
        {
            try
            {
                ProductEditorWindow editor = new ProductEditorWindow(productId)
                {
                    Owner = this,
                };
                if (editor.ShowDialog() == true)
                {
                    RefreshProducts();
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    exception.Message,
                    "Карточка товара",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private bool EnsureAdministrator()
        {
            if (IsAdministrator)
            {
                return true;
            }

            MessageBox.Show(
                "Добавлять, редактировать и удалять товары может только администратор.",
                "Действие запрещено",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            return false;
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            Session.SignOut();
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            Close();
        }

        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            if (!IsManagerOrAdmin)
            {
                MessageBox.Show(
                    "Просматривать заказы могут менеджер и администратор.",
                    "Действие запрещено",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            OrdersWindow ordersWindow = new OrdersWindow
            {
                Owner = this,
            };
            ordersWindow.ShowDialog();
        }
    }
}
