using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using TicTacToe.Shared;
using TicTacToe.Shared.Enums;

namespace TicTacToe.Client.Networking
{
    public class TcpGameClient
    {
        private readonly Socket _clientSocket;
        private NetworkStream? _stream;
        private bool _isRunning;

        public TcpGameClient()
        {
            _clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        }

        internal async Task Connect()
        {
            try
            {
                await _clientSocket.ConnectAsync("127.0.0.1", 8080);

                _isRunning = true;
                _stream = new(_clientSocket);
                Console.WriteLine($"Connection to {_clientSocket.RemoteEndPoint} established");

                await Send();
                _ = StartListening();
            }
            catch (SocketException)
            {
                Console.WriteLine($"Failed to establish connection to {_clientSocket.RemoteEndPoint}");
            }
        }

        internal void Disconnect()
        {
            _isRunning = false;
            _clientSocket.Close();
            _stream?.Close();
        }

        private async Task StartListening()
        {
            byte[] data = new byte[1024];

            while (_isRunning && _stream != null)
            {
                try
                {
                    int bytes = await _stream.ReadAsync(data);

                    string message = Encoding.UTF8.GetString(data, 0, bytes);

                    Console.WriteLine(message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Listening error: {ex.Message}");
                }
            }
        }

        private async Task Send()
        {

            string json = JsonSerializer.Serialize(new Message
            {
                Type = MessageType.Error,
                Payload = "test"
            });

            byte[] message = Encoding.UTF8.GetBytes(json);

            await _stream.WriteAsync(message);
        }
    }
}