namespace Chatting.Models;

public class Message
{
    public Guid Id { get; set; }
    public Guid SenederId { get; set; }
    public Guid recipientId { get; set; }
    public DateTime Date { get; set; }
    public string MessageText { get; set; }


}
