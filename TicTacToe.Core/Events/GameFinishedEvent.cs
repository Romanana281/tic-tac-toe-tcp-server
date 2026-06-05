using TicTacToe.Core.Enums;

namespace TicTacToe.Core.Events
{
    public class GameFinishedEvent
    {
        public Guid GameId { get; set; }

        public Guid WinnerId { get; set; }

        public bool IsDraw { get; set; }
    }
}