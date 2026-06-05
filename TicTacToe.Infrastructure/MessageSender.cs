using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using TicTacToe.Shared;

namespace TicTacToe.Infrastructure
{
    public class MessageSender
    {
        public static async Task SendAsync(NetworkStream stream, Message message)
        {
            string json = JsonSerializer.Serialize<Message>(message);
            byte[] requestData = Encoding.UTF8.GetBytes(json);

            if (!stream.CanWrite) return;
            await stream.WriteAsync(requestData);

            Console.WriteLine($"Message sent: {message.Type}");
        }
    }
}