namespace AiCoach.Core.Entities;

public class Usage
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Month { get; set; } = string.Empty; // "2026-03"
    public int TokensUsed { get; set; }
    public int AudioMinutes { get; set; }

    public User User { get; set; } = null!;
}
