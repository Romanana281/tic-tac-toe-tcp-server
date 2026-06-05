using TicTacToe.Core.Enums;

namespace TicTacToe.Shared.Responses
{
    public class GameStateResponse
    {
        public Guid CurrentPlayerId { get; set; }

        public GameStatus Status { get; set; }

        public required CellType[,] Board { get; set; }
    }
}