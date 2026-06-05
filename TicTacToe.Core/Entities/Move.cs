namespace TicTacToe.Core.Entities
{
    public class Move
    {
        public Guid PlayerID { get; set; }

        public int Row { get; set; }

        public int Column { get; set; }
    }
}