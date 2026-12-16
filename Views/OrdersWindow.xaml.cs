using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using PixelShop.Models;
using PixelShop.Services;

namespace PixelShop.Views
{
    public partial class OrdersWindow : Window
    {
        public OrdersWindow()
        {
            InitializeComponent();
            DataContext = this;
        }

        public ObservableCollection<OrderCard> Orders { get; } = new ObservableCollection<OrderCard>();

        public Visibility AdminVisibility
        {
            get
            {
                return !Session.IsGuest && string.Equals(
                    Session.RoleName,
                    "Администратор",
                    StringComparison.OrdinalIgnoreCase)
                    ? Visibility.Visible
                    : Visibility.Collapsed;
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            RefreshOrders();
        }

        private void RefreshOrders()
        {
            try
            {
                IReadOnlyList<OrderCard> loaded = PixelRepository.LoadOrders();
                Orders.Clear();
                foreach (OrderCard order in loaded)
                {
                    Orders.Add(order);
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    exception.Message,
                    "Список заказов",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void AddOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (!EnsureAdministrator())
            {
                return;
            }

            OpenOrderEditor(null);
        }

        private void OrdersGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (!EnsureAdministrator())
            {
                return;
            }

            if (sender is System.Windows.Controls.DataGrid grid
                && grid.SelectedItem is OrderCard order)
            {
                OpenOrderEditor(order.OrderId);
            }
        }

        private void OpenOrderEditor(int? orderId)
        {
            try
            {
                OrderEditorWindow editor = new OrderEditorWindow(orderId)
                {
                    Owner = this,
                };
                if (editor.ShowDialog() == true)
                {
                    RefreshOrders();
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    exception.Message,
                    "Карточка заказа",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private bool EnsureAdministrator()
        {
            bool isAdministrator = !Session.IsGuest && string.Equals(
                Session.RoleName,
                "Администратор",
                StringComparison.OrdinalIgnoreCase);
            if (isAdministrator)
            {
                return true;
            }

            MessageBox.Show(
                "Добавлять, редактировать и удалять заказы может только администратор.",
                "Действие запрещено",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            return false;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
