using TicTacToe.Core.Entities;
using TicTacToe.Core.Enums;
using TicTacToe.Core.Events;

namespace TicTacToe.Core.Services
{
    public class GameRoomService
    {
        public event EventHandler<PlayerJoinedEvent>? PlayerJoined;

        public GameRoom CreateRoom(Player player)
        {
            GameRoom room = new GameRoom
            {
                Player1 = player,
                Board = new Board { Cells = new CellType[3, 3] },
                Status = GameStatus.WaitingForPlayers
            };

            return room;
        }

        // public GameRoom? JoinRoom(Guid roomId, Player player)
        // {
        // db _rooms
        // if (!_rooms.TryGetValue(roomId, out GameRoom? room))
        // {
        //     return null;
        // }

        // if (room.Player2 != null)
        // {
        //     return null;
        // }

        // room.Player2 = player;

        // return room;

        // }

        // public bool RemoveRoom(Guid roomId)
        // {
        //     return _rooms.Remove(roomId);
        // }

        // public GameRoom? GetRoom(Guid roomId)
        // {
        //     _rooms.TryGetValue(roomId, out GameRoom? room);

        //     return room;
        // }

        // public GameRoom? GetWaitingRoom()
        // {
        //     return _rooms.Values.FirstOrDefault(room => room.Player2 == null);
        // }
    }
}