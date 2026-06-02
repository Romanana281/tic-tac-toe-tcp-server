namespace TicTacToe.Infrastructure
{
    public class ConnectionManager
    {
        private Dictionary<Guid, TcpConnection> connections = [];

        internal void Add(TcpConnection connection)
        {
            connections.TryAdd(connection.Id, connection);
        }

        internal void Remove(TcpConnection connection)
        {
            if (connections.ContainsKey(connection.Id))
            {
                connections.Remove(connection.Id);
            }
        }
    }
}