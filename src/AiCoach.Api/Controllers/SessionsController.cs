using System.Security.Claims;
using AiCoach.Core.Entities;
using AiCoach.Core.Enums;
using AiCoach.Core.Interfaces;
using AiCoach.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AiCoach.Api.Controllers;

[ApiController]
[Route("api/v1/sessions")]
[Authorize]
public class SessionsController(
    AppDbContext db,
    IStorageService storage,
    IIngestionQueue ingestionQueue) : ControllerBase
{
    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost]
    [RequestSizeLimit(524_288_000)] // 500MB
    public async Task<IActionResult> CreateSession(
        [FromForm] CreateSessionRequest request,
        IFormFile? audioFile,
        CancellationToken ct)
    {
        var session = new Session
        {
            Id = Guid.NewGuid(),
            UserId = CurrentUserId,
            Role = request.Role,
            Company = request.Company,
            InterviewType = request.InterviewType,
            Status = audioFile is not null ? SessionStatus.Pending : SessionStatus.Ready,
            Transcript = request.Transcript,
            CreatedAt = DateTimeOffset.UtcNow
        };

        if (audioFile is not null)
        {
            await using var stream = audioFile.OpenReadStream();
            session.AudioUrl = await storage.UploadAudioAsync(session.Id, stream, audioFile.FileName, ct);
        }

        db.Sessions.Add(session);
        await db.SaveChangesAsync(ct);

        if (audioFile is not null)
            await ingestionQueue.EnqueueAsync(session.Id, ct);

        return audioFile is not null
            ? Accepted(new SessionStatusResponse(session.Id, session.Status.ToString()))
            : Ok(new SessionStatusResponse(session.Id, session.Status.ToString()));
    }

    [HttpGet]
    public async Task<IActionResult> GetSessions(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var sessions = await db.Sessions
            .Where(s => s.UserId == CurrentUserId)
            .OrderByDescending(s => s.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(s => new
            {
                s.Id, s.Status, s.CoachingStatus,
                s.Role, s.Company, s.InterviewType,
                s.CreatedAt, hasFeedback = s.Feedback != null
            })
            .ToListAsync(ct);

        return Ok(sessions);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetSession(Guid id, CancellationToken ct)
    {
        var session = await db.Sessions
            .Include(s => s.Feedback)
            .FirstOrDefaultAsync(s => s.Id == id && s.UserId == CurrentUserId, ct);

        if (session is null) return NotFound();
        return Ok(session);
    }

    [HttpGet("{id:guid}/status")]
    public async Task<IActionResult> GetStatus(Guid id, CancellationToken ct)
    {
        var session = await db.Sessions
            .Where(s => s.Id == id && s.UserId == CurrentUserId)
            .Select(s => new { s.Id, s.Status, s.CoachingStatus, s.ErrorMessage })
            .FirstOrDefaultAsync(ct);

        if (session is null) return NotFound();
        return Ok(session);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> SoftDeleteSession(Guid id, CancellationToken ct)
    {
        var session = await db.Sessions
            .FirstOrDefaultAsync(s => s.Id == id && s.UserId == CurrentUserId, ct);

        if (session is null) return NotFound();

        session.DeletedAt = DateTimeOffset.UtcNow;
        session.DeleteScheduledAt = DateTimeOffset.UtcNow.AddDays(7);
        await db.SaveChangesAsync(ct);

        return NoContent();
    }
}

public record CreateSessionRequest(
    string? Role,
    string? Company,
    string? InterviewType,
    string? Transcript);

public record SessionStatusResponse(Guid SessionId, string Status);
