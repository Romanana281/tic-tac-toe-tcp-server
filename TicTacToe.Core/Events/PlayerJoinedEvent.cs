namespace TicTacToe.Core.Events
{
    public class PlayerJoinedEvent
    {
        public Guid PlayerId { get; set; }
    }
}