using AESAlg;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;

var tcpListener = new TcpListener(IPAddress.Parse("127.0.0.1"), 8888);

var keys = AESEnryptor.GetKeys();

var key = keys.key;
var iv = keys.iv;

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
    string response = "";

    try
    {

        using (var stream = tcpClient.GetStream())
        {
            while ((countReadBytes = await stream.ReadAsync(buffer, 0, buffer.Length)) > 0)
            {

                response = await ReceiveMessageAsync(stream, iv, buffer);
                Console.WriteLine(response);

                await SendMessageAsync(stream);
            }
        }
    }
    catch { }
    finally
    {
        tcpClient.Close();
    }
}

async Task<string> ReceiveMessageAsync(NetworkStream stream, byte[] iv, byte[] buffer)
{
    int countReadBytes;
    countReadBytes = await stream.ReadAsync(iv, 0, iv.Length);
    countReadBytes = await stream.ReadAsync(buffer, 0, buffer.Length);

    var decryptedData = AESEnryptor.DecryptData(buffer, key, iv);
    return decryptedData;
}

async Task SendMessageAsync(NetworkStream stream)
{
    byte[] dataToSend = AESEnryptor.EncryptData("Обратное сообщение", key, iv);

    await stream.WriteAsync(iv, 0, iv.Length);
    await stream.WriteAsync(dataToSend, 0, dataToSend.Length);
    await stream.FlushAsync();
}