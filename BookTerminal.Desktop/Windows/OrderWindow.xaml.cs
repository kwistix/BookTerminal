using BookTerminal.Desktop.Models;
using BookTerminal.Desktop.Services;
using Microsoft.Win32;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace BookTerminal.Desktop.Windows
{
    /// <summary>
    /// Окно редактирования состава заказа и сохранения талона.
    /// </summary>
    public partial class OrderWindow : Window
    {
        private readonly ApiService _apiService = new();

        public OrderWindow()
        {
            InitializeComponent();
            RefreshOrderView();
        }

        private void RefreshOrderView()
        {
            OrderItemsGrid.ItemsSource = null;
            OrderItemsGrid.ItemsSource = CurrentOrderSession.Items;

            string fullName = Properties.Settings.Default.CurrentUserFullName;
            ClientNameTextBlock.Text = string.IsNullOrEmpty(fullName)
                ? "Клиент: Гость"
                : $"Клиент: {fullName}";

            RecalculateTotal();
        }

        private void RecalculateTotal()
        {
            decimal total = CurrentOrderSession.Items.Sum(i => i.TotalItemPrice);
            TotalSumTextBlock.Text = $"Итого к оплате: {total:N2} руб.";
        }

        private void QuantityTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is TextBox tb && tb.DataContext is CartItem item)
            {
                if (int.TryParse(tb.Text, out int qty))
                {
                    if (qty <= 0)
                    {
                        CurrentOrderSession.Items.Remove(item);
                        RefreshOrderView();
                        if (CurrentOrderSession.Items.Count == 0) Close();
                        return;
                    }
                    item.Quantity = qty;
                    RecalculateTotal();
                }
            }
        }

        private void RemoveItemButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is CartItem item)
            {
                if (MessageBox.Show($"Удалить «{item.Product.Title}» из заказа?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    CurrentOrderSession.Items.Remove(item);
                    RefreshOrderView();
                    if (CurrentOrderSession.Items.Count == 0) Close();
                }
            }
        }

        private async void SubmitOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentOrderSession.Items.Count == 0)
                return;

            int savedUserId = Properties.Settings.Default.CurrentUserId;
            int? userId = savedUserId > 0 ? savedUserId : null;

            var createdOrder = await _apiService.CreateOrderAsync(userId, CurrentOrderSession.Items);
            if (createdOrder == null)
            {
                MessageBox.Show("Не удалось сохранить заказ в базе данных.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Формирование талона и сохранение в .txt через диалог
            SaveTicketToFile(createdOrder);

            CurrentOrderSession.Clear();
            MessageBox.Show($"Заказ №{createdOrder.OrderId} успешно оформлен! Ваш код получения: {createdOrder.PickupCode}",
                "Заказ оформлен", MessageBoxButton.OK, MessageBoxImage.Information);
            Close();
        }

        private void SaveTicketToFile(CreatedOrderResponse order)
        {
            var sb = new StringBuilder();
            sb.AppendLine("=========================================");
            sb.AppendLine("         ТАЛОН НА ПОЛУЧЕНИЕ ЗАКАЗА       ");
            sb.AppendLine("=========================================");
            sb.AppendLine($"Номер заказа: {order.OrderId}");
            sb.AppendLine($"Дата заказа:  {order.OrderDate:dd.MM.yyyy HH:mm}");
            sb.AppendLine("Состав заказа:");
            foreach (var item in CurrentOrderSession.Items)
            {
                sb.AppendLine($" - {item.Product.Title} x {item.Quantity} шт. = {item.TotalItemPrice:N2} руб.");
            }
            sb.AppendLine("-----------------------------------------");
            sb.AppendLine($"Итоговая сумма: {CurrentOrderSession.Items.Sum(i => i.TotalItemPrice):N2} руб.");
            sb.AppendLine($"КОД ПОЛУЧЕНИЯ:  {order.PickupCode}");
            sb.AppendLine("=========================================");

            var saveDialog = new SaveFileDialog
            {
                Filter = "Текстовый файл (*.txt)|*.txt",
                FileName = $"Талон_заказ_{order.OrderId}.txt",
                Title = "Сохранить талон на получение заказа"
            };

            if (saveDialog.ShowDialog() == true)
            {
                File.WriteAllText(saveDialog.FileName, sb.ToString(), Encoding.UTF8);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e) => Close();
    }
}
