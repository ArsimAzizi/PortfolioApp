namespace Portfolio.Core.Entities;

public class ContactMessage
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Body { get; set; } = "";
    public DateTime ReceivedUtc { get; set; }
    public DateTime? ReadUtc { get; set; }
    public bool IsArchived { get; set; }

    public DateTime? NotifiedUtc { get; set; }
}
