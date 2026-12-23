using Spectre.Console;
using System.Net;
using System.Net.Sockets;
using System.Text;

string name = AnsiConsole.Ask<string>("[darkorange]Input name:[/]");

int portWrite = AnsiConsole.Ask<int>("[fuchsia]Input port for Write:[/]");
int portRead = AnsiConsole.Ask<int>("[greenyellow]Input port for Read:[/]");


string hostName = Dns.GetHostName();
IPHostEntry hostEntry = Dns.GetHostEntry(hostName);

IPAddress? hostAddress = hostEntry.AddressList
                                 .FirstOrDefault(
                                   ip => ip.AddressFamily == AddressFamily.InterNetwork);

Task.Run(ReadMessageAsync);
await WriteMessageAsync();

async Task WriteMessageAsync()
{
    using UdpClient sender = new UdpClient();

    while(true)
    {
        string message = AnsiConsole.Ask<string>("[skyblue2]Input message[/]");
        if (String.IsNullOrEmpty(message))
            break;

        message = $"[red]{name}: [/] [magenta]{message}[/]";
        byte[] messageBuffer = Encoding.UTF8.GetBytes(message);

        await sender.SendAsync(
            messageBuffer, 
            new IPEndPoint(hostAddress, portWrite));
    }
}

async Task ReadMessageAsync()
{
    using UdpClient receiver = new UdpClient(portRead);
    while(true)
    {
        var result = await receiver.ReceiveAsync();
        var message = Encoding.UTF8.GetString(result.Buffer);

        PrintMessage(message);
    }
}

void PrintMessage(string message)
{
    if(OperatingSystem.IsWindows())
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