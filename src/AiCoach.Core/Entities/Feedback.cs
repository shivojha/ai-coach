namespace AiCoach.Core.Entities;

public class Feedback
{
    public Guid Id { get; set; }
    public Guid SessionId { get; set; }
    public int CommunicationScore { get; set; }
    public int ConfidenceScore { get; set; }
    public int ContentScore { get; set; }
    public Dictionary<string, int> FillerWords { get; set; } = [];
    public string StarAssessment { get; set; } = string.Empty;
    public List<string> Suggestions { get; set; } = [];
    public string? ComparisonToPrevious { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    public Session Session { get; set; } = null!;
}
