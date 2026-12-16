using Microsoft.Extensions.DependencyInjection;
using Microsoft.Win32;
using System.IO;
using System.Security.Cryptography;
using System.Windows;
using Task3.Options;
using Task3.Services;

namespace Task3.Views
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly RoleService _roleService;
        private readonly UserService _userService;
        private readonly KeyService _keyService;
        private byte[] _privateKey = new byte[256];
        public MainWindow(
            UserService userService,
            RoleService roleService,
            KeyService keyService)
        {
            InitializeComponent();
            _userService = userService;
            _roleService = roleService;
            _keyService = keyService;
        }

        private async void authorizationButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var login = loginTextBox.Text.Trim();

                if (String.IsNullOrWhiteSpace(login))
                {
                    MessageBox.Show("Логин пуст", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (_privateKey is null)
                {
                    MessageBox.Show("Не удалось получить приватный ключ!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var token = _userService.GetToken(login);
                var publicKey = await _userService.GetPublicKeyByUserLogin(login);
                var signature = _keyService.GetSignature(_privateKey, token);

                var isValid = _keyService.IsValid(signature, publicKey, token);

                if (!isValid)
                {
                    MessageBox.Show("Разные ключи!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var user = await _userService.GetUserDataAsync(login);

                if (user is null)
                {
                    MessageBox.Show("Пользователь не найден!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                MessageBox.Show("Вы авторизировались!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                RightsTestWindow rightsTestWindow = new(user);
                rightsTestWindow.ShowDialog();
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show("Приватный ключ не найден. Зарегистрируйтесь заново.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void privateKeyButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new()
            {
                DefaultDirectory = DirectoryOptions.DirectoryPath,
                Title = "Выбор приватного ключа",
                Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*"
            };
            openFileDialog.ShowDialog();

            string privateKeyFilePath = openFileDialog.FileName;

            if (!String.IsNullOrWhiteSpace(privateKeyFilePath))
                _privateKey = File.ReadAllBytes(privateKeyFilePath);
        }

        private void registrationButton_Click(object sender, RoutedEventArgs e)
        {
            RegistrationWindow registrationWindow = new(_userService, _roleService, _keyService);
            registrationWindow.Show();
            this.Close();
        }
    }
}