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
    int countReadBytes;
    int totalCountReadBytes = 0;
    byte[] array = Array.Empty<byte>();
    while (true)
    {
        while ((countReadBytes = await stream.ReadAsync(buffer, totalCountReadBytes, buffer.Length - totalCountReadBytes)) != '\n')
        {
            totalCountReadBytes += countReadBytes;
            array.Append((byte)countReadBytes);
        }

        var sentence = Encoding.UTF8.GetString(array);

        Console.WriteLine(sentence);

        totalCountReadBytes = 0;
        if (sentence.ToLower() == "end")
            break;

        await stream.WriteAsync(Encoding.UTF8.GetBytes(""));

    }
    tcpClient.Close();
}