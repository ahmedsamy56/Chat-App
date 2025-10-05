namespace ChatApp.Domain.Helpers
{
    public class UnreadCountResult
    {
        public string SenderId { get; set; } = string.Empty;
        public int Count { get; set; }
    }
}
