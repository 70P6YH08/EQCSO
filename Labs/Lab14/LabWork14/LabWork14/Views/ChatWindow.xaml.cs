using AESAlg;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace LabWork14.Views
{
    /// <summary>
    /// Логика взаимодействия для ChatWindow.xaml
    /// </summary>
    public partial class ChatWindow : Window
    {
        private string _login;
        private TcpClient _client = new();
        private byte[] _key;
        private byte[] _iv;
        public ChatWindow(string login)
        {
            InitializeComponent();
            _login = login;
            var keys = AESEnryptor.GetKeys();
            _key = keys.key;
            _iv = keys.iv;
            GetConnectAsync();
            ReceiveLoopAsync();
        }


        private async void ReceiveLoopAsync()
        {
            var buffer = new byte[8192];
            var stream = _client.GetStream();

            try
            {
                int countReadBytes = 0;
                while (true)
                {
                    countReadBytes = await stream.ReadAsync(_iv, 0, _iv.Length);
                    countReadBytes = await stream.ReadAsync(buffer, 0, buffer.Length);

                    var decryptedData = AESEnryptor.DecryptData(buffer, _key, _iv);

                    AddMessage(decryptedData, false);
                }
            }
            catch
            {

            }
        }

        public async void GetConnectAsync()
           => await _client.ConnectAsync("127.0.0.1", 8888);

        private void SendMessageButton_Click(object sender, RoutedEventArgs e)
        {
            var stream = _client.GetStream();

            byte[] dataToSend = AESEnryptor.EncryptData(MessageTextBox.Text, _key, _iv);

            stream.Write(_iv, 0, _iv.Length);
            stream.Write(dataToSend, 0, dataToSend.Length);

            stream.Flush();

            AddMessage(MessageTextBox.Text, true);
        }


        private void AddMessage(string message, bool isClient)
        {
            Dispatcher.Invoke(() =>
            {
                MessagesPanel.Children.Add(new Border
                {
                    BorderThickness = new Thickness(2),
                    VerticalAlignment = VerticalAlignment.Top,
                    BorderBrush = Brushes.Black,
                    Background = Brushes.Beige,
                    HorizontalAlignment = isClient
                        ? HorizontalAlignment.Right
                        : HorizontalAlignment.Left,
                    MinHeight = 28,
                    MaxWidth = 300,
                    Margin = new Thickness(10, 5, 10, 5),
                    Child = new TextBlock()
                    {
                        FontSize = 18,
                        Text = message,
                        TextWrapping = TextWrapping.Wrap,
                        Margin = new Thickness(5,0,5,0)
                    }
                });
            });
        }
    }
}
