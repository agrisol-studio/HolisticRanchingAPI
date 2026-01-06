namespace HolisticRanching.Models;

public class AnimalInSeason
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string SeasonId { get; set; } = string.Empty;
    public string AnimalId { get; set; } = string.Empty;
    public string Role { get; set; } = "cow";
    public string ReproductiveStatus { get; set; } = "pending";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
