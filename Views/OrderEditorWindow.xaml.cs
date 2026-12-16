using System.Windows;
using PixelShop.Models;
using PixelShop.Services;

namespace PixelShop.Views
{
    public partial class OrderEditorWindow : Window
    {
        private readonly int? _orderId;

        public OrderEditorWindow(int? orderId)
        {
            _orderId = orderId;
            InitializeComponent();
            LoadEditor();
        }

        private void LoadEditor()
        {
            try
            {
                OrderEditorOptions options = PixelRepository.LoadOrderEditorOptions();
                StatusComboBox.ItemsSource = options.Statuses;
                PickupAddressComboBox.ItemsSource = options.PickupAddresses;

                if (_orderId.HasValue)
                {
                    Title = "Редактирование заказа";
                    HeaderTextBlock.Text = "Редактирование заказа";
                    OrderIdPanel.Visibility = Visibility.Visible;
                    OrderIdTextBox.Text = _orderId.Value.ToString();
                    ArticleTextBox.IsReadOnly = true;
                    DeleteButton.Visibility = Visibility.Visible;

                    OrderDetails? order = PixelRepository.LoadOrderDetails(_orderId.Value);
                    if (order == null)
                    {
                        throw new InvalidOperationException("Заказ не найден.");
                    }

                    ArticleTextBox.Text = order.Article;
                    StatusComboBox.SelectedItem = order.StatusName;
                    PickupAddressComboBox.SelectedItem = order.PickupAddress;
                    OrderDatePicker.SelectedDate = order.OrderDate;
                    IssueDatePicker.SelectedDate = order.IssueDate;
                }
                else
                {
                    Title = "Добавление заказа";
                    HeaderTextBlock.Text = "Добавление заказа";
                    if (options.Statuses.Count > 0)
                    {
                        StatusComboBox.SelectedIndex = 0;
                    }

                    if (options.PickupAddresses.Count > 0)
                    {
                        PickupAddressComboBox.SelectedIndex = 0;
                    }

                    OrderDatePicker.SelectedDate = DateTime.Today;
                    IssueDatePicker.SelectedDate = DateTime.Today;
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    exception.Message,
                    "Карточка заказа",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                Close();
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string article = ArticleTextBox.Text.Trim();
            if (article.Length == 0)
            {
                ShowValidation("Укажите артикул заказа.");
                return;
            }

            if (StatusComboBox.SelectedItem is not string statusName)
            {
                ShowValidation("Выберите статус заказа.");
                return;
            }

            if (PickupAddressComboBox.SelectedItem is not string pickupAddress)
            {
                ShowValidation("Выберите адрес пункта выдачи.");
                return;
            }

            if (!OrderDatePicker.SelectedDate.HasValue)
            {
                ShowValidation("Укажите дату заказа.");
                return;
            }

            if (!IssueDatePicker.SelectedDate.HasValue)
            {
                ShowValidation("Укажите дату выдачи.");
                return;
            }

            DateTime orderDate = OrderDatePicker.SelectedDate.Value.Date;
            DateTime issueDate = IssueDatePicker.SelectedDate.Value.Date;
            if (issueDate < orderDate)
            {
                ShowValidation("Дата выдачи не может предшествовать дате заказа.");
                return;
            }

            OrderDetails order = new OrderDetails
            {
                OrderId = _orderId ?? 0,
                Article = article,
                StatusName = statusName,
                PickupAddress = pickupAddress,
                OrderDate = orderDate,
                IssueDate = issueDate,
            };

            try
            {
                if (_orderId.HasValue)
                {
                    PixelRepository.UpdateOrder(order);
                    MessageBox.Show(
                        "Изменения заказа сохранены.",
                        "Редактирование заказа",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
                else
                {
                    PixelRepository.AddOrder(order);
                    MessageBox.Show(
                        "Заказ добавлен.",
                        "Добавление заказа",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }

                DialogResult = true;
                Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    exception.Message,
                    "Сохранение заказа",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_orderId.HasValue)
            {
                return;
            }

            MessageBoxResult confirmation = MessageBox.Show(
                "Удалить заказ «" + ArticleTextBox.Text.Trim() + "»? Связанные позиции заказа будут удалены.",
                "Удаление заказа",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);
            if (confirmation != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                if (!PixelRepository.DeleteOrder(_orderId.Value))
                {
                    MessageBox.Show(
                        "Заказ уже удален.",
                        "Заказ не найден",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show(
                        "Заказ удален.",
                        "Удаление заказа",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }

                DialogResult = true;
                Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    exception.Message,
                    "Удаление заказа",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void ShowValidation(string message)
        {
            MessageBox.Show(
                message,
                "Проверка данных",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
    }
}
