using TicTacToe.Core.Enums;

namespace TicTacToe.Core.Events
{
    public class MoveMadeEvent
    {
        public Guid GameId { get; set; }

        public Guid PlayerID { get; set; }

        public int Row { get; set; }

        public int Column { get; set; }

        public CellType Symbol { get; set; }
    }
}