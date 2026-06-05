using TicTacToe.Core.Entities;
using TicTacToe.Core.Enums;
using TicTacToe.Core.Events;

namespace TicTacToe.Core.Services
{
    public class GameEngine
    {
        public event EventHandler<MoveMadeEvent>? MoveMade;
        public event EventHandler<TurnChangedEvent>? TurnChanged;
        public event EventHandler<GameFinishedEvent>? GameFinished;

        public MoveResult MakeMove(GameRoom room, Move move)
        {

            if (room.Status != GameStatus.InProgress) return MoveResult.GameNotStarted;

            if (room.CurrentPlayer?.Id != move.PlayerID)
            {
                return MoveResult.NotYourTurn;
            }

            MoveResult validationResult = MoveValidator(move, room.Board);

            if (validationResult != MoveResult.Success)
            {
                return validationResult;
            }

            room.Board.Cells[move.Row, move.Column] = room.CurrentPlayer?.Symbol ?? CellType.Empty;
            MoveMade?.Invoke(this, new MoveMadeEvent
            {
                GameId = room.Id,
                PlayerID = move.PlayerID,
                Row = move.Row,
                Column = move.Column,
                Symbol = room.CurrentPlayer?.Symbol ?? CellType.Empty
            });

            bool isWinner = WinChecker(room.Board.Cells);

            if (isWinner)
            {
                room.Status = GameStatus.Draw;
                GameFinished?.Invoke(this, new GameFinishedEvent
                {
                    GameId = room.Id,
                    WinnerId = room.CurrentPlayer?.Id ?? Guid.Empty,
                    IsDraw = false
                });
                return MoveResult.Win;
            }

            bool isDraw = IsDraw(room.Board);

            if (isDraw)
            {
                room.Status = GameStatus.Finished;
                GameFinished?.Invoke(this, new GameFinishedEvent
                {
                    GameId = room.Id,
                    WinnerId = Guid.Empty,
                    IsDraw = true
                });
                return MoveResult.Draw;
            }

            room.CurrentPlayer =
                room.CurrentPlayer?.Id == room.Player1?.Id
                    ? room.Player2
                    : room.Player1;
            TurnChanged?.Invoke(this, new TurnChangedEvent
            {
                CurrentPlayerId = room.CurrentPlayer?.Id ?? Guid.Empty
            });

            return MoveResult.Success;
        }

        private static MoveResult MoveValidator(Move move, Board board)
        {
            if (move.Row < 0 || move.Row >= board.Cells.GetLength(0) ||
                move.Column < 0 || move.Column >= board.Cells.GetLength(1))
            {
                return MoveResult.OutOfBounds;
            }

            if (board.Cells[move.Row, move.Column] != CellType.Empty)
            {
                return MoveResult.CellOccupied;
            }

            return MoveResult.Success;
        }

        private static bool IsDraw(Board board)
        {
            for (int row = 0; row < board.Cells.GetLength(0); row++)
            {
                for (int column = 0; column < board.Cells.GetLength(1); column++)
                {
                    if (board.Cells[row, column] == CellType.Empty)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        private static bool WinChecker(CellType[,] board)
        {
            for (int i = 0; i < 3; i++)
            {
                if (board[i, 0] != CellType.Empty && board[i, 0] == board[i, 1] && board[i, 1] == board[i, 2])
                    return true;
            }

            for (int j = 0; j < 3; j++)
            {
                if (board[0, j] != CellType.Empty && board[0, j] == board[1, j] && board[1, j] == board[2, j])
                    return true;
            }

            if (board[0, 0] != CellType.Empty && board[0, 0] == board[1, 1] && board[1, 1] == board[2, 2])
                return true;

            if (board[0, 2] != CellType.Empty && board[0, 2] == board[1, 1] && board[1, 1] == board[2, 0])
                return true;

            return false;
        }
    }
}