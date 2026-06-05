namespace TicTacToe.Core.Events
{
    public class TurnChangedEvent
    {
        public Guid CurrentPlayerId { get; set; }
    }
}