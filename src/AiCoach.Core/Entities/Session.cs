using AiCoach.Core.Enums;

namespace AiCoach.Core.Entities;

public class Session
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public SessionStatus Status { get; set; } = SessionStatus.Pending;
    public CoachingStatus CoachingStatus { get; set; } = CoachingStatus.NotRequested;
    public string? AudioUrl { get; set; }
    public string? Transcript { get; set; }
    public string? Role { get; set; }
    public string? Company { get; set; }
    public string? InterviewType { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
    public DateTimeOffset? DeleteScheduledAt { get; set; }

    public User User { get; set; } = null!;
    public ICollection<Chunk> Chunks { get; set; } = [];
    public Feedback? Feedback { get; set; }
}
