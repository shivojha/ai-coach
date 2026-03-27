namespace AiCoach.Core.Models.Responses;

public record CoachingResult(
    int CommunicationScore,
    int ConfidenceScore,
    int ContentScore,
    Dictionary<string, int> FillerWords,
    string StarAssessment,
    List<string> Suggestions,
    string? ComparisonToPrevious
);
