using Spectre.Console;
using System.Net;
using System.Net.Sockets;
using System.Text;

int port = 10000;
//IPAddress multiCastAddress = IPAddress.Parse("235.5.5.11");
IPAddress broadcastAddress = IPAddress.Broadcast;

string name = AnsiConsole.Ask<string>("[green]Input name:[/]");

Task.Run(ReceiveMessageAsync);
await SendMessageAsync();

async Task SendMessageAsync()
{
    using UdpClient sender = new UdpClient(0);
    sender.EnableBroadcast = true;

    while(true)
    {
        string message = AnsiConsole.Ask<string>("[darkorange]Input message:[/]");

        if (String.IsNullOrEmpty(message.Trim()))
            break;

        message = $"[blue]{name}: [/] [yellow]{message}[/]";
        byte[] buffer = Encoding.UTF8.GetBytes(message);

        await sender.SendAsync(
            buffer,
            new IPEndPoint(broadcastAddress, port));
    }
}

async Task ReceiveMessageAsync()
{
    using UdpClient receiver = new UdpClient(port);
    receiver.EnableBroadcast = true;

    //receiver.JoinMulticastGroup(multiCastAddress);
    //receiver.MulticastLoopback = false;

    while(true)
    {
        var result = await receiver.ReceiveAsync();
        string message = Encoding.UTF8.GetString(result.Buffer);

        PrintMessage(message);
    }
}

void PrintMessage(string message)
{
    if (OperatingSystem.IsWindows())
    {
        var position = Console.GetCursorPosition();
        int row = position.Top;
        int column = position.Left;

        Console.MoveBufferArea(0, row, column, 1, 0, row + 1);
        Console.SetCursorPosition(0, row);
        AnsiConsole.MarkupLine(message);

        Console.SetCursorPosition(column, row + 1);
    }
    else
        Console.WriteLine(message);
}