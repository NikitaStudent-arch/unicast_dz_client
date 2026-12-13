using System.Net.Sockets;
using System.Text;

namespace unicast_dz_client
{
    public class TcpClientApp
    {
        TcpClient _client;
        string? _server_ip { get; set; }
        int _port { get; set; }
        public TcpClientApp(string? server_ip, int port)
        {
            _server_ip = server_ip;
            _port = port;
            _client = new TcpClient();
        }

        public void ConnectServer()
        {
            Console.WriteLine($"Connecting to server {_server_ip}:{_port}");
            _client.Connect(_server_ip, _port);
            Console.WriteLine($"Connected to server {_server_ip}:{_port}\n");
            while (true)
            {
                NetworkStream stream = _client.GetStream();

                while(true)
                {
                    byte[] buffer = new byte[4096];
                    int buffer_read = stream.Read(buffer, 0, buffer.Length);
                    string message_server = Encoding.UTF8.GetString(buffer);
                    Console.WriteLine($"Server: {message_server}");

                    Console.Write("Client: ");
                    string message = Console.ReadLine();
                    byte[] message_buffer = Encoding.UTF8.GetBytes(message);
                    stream.Write(message_buffer, 0, message_buffer.Length);
                }
            }
        }

        public void Close()
        {
            _client.Close();
        }

        public class Program
        {
            static void Main(string[] args)
            {
                TcpClientApp tcpClient = new TcpClientApp("127.0.0.1", 8888);
                tcpClient.ConnectServer();
            }
        }
    }
}