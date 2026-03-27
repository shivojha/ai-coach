namespace AiCoach.Core.Entities;

public class KnowledgeChunk
{
    public Guid Id { get; set; }
    public string SourceDoc { get; set; } = string.Empty;
    public int ChunkIndex { get; set; }
    public string Content { get; set; } = string.Empty;
    public float[] Embedding { get; set; } = [];
    public DateTimeOffset CreatedAt { get; set; }
}
