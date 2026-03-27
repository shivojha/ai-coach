namespace AiCoach.Core.Entities;

public class Chunk
{
    public Guid Id { get; set; }
    public Guid SessionId { get; set; }
    public Guid UserId { get; set; }
    public int ChunkIndex { get; set; }
    public string Content { get; set; } = string.Empty;
    public float[] Embedding { get; set; } = [];
    public DateTimeOffset CreatedAt { get; set; }

    public Session Session { get; set; } = null!;
}
