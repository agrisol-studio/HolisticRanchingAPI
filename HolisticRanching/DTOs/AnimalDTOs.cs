namespace HolisticRanching.DTOs;

public class CreateAnimalRequest
{
    public string TagNumber { get; set; } = string.Empty;
    public string Sex { get; set; } = "unknown";
    public DateTime? BirthDate { get; set; }
    public int? ApproximateAgeMonths { get; set; }
    public string? Color { get; set; }
    public string? BreedMix { get; set; }
    public string Status { get; set; } = "alive";
    public string? OwnerId { get; set; }
    public string? SourceOwnerId { get; set; }
    public DateTime? PurchaseDate { get; set; }
    public string? PurchaseNotes { get; set; }
}

public class UpdateAnimalRequest
{
    public string? TagNumber { get; set; }
    public DateTime? BirthDate { get; set; }
    public string? MatingSeasonId { get; set; }
    public string? Sex { get; set; }
    public string? MotherId { get; set; }
    public string? FatherId { get; set; }
    public string? OwnerId { get; set; }
    public string? Color { get; set; }
    public string? BreedMix { get; set; }
    public string? Status { get; set; }
    public DateTime? TerminationDate { get; set; }
    public string? PhotoUrl { get; set; }
    public bool? SlaughterReady { get; set; }
    public DateTime? SlaughterDate { get; set; }
    public double? LiveWeightKg { get; set; }
    public string? Grade { get; set; }
    public double? CarcassWeightKg { get; set; }
    public bool? WeaningReady { get; set; }
    public DateTime? WeaningDate { get; set; }
}

public class AnimalsListResponse
{
    public List<Models.Animal> Items { get; set; } = new();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int Total { get; set; }
}
