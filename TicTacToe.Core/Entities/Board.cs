using TicTacToe.Core.Enums;

namespace TicTacToe.Core.Entities
{
    public class Board
    {
        public required CellType[,] Cells { get; set; }
    }
}