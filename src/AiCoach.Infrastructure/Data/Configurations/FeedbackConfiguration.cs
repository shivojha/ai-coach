using AiCoach.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AiCoach.Infrastructure.Data.Configurations;

public class FeedbackConfiguration : IEntityTypeConfiguration<Feedback>
{
    public void Configure(EntityTypeBuilder<Feedback> builder)
    {
        builder.HasKey(f => f.Id);
        builder.Property(f => f.Id).ValueGeneratedOnAdd();

        builder.Property(f => f.FillerWords).HasColumnType("jsonb");
        builder.Property(f => f.Suggestions).HasColumnType("jsonb");

        builder.HasOne(f => f.Session)
            .WithOne(s => s.Feedback)
            .HasForeignKey<Feedback>(f => f.SessionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
