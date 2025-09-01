namespace Chatting.Models;

public class UserConnection
{
    public Guid Id { get; set; }
    public string ConnectionId { get; set; }
    public string UserName { get; set; }
    public DateTime ConnectedAt { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; }
}
