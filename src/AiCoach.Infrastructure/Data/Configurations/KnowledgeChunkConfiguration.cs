using AiCoach.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pgvector;

namespace AiCoach.Infrastructure.Data.Configurations;

public class KnowledgeChunkConfiguration : IEntityTypeConfiguration<KnowledgeChunk>
{
    public void Configure(EntityTypeBuilder<KnowledgeChunk> builder)
    {
        builder.HasKey(k => k.Id);
        builder.Property(k => k.Id).ValueGeneratedOnAdd();
        builder.Property(k => k.SourceDoc).HasMaxLength(512);

        builder.Property(k => k.Embedding)
            .HasColumnType("vector(1536)")
            .HasConversion(
                v => new Vector(v),
                v => v.ToArray());

        builder.HasIndex(k => k.Embedding)
            .HasMethod("hnsw")
            .HasOperators("vector_cosine_ops")
            .HasAnnotation("Relational:Name", "ix_knowledge_chunks_embedding_hnsw");
    }
}
