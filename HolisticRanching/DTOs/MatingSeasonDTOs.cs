namespace HolisticRanching.DTOs;

public class CreateMatingSeasonRequest
{
    public string Name { get; set; } = string.Empty;
    public int Year { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? Location { get; set; }
}

public class UpdateMatingSeasonRequest
{
    public string? Name { get; set; }
    public int? Year { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? Location { get; set; }
}

public class AddAnimalToSeasonRequest
{
    public string AnimalId { get; set; } = string.Empty;
    public string Role { get; set; } = "cow";
    public string ReproductiveStatus { get; set; } = "pending";
}

public class UpdateAnimalInSeasonRequest
{
    public string? Role { get; set; }
    public string? ReproductiveStatus { get; set; }
}
