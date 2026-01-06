namespace HolisticRanching.DTOs;

public class ApiError
{
    public ErrorDetails Error { get; set; } = new();
}

public class ErrorDetails
{
    public string Code { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public Dictionary<string, List<string>>? Details { get; set; }
}
