namespace TicTacToe.Shared.Responses
{
    public class LoginResponse
    {
        public bool Success { get; set; }

        public Guid PlayerId { get; set; }

        public string Message { get; set; } = string.Empty;
    }
}