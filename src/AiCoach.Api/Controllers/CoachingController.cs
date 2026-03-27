using System.Security.Claims;
using AiCoach.Core.Enums;
using AiCoach.Core.Interfaces;
using AiCoach.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AiCoach.Api.Controllers;

[ApiController]
[Route("api/v1/sessions/{sessionId:guid}/coaching")]
[Authorize]
public class CoachingController(
    AppDbContext db,
    ICoachingQueue coachingQueue) : ControllerBase
{
    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost]
    public async Task<IActionResult> RequestCoaching(Guid sessionId, CancellationToken ct)
    {
        var session = await db.Sessions
            .FirstOrDefaultAsync(s => s.Id == sessionId && s.UserId == CurrentUserId, ct);

        if (session is null) return NotFound();
        if (session.Status != SessionStatus.Ready)
            return BadRequest(new { error = $"Session is not ready. Current status: {session.Status}" });
        if (session.CoachingStatus == CoachingStatus.Pending || session.CoachingStatus == CoachingStatus.Processing)
            return Conflict(new { error = "Coaching already in progress" });
        if (session.Transcript is null)
            return BadRequest(new { error = "Session has no transcript" });

        session.CoachingStatus = CoachingStatus.Pending;
        await db.SaveChangesAsync(ct);
        await coachingQueue.EnqueueAsync(sessionId, ct);

        return Accepted(new { sessionId, coachingStatus = CoachingStatus.Pending.ToString() });
    }

    [HttpGet]
    public async Task<IActionResult> GetCoaching(Guid sessionId, CancellationToken ct)
    {
        var session = await db.Sessions
            .Include(s => s.Feedback)
            .FirstOrDefaultAsync(s => s.Id == sessionId && s.UserId == CurrentUserId, ct);

        if (session is null) return NotFound();

        if (session.CoachingStatus == CoachingStatus.NotRequested)
            return NotFound(new { error = "Coaching has not been requested for this session" });

        if (session.CoachingStatus is CoachingStatus.Pending or CoachingStatus.Processing)
            return Accepted(new { sessionId, coachingStatus = session.CoachingStatus.ToString() });

        if (session.CoachingStatus == CoachingStatus.Failed)
            return StatusCode(500, new { error = "Coaching analysis failed", session.ErrorMessage });

        var f = session.Feedback!;
        return Ok(new
        {
            f.Id,
            f.SessionId,
            f.CommunicationScore,
            f.ConfidenceScore,
            f.ContentScore,
            f.FillerWords,
            f.StarAssessment,
            f.Suggestions,
            f.ComparisonToPrevious,
            f.CreatedAt,
        });
    }
}
