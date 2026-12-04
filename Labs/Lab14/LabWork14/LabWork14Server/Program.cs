using System.Net;
using System.Net.Sockets;
using System.Text;

var tcpListener = new TcpListener(IPAddress.Any, 8888);

try
{
    tcpListener.Start();
    Console.WriteLine("Сервер запущен. Ожидание подключений... ");

    while (true)
    {
        var tcpClient = await tcpListener.AcceptTcpClientAsync();

        await Task.Run(async () => await ProcessClientAsync(tcpClient));
    }
}
finally
{
    tcpListener.Stop();
}
async Task ProcessClientAsync(TcpClient tcpClient)
{
    var stream = tcpClient.GetStream();

    //string? sentence = "";
    //string? message;
    //using (StreamReader streamReader = new StreamReader(stream))
    //{
    //    while ((message = await streamReader.ReadLineAsync()) != null)
    //        sentence += message;

    //    Console.WriteLine(sentence);
    //}

    var buffer = new byte[8192];
    byte[] response = new byte[] { };
    int bytesRead;
    int totalBytesRead = 0;
    while (true)
    {
        while ((bytesRead = await stream.ReadAsync(buffer, totalBytesRead, buffer.Length - totalBytesRead)) > 0)
            response.Append((byte)bytesRead);

        var sentence = Encoding.UTF8.GetString(response.ToArray());

        if (sentence.ToLower() == "end")
            break;

        await stream.WriteAsync(Encoding.UTF8.GetBytes(""));
        response = new byte[] { };
    }
    tcpClient.Close();
}