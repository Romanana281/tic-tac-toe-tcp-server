using System.Net.Sockets;
using TicTacToe.Core.Entities;

namespace TicTacToe.Infrastructure
{
    internal class TcpConnection
    {
        internal Guid Id { get; } = Guid.NewGuid();
        internal Socket Socket { get; }
        internal NetworkStream Stream { get; }
        internal Player? User { get; set; }

        internal TcpConnection(Socket socket)
        {
            this.Socket = socket;
            Stream = new NetworkStream(socket, true);
        }
    }
}