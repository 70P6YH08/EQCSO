using System.Windows;
using Task2.Models;

namespace Task2.Views
{
    /// <summary>
    /// Логика взаимодействия для RulesTestWindow.xaml
    /// </summary>
    public partial class RightsTestWindow : Window
    {
        private readonly string _login;
        private readonly string _role;
        public RightsTestWindow(UserDto userDto)
        {
            InitializeComponent();
            _login = userDto.Login;
            _role = userDto.Role;
        }

        private void Rule1Button_Click(object sender, RoutedEventArgs e)
        {
            ShowInfo();
        }

        private void Rule2Button_Click(object sender, RoutedEventArgs e)
        {
            ShowInfo();
        }

        private void Rule3Button_Click(object sender, RoutedEventArgs e)
        {
            if (_role != "User")
                ShowInfo();
            else
                ShowError();
        }

        private void Rule4Button_Click(object sender, RoutedEventArgs e)
        {
            if (_role != "User")
                ShowInfo();
            else
                ShowError();
        }

        private void Rule5Button_Click(object sender, RoutedEventArgs e)
        {
            if (_role == "Admin")
                ShowInfo();
            else
                ShowError();
        }

        private void Rule6Button_Click(object sender, RoutedEventArgs e)
        {
            if (_role == "Admin")
                ShowInfo();
            else
                ShowError();
        }

        private void ShowError()
            => MessageBox.Show("Доступ запрещен", "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);

        private void ShowInfo()
            => MessageBox.Show("Доступ разрешён", "Успех!", MessageBoxButton.OK, MessageBoxImage.Information);

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
