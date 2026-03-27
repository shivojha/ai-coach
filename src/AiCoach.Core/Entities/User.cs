namespace AiCoach.Core.Entities;

public class User
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? TargetRole { get; set; }
    public string? TargetCompany { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    public ICollection<Session> Sessions { get; set; } = [];
    public ICollection<Usage> Usages { get; set; } = [];
    public ICollection<AuditLog> AuditLogs { get; set; } = [];
}
