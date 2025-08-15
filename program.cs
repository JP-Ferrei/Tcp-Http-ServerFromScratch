using System.Net;
using System.Net.Sockets;
using System.Threading.Channels;

TcpListener? host = null;

try
{
    var port = 1234;
    var localAddress = IPAddress.Parse("127.0.0.1");

    host = new TcpListener(localAddress, port);

    host.Start();

    System.Console.WriteLine("host started");
    var socket = host.AcceptSocket();
    Console.Write("Waiting for a connection... ");

    while (true)
    {
        System.Console.WriteLine("start Wait");
        using var client = host.AcceptTcpClient();
        Console.WriteLine($"client connected: {client.Connected}");

        var netStream = client.GetStream();

        var channel = Channel.CreateUnbounded<string>();

        var reader = Read(netStream, channel);
        while (await reader.WaitToReadAsync())
        {
            var str = await reader.ReadAsync();
            Console.WriteLine(str);
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine($"error: {ex.Message}");
    host?.Stop();
}

static ChannelReader<string> Read(Stream stream, Channel<string> channel)
{
    Task.Run(async () =>
    {
        var bytes = new byte[8];
        while (stream.Read(bytes, 0, 8) > 0)
        {
            var str = System.Text.Encoding.UTF8.GetString(bytes);
            await channel.Writer.WriteAsync(str);
        }

        channel.Writer.Complete();
    });

    return channel.Reader;
}
