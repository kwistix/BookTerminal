using BookTerminal.Desktop.Models;
using BookTerminal.Desktop.Services;
using System.Windows;
using System.Windows.Controls;

namespace BookTerminal.Desktop.Windows
{
    /// <summary>
    /// Главное окно каталога товаров терминала.
    /// </summary>
    public partial class CatalogWindow : Window
    {
        private readonly ApiService _apiService = new();
        private List<ProductDisplayModel> _allProducts = new();

        public CatalogWindow()
        {
            InitializeComponent();
            Loaded += CatalogWindow_Loaded;
        }

        private async void CatalogWindow_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateUserInterfaceState();
            await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            try
            {
                _allProducts = await _apiService.GetProductsAsync();
                var manufacturers = await _apiService.GetManufacturersAsync();

                var filterList = new List<string> { "Все производители" };
                filterList.AddRange(manufacturers);
                ManufacturerComboBox.ItemsSource = filterList;
                ManufacturerComboBox.SelectedIndex = 0;

                ApplyFiltersAndSort();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных с сервера API:\n{ex.Message}",
                    "Ошибка подключения", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void FilterControls_Changed(object sender, EventArgs e)
        {
            if (_allProducts.Count > 0)
                ApplyFiltersAndSort();
        }

        /// <summary>
        /// Применяет поиск, фильтрацию и сортировку в реальном времени.
        /// </summary>
        private void ApplyFiltersAndSort()
        {
            IEnumerable<ProductDisplayModel> query = _allProducts;

            // Поиск по наименованию без учета регистра
            string search = SearchTextBox.Text?.Trim() ?? string.Empty;
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(p => p.Title.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            // Фильтр по производителю
            if (ManufacturerComboBox.SelectedItem is string selectedManufacturer &&
                selectedManufacturer != "Все производители")
            {
                query = query.Where(p => p.Manufacturer == selectedManufacturer);
            }

            // Фильтр по минимальной цене
            if (decimal.TryParse(MinPriceTextBox.Text, out decimal minPrice))
            {
                query = query.Where(p => p.FinalPrice >= minPrice);
            }

            // Фильтр по максимальной цене
            if (decimal.TryParse(MaxPriceTextBox.Text, out decimal maxPrice))
            {
                query = query.Where(p => p.FinalPrice <= maxPrice);
            }

            // Сортировка по одному выбранному критерию
            query = SortComboBox.SelectedIndex switch
            {
                1 => query.OrderBy(p => p.FinalPrice),
                2 => query.OrderByDescending(p => p.FinalPrice),
                3 => query.OrderBy(p => p.Title),
                4 => query.OrderByDescending(p => p.Title),
                _ => query
            };

            var filteredList = query.ToList();
            ProductsListBox.ItemsSource = filteredList;
            RecordsCountTextBlock.Text = $"Показано: {filteredList.Count} из {_allProducts.Count}";

            if (filteredList.Count == 0 && _allProducts.Count > 0)
            {
                RecordsCountTextBlock.Text += " (Товары по заданным условиям не найдены)";
            }
        }

        private void OrderItemButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is ProductDisplayModel product)
            {
                CurrentOrderSession.AddProduct(product);
                UpdateOrderButtonVisibility();
            }
        }


        private void UpdateOrderButtonVisibility()
        {
            ViewOrderButton.Visibility = CurrentOrderSession.Items.Count > 0
                ? Visibility.Visible
                : Visibility.Collapsed;
        }


        /// <summary>
        /// Обновляет отображение ФИО, кнопок Вход/Выход и доступа к заказам из настроек приложения.
        /// </summary>
        public void UpdateUserInterfaceState()
        {
            string fullName = Properties.Settings.Default.CurrentUserFullName;
            string role = Properties.Settings.Default.CurrentUserRole;

            if (!string.IsNullOrEmpty(fullName))
            {
                UserFullNameTextBlock.Text = $"{fullName} ({role})";
                AuthButton.Content = "Выйти";
                ManageOrdersButton.Visibility = (role == "Администратор" || role == "Менеджер")
                    ? Visibility.Visible
                    : Visibility.Collapsed;
            }
            else
            {
                UserFullNameTextBlock.Text = "Гость";
                AuthButton.Content = "Войти";
                ManageOrdersButton.Visibility = Visibility.Collapsed;
            }
        }

        private void AuthButton_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(Properties.Settings.Default.CurrentUserFullName))
            {
                // Выход из учетной записи
                Properties.Settings.Default.CurrentUserId = 0;
                Properties.Settings.Default.CurrentUserFullName = string.Empty;
                Properties.Settings.Default.CurrentUserRole = string.Empty;
                Properties.Settings.Default.Save();
                UpdateUserInterfaceState();
            }
            else
            {
                var loginWindow = new LoginWindow { Owner = this };
                if (loginWindow.ShowDialog() == true)
                {
                    UpdateUserInterfaceState();
                }
            }
        }

        private void ViewOrderButton_Click(object sender, RoutedEventArgs e)
        {
            var orderWindow = new OrderWindow { Owner = this };
            orderWindow.ShowDialog();
            UpdateOrderButtonVisibility();
        }

        private void ManageOrdersButton_Click(object sender, RoutedEventArgs e)
        {
            var manageWindow = new ManageOrdersWindow { Owner = this };
            manageWindow.ShowDialog();
        }
    }
}
