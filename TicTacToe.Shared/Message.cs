using TicTacToe.Shared.Enums;

namespace TicTacToe.Shared
{
    public class Message
    {
        public MessageType Type { get; set; }

        public string Payload { get; set; } = string.Empty;
    }
}