using System.Net;
using System.Net.Sockets;
using System.Text;

const string IP = "127.0.0.1";
const int port = 2412;

while (true)
{
    Console.Write("Client: ");
    string message = Console.ReadLine() ?? "";

    using (TcpClient client = new TcpClient(IP, port))
    {
        NetworkStream stream = client.GetStream();
        byte[] byte_message = Encoding.UTF8.GetBytes(message);
        stream.Write(byte_message, 0, byte_message.Length);

        byte[] buffer = new byte[1024];
        int bytes_read = stream.Read(buffer, 0, buffer.Length);
        string message_from_server = Encoding.UTF8.GetString(buffer, 0, bytes_read);
        Console.WriteLine("Server: " + message_from_server);
    }

    if (message == "exit") break;
}