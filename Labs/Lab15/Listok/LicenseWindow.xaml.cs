using LabWork15;
using System;
using System.Linq;
using System.Management;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;

namespace Listok
{
    /// <summary>
    /// Логика взаимодействия для LicenseWindow.xaml
    /// </summary>
    public partial class LicenseWindow : Window
    {
        public LicenseWindow()
        {
            InitializeComponent();
        }

        private async void ActivateButton_Click(object sender, RoutedEventArgs e)
        {
            using var client = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7125/")
            };

            var key = LicenseKeyTextBox.Text;

            try
            {
                var existingKey = await client.GetAsync($"keys/{key}");

                if (existingKey.IsSuccessStatusCode)
                {
                    var okayKEY = await existingKey.Content.ReadFromJsonAsync<KeyModel>();

                    if (okayKEY is null)
                        throw new ArgumentException();

                    var searcher = new ManagementObjectSearcher("SELECT SerialNumber FROM Win32_BaseBoard");
                    var managementObject = searcher.Get()
                        .Cast<ManagementObject>()
                        .FirstOrDefault();

                    if(managementObject is null)
                        throw new ArgumentException();

                    var hardwareId = managementObject["SerialNumber"].ToString();


                    HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, $"keys/{okayKEY.KeyId}/{hardwareId}");
                    var availabilityKey = await client.SendAsync(request);

                    if (availabilityKey.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Ключ успешно активирован", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        return;
                    }

                    MessageBox.Show("Ключ уже был активирован", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;

                }
                else
                {
                    MessageBox.Show("Ключ активации не найден", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка запроса: {ex.Message}");
            }
        }
    }
}
