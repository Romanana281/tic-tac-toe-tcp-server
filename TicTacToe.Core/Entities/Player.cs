using TicTacToe.Core.Enums;

namespace TicTacToe.Core.Entities
{
    public class Player
    {
        public Guid Id { get; } = Guid.NewGuid();

        public string Name { get; set; } = "Unknow";

        public PlayerSymbol? Symbol { get; set; }

        public int Rating { get; set; } = 0;

        public int GamesPlayed { get; set; } = 0;

        public int Wins { get; set; } = 0;

        public DateTime RegTime { get; set; }
    }
}