namespace HolisticRanching.DTOs;

public class CreateBirthRequest
{
    public string SeasonId { get; set; } = string.Empty;
    public string MotherId { get; set; } = string.Empty;
    public string? FatherId { get; set; }
    public DateTime BirthDate { get; set; }
    public int NumberOfOffspring { get; set; }
    public List<OffspringRequest> Offspring { get; set; } = new();
}

public class OffspringRequest
{
    public string? TagNumber { get; set; }
    public string Sex { get; set; } = "unknown";
    public string? Color { get; set; }
    public string StatusAtBirth { get; set; } = "alive";
}

public class BirthResponse
{
    public Models.Birth Birth { get; set; } = new();
    public List<OffspringResult> Offspring { get; set; } = new();
}

public class OffspringResult
{
    public Models.Animal Animal { get; set; } = new();
    public string StatusAtBirth { get; set; } = "alive";
}
