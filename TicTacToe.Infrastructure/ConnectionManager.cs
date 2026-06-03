namespace TicTacToe.Infrastructure
{
    public class ConnectionManager
    {
        private readonly Dictionary<Guid, TcpConnection> Connections = [];

        internal void Add(TcpConnection connection)
        {
            Connections.TryAdd(connection.Id, connection);
        }

        internal void Remove(TcpConnection connection)
        {
            if (Connections.ContainsKey(connection.Id))
            {
                Connections.Remove(connection.Id);
            }
        }

        internal void RemoveAll(Action<TcpConnection> onRemove)
        {
            foreach (var connection in Connections.Values)
            {
                onRemove(connection);
            }

            Connections.Clear();
        }
    }
}