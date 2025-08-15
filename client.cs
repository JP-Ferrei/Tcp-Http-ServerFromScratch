using System.Net;
using System.Net.Sockets;
using System.Text;

TcpClient? client = null;

try
{
    var port = 1234;
    var localAddress = IPAddress.Parse("127.0.0.1");

    client = new TcpClient("localhost", port);

    System.Console.WriteLine("connectando ao servidor");
    //client.Connect("localhost", port);
    System.Console.WriteLine("connected");

    using var netStream = client.GetStream();

    var str =
        "Lorem Ipsum is simply dummy text of the printing and typesetting industry. Lorem Ipsum has been the industry's standard dummy text ever since the 1500s, when an unknown printer took a galley of type and scrambled it to make a type specimen book. It has survived not only five centuries, but also the leap into electronic typesetting, remaining essentially unchanged. It was popularised in the 1960s with the release of Letraset sheets containing Lorem Ipsum passages, and more recently with desktop publishing software like Aldus PageMaker including versions of Lorem Ipsum";

    var bytes = str.Split().Select(Encoding.UTF8.GetBytes);

    System.Console.WriteLine("preparando mensagem");

    foreach (var msg in bytes)
    {
        System.Console.WriteLine("enviando chunk");
        netStream.Write(msg, 0, Math.Min(msg.Length, 20));
    }

    System.Console.WriteLine("mensagem enviada");
}
catch (Exception ex)
{
    Console.WriteLine($"error: {ex.Message}");
    client?.Close();
}
