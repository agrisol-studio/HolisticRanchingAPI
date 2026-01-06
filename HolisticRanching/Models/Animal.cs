namespace HolisticRanching.Models;

public class Animal
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string TagNumber { get; set; } = string.Empty;
    public DateTime? BirthDate { get; set; }
    public string? MatingSeasonId { get; set; }
    public AnimalAge? Age { get; set; }
    public string Sex { get; set; } = "unknown";
    public string? MotherId { get; set; }
    public string? FatherId { get; set; }
    public string? OwnerId { get; set; }
    public string? Color { get; set; }
    public string? BreedMix { get; set; }
    public string Status { get; set; } = "alive";
    public DateTime? TerminationDate { get; set; }
    public string? PhotoUrl { get; set; }
    public bool SlaughterReady { get; set; }
    public DateTime? SlaughterDate { get; set; }
    public double? LiveWeightKg { get; set; }
    public string? Grade { get; set; }
    public double? CarcassWeightKg { get; set; }
    public bool? WeaningReady { get; set; }
    public DateTime? WeaningDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public class AnimalAge
{
    public int Years { get; set; }
    public int Months { get; set; }
}
