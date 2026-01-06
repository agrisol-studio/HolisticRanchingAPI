namespace HolisticRanching.Models;

public class Note
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string AnimalId { get; set; } = string.Empty;
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public string Text { get; set; } = string.Empty;
    public List<string> PhotoUrls { get; set; } = new();
    public string? TagId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
