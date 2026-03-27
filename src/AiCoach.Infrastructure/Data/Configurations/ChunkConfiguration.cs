using AiCoach.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pgvector;

namespace AiCoach.Infrastructure.Data.Configurations;

public class ChunkConfiguration : IEntityTypeConfiguration<Chunk>
{
    public void Configure(EntityTypeBuilder<Chunk> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedOnAdd();

        builder.Property(c => c.Embedding)
            .HasColumnType("vector(1536)")
            .HasConversion(
                v => new Vector(v),
                v => v.ToArray());

        builder.HasOne(c => c.Session)
            .WithMany(s => s.Chunks)
            .HasForeignKey(c => c.SessionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(c => c.UserId);
        builder.HasIndex(c => c.SessionId);

        // HNSW index for fast vector similarity search
        builder.HasIndex(c => c.Embedding)
            .HasMethod("hnsw")
            .HasOperators("vector_cosine_ops")
            .HasStorageParameter("m", 16)
            .HasStorageParameter("ef_construction", 64)
            .HasAnnotation("Relational:Name", "ix_chunks_embedding_hnsw");
    }
}
