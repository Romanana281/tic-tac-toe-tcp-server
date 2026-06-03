using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToe.Infrastructure
{
    public class TcpServer
    {
        private readonly Socket _serverSocket;
        private bool _isRunning = false;
        private readonly ConnectionManager _connectionManager;

        public TcpServer()
        {
            _serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            _connectionManager = new ConnectionManager();
        }

        public async Task Start()
        {
            IPEndPoint endPoint = new IPEndPoint(IPAddress.Any, 8080);

            _serverSocket.Bind(endPoint);
            _serverSocket.Listen();

            _isRunning = true;
            Console.WriteLine("Server started...");

            await AcceptClients();
        }

        public async Task Stop()
        {
            _isRunning = false;
            Console.WriteLine("Stopping server...");

            _serverSocket.Close();

            _connectionManager.RemoveAll(connection =>
            {
                try
                {
                    connection.Stream.Close();
                    connection.Socket.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error closing client: {ex.Message}");
                }
            });
        }

        private async Task AcceptClients()
        {
            while (_isRunning)
            {
                try
                {
                    Socket socket = await _serverSocket.AcceptAsync();

                    TcpConnection connection = new(socket);

                    _connectionManager.Add(connection);

                    Console.WriteLine($"A new client has joined! ID: {connection.Id} | {socket.RemoteEndPoint}");

                    _ = HandleClient(connection);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Accept error: {ex.Message}");
                    await Task.Delay(100);
                }
            }
        }

        private async Task HandleClient(TcpConnection client)
        {
            try
            {
                var stream = client.Stream;
                var buffer = new byte[1024];

                while (_isRunning)
                {
                    int bytesRead = await stream.ReadAsync(buffer);

                    if (bytesRead == 0)
                    {
                        Console.WriteLine($"Client {client.Id} disconnected");
                        break;
                    }

                    string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Client error: {ex.Message}");
            }
            finally
            {
                _connectionManager.Remove(client);
            }
        }
    }
}