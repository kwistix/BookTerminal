using BookTerminal.Desktop.Services;
using System.Windows;
using System.Windows.Controls;

namespace BookTerminal.Desktop.Windows
{
    /// <summary>
    /// Окно просмотра и редактирования статуса и даты доставки заказа.
    /// </summary>
    public partial class ManageOrdersWindow : Window
    {
        private readonly ApiService _apiService = new();
        private int _loadedOrderId;

        public ManageOrdersWindow()
        {
            InitializeComponent();
        }

        private async void FindOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(OrderIdTextBox.Text.Trim(), out int orderId))
            {
                MessageBox.Show("Введите корректный числовой номер заказа.", "Ошибка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var order = await _apiService.GetOrderByIdAsync(orderId);
            if (order == null)
            {
                OrderDetailsPanel.Visibility = Visibility.Collapsed;
                MessageBox.Show($"Заказ №{orderId} не найден.", "Результат поиска",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            _loadedOrderId = order.OrderId;
            OrderDateTextBlock.Text = $"Дата заказа: {order.OrderDate:dd.MM.yyyy HH:mm}";
            ClientFullNameTextBlock.Text = $"ФИО клиента: {order.ClientFullName}";
            DeliveryDatePicker.SelectedDate = order.DeliveryDate;

            foreach (ComboBoxItem item in StatusComboBox.Items)
            {
                if (item.Tag?.ToString() == order.StatusId.ToString())
                {
                    StatusComboBox.SelectedItem = item;
                    break;
                }
            }

            OrderDetailsPanel.Visibility = Visibility.Visible;
        }

        private async void SaveChangesButton_Click(object sender, RoutedEventArgs e)
        {
            if (StatusComboBox.SelectedItem is ComboBoxItem selectedItem &&
                int.TryParse(selectedItem.Tag?.ToString(), out int statusId))
            {
                bool success = await _apiService.UpdateOrderAsync(_loadedOrderId, statusId, DeliveryDatePicker.SelectedDate);
                if (success)
                {
                    MessageBox.Show("Данные заказа успешно обновлены.", "Сохранено",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Не удалось обновить заказ.", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e) => Close();
    }
}
