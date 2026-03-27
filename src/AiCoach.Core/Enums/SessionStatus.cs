namespace AiCoach.Core.Enums;

public enum SessionStatus
{
    Pending,
    Transcribing,
    Embedding,
    Ready,
    Failed
}

public enum CoachingStatus
{
    NotRequested,
    Pending,
    Processing,
    Ready,
    Failed
}
