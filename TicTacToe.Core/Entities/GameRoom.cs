using TicTacToe.Core.Enums;

namespace TicTacToe.Core.Entities
{
    public class GameRoom
    {
        public Guid Id { get; } = Guid.NewGuid();

        public required Player Player1 { get; set; }

        public required Player Player2 { get; set; }

        public required Board Board { get; set; }

        public Player? CurrentPlayer { get; set; }

        public GameStatus Status { get; set; }
    }
}