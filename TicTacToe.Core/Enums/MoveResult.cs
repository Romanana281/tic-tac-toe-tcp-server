namespace TicTacToe.Core.Enums
{
    public enum MoveResult
    {
        Success,
        NotYourTurn,
        OutOfBounds,
        CellOccupied,
        Win,
        Draw,
        GameNotStarted
    }
}