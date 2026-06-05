using TicTacToe.Client.Networking;

namespace TicTacToe.Client
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            TcpGameClient tcpGameClient = new TcpGameClient();
            await tcpGameClient.Connect();

            Console.ReadLine();
        }
    }
}
