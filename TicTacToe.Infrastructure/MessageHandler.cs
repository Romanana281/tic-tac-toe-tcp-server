using System.Text.Json;
using TicTacToe.Shared;
using TicTacToe.Shared.Enums;
using TicTacToe.Shared.Responses;

namespace TicTacToe.Infrastructure
{
    public class MessageHandler
    {
        public static Message Handle(Message message)
        {
            string json = string.Empty;
            MessageType type;

            switch (message.Type)
            {
                case MessageType.Login:
                    json = JsonSerializer.Serialize(
                        new LoginResponse
                        {

                        }
                    );
                    type = MessageType.Login;
                    break;
                case MessageType.Move:
                    json = JsonSerializer.Serialize(
                        new MoveResponse
                        {

                        }
                    );
                    type = MessageType.Move;
                    break;
                // case MessageType.GameState:
                // json = JsonSerializer.Serialize(
                //     new GameStateResponse
                //     {

                //     }
                // );
                // type = MessageType.GameState;
                // break;
                default:
                    json = JsonSerializer.Serialize(
                        new ErrorResponse
                        {
                            Message = "not found"
                        }
                    );
                    type = MessageType.Error;
                    break;
            }

            return new Message
            {
                Type = type,
                Payload = json
            };
        }
    }
}