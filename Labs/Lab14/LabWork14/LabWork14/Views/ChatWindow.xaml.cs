using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace LabWork14.Views
{
    /// <summary>
    /// Логика взаимодействия для ChatWindow.xaml
    /// </summary>
    public partial class ChatWindow : Window
    {
        private string _login;
        private TcpClient _client = new();
        public ChatWindow(string login)
        {
            InitializeComponent();
            _login = login;
            GetConnectAsync();
        }

        public async void GetConnectAsync()
           => await _client.ConnectAsync("127.0.0.1", 8888);

        private void SendMessageButton_Click(object sender, RoutedEventArgs e)
        {
            var stream = _client.GetStream();

            byte[] dataToSend = Encoding.UTF8.GetBytes(MessageTextBox.Text);
            stream.WriteAsync(dataToSend, 0, dataToSend.Length);
            stream.FlushAsync();

            var newMessage = new TextBlock()
            {
                Text = MessageTextBox.Text,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(0, 10, 10, 0)
            };

            MessagesPanel.Children.Add(newMessage);
        }
    }
}
