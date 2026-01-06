namespace HolisticRanching.Models;

public class Birth
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string SeasonId { get; set; } = string.Empty;
    public string MotherId { get; set; } = string.Empty;
    public string? FatherId { get; set; }
    public DateTime BirthDate { get; set; }
    public int NumberOfOffspring { get; set; }
    public List<Offspring> Offspring { get; set; } = new();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public class Offspring
{
    public string AnimalId { get; set; } = string.Empty;
    public string TagNumber { get; set; } = string.Empty;
    public string Sex { get; set; } = "unknown";
    public string? Color { get; set; }
    public string StatusAtBirth { get; set; } = "alive";
    public double? CarcassWeightKg { get; set; }
}
