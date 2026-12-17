using BookTerminal.Desktop.Services;
using System.Windows;

namespace BookTerminal.Desktop.Windows
{
    /// <summary>
    /// Окно входа пользователя по логину и паролю.
    /// </summary>
    public partial class LoginWindow : Window
    {
        private readonly ApiService _apiService = new();

        public LoginWindow()
        {
            InitializeComponent();
        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var user = await _apiService.LoginAsync(login, password);
            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль. Проверьте правильность ввода.",
                    "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Properties.Settings.Default.CurrentUserId = user.UserId;
            Properties.Settings.Default.CurrentUserFullName = user.FullName;
            Properties.Settings.Default.CurrentUserRole = user.RoleName;
            Properties.Settings.Default.Save();

            DialogResult = true;
            Close();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e) => Close();
    }
}
