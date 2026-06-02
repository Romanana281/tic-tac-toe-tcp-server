namespace TicTacToe.Server
{
    using System.Threading.Tasks;
    using TicTacToe.Infrastructure;

    public class Program
    {

        public static async Task Main(string[] args)
        {
            TcpServer server = new TcpServer();
            await server.Start();
        }
    }
}