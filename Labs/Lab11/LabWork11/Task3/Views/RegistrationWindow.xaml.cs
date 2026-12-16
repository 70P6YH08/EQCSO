using System.IO;
using System.Security.Cryptography;
using System.Windows;
using Task3.Contexts;
using Task3.Models;
using Task3.Options;
using Task3.Services;

namespace Task3.Views
{
    /// <summary>
    /// Логика взаимодействия для RegistrationWindow.xaml
    /// </summary>
    public partial class RegistrationWindow : Window
    {
        private readonly UserService _userService;
        private readonly RoleService _roleService;
        private readonly KeyService _keyService;

        public RegistrationWindow(
            UserService userService,
            RoleService roleService,
            KeyService keyService)
        {
            InitializeComponent();
            _userService = userService;
            _roleService = roleService;
            _keyService = keyService;
            GetRolesAsync();
        }

        private async void GetRolesAsync()
        {
            roleList.ItemsSource = await _roleService.GetRolesAsync();
        }

        private async void registrationButton_Click(object sender, RoutedEventArgs e)
        {
            var login = loginTextBox.Text;
            if (String.IsNullOrWhiteSpace(login))
            {
                MessageBox.Show("Логин пуст", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var selectedRole = roleList.SelectedItem as Role;

            if (selectedRole == null)
            {
                MessageBox.Show("Роль не выбрана", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            int roleId = selectedRole.Id;

            var publicKey = _keyService.RegistrationKeys(login);

            var isSuccess = await _userService.RegistrationUserAsync(login, publicKey.Item1, roleId);

            if (!isSuccess)
            {
                MessageBox.Show("Что-то пошло не так!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            MessageBox.Show("Вы зарегистировались!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

            MainWindow mainWindow = new(_userService, _roleService, _keyService);
            mainWindow.Show();
            this.Close();
        }
    }
}
