using AiCoach.Core.Entities;
using AiCoach.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AiCoach.Infrastructure.Data.Configurations;

public class SessionConfiguration : IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).ValueGeneratedOnAdd();
        builder.Property(s => s.Status).HasConversion<string>();
        builder.Property(s => s.CoachingStatus).HasConversion<string>();
        builder.Property(s => s.Role).HasMaxLength(256);
        builder.Property(s => s.Company).HasMaxLength(256);
        builder.Property(s => s.InterviewType).HasMaxLength(128);

        builder.HasQueryFilter(s => s.DeletedAt == null);

        builder.HasOne(s => s.User)
            .WithMany(u => u.Sessions)
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(s => s.UserId);
        builder.HasIndex(s => s.CreatedAt);
        builder.HasIndex(s => new { s.UserId, s.Status });
    }
}
