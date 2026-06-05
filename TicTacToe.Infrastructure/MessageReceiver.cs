using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using TicTacToe.Shared;

namespace TicTacToe.Infrastructure
{
    public class MessageReceiver
    {
        public static async Task<Message?> ReadAsync(NetworkStream stream)
        {
            byte[] data = new byte[1024];
            int bytes = await stream.ReadAsync(data);

            if (bytes == 0) return null;

            string message = Encoding.UTF8.GetString(data, 0, bytes);

            Message? restoredMessage = JsonSerializer.Deserialize<Message>(message);

            Console.WriteLine($"Message received: {restoredMessage?.Type}");
            return restoredMessage;
        }
    }
}