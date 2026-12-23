using System.Net;
using System.Net.Sockets;
using System.Text;
using Spectre.Console;

string name = AnsiConsole.Ask<string>("Input name:");

int portWrite = AnsiConsole.Ask<int>("Input port for Write:");
int portRead = AnsiConsole.Ask<int>("Input port for Read:");


string hostName = Dns.GetHostName();
IPHostEntry hostEntry = Dns.GetHostEntry(hostName);

IPAddress? hostAddress = hostEntry.AddressList
                                 .FirstOrDefault(
                                   ip => ip.AddressFamily == AddressFamily.InterNetwork);

Task.Run(ReadMessageAsync);
await WriteMessageAsync();
        
async Task WriteMessageAsync()
{
    using Socket senderUdpSocket = new Socket(
                                AddressFamily.InterNetwork,
                                SocketType.Dgram,
                                ProtocolType.Udp);
    while(true)
    {
        string message = AnsiConsole.Ask<string>("Input message:");
        if (String.IsNullOrEmpty(message))
            break;

        message = $"[blue]{name}: [/] {message}";
        byte[] messageBuffer = Encoding.UTF8.GetBytes(message);

        await senderUdpSocket.SendToAsync(
            messageBuffer, 
            new IPEndPoint(hostAddress, portWrite));
    }
}

async Task ReadMessageAsync()
{
    byte[] messageBuffer = new byte[65535];

    using Socket receiverUdpSocket = new Socket(
                                AddressFamily.InterNetwork,
                                SocketType.Dgram,
                                ProtocolType.Udp);

    receiverUdpSocket.Bind(new IPEndPoint(hostAddress, portRead));

    while(true)
    {
        var result = await receiverUdpSocket.ReceiveFromAsync(
            messageBuffer,
            new IPEndPoint(IPAddress.Any, 0));
        string message = Encoding.UTF8.GetString(messageBuffer, 0, result.ReceivedBytes);

        AnsiConsole.MarkupLine(message);
    }


}