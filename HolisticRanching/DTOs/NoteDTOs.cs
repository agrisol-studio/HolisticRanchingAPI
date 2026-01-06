namespace HolisticRanching.DTOs;

public class CreateNoteRequest
{
    public DateTime? Date { get; set; }
    public string Text { get; set; } = string.Empty;
    public string? TagId { get; set; }
    public List<string> PhotoIds { get; set; } = new();
}

public class UpdateNoteRequest
{
    public DateTime? Date { get; set; }
    public string? Text { get; set; }
    public string? TagId { get; set; }
    public List<string>? PhotoIds { get; set; }
}
