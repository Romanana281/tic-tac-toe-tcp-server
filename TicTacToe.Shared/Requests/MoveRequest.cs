namespace TicTacToe.Shared.Requests
{
    public class MoveRequest
    {
        public Guid PlayerId { get; set; }

        public int Row { get; set; }

        public int Column { get; set; }
    }
}