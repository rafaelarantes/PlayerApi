using Microsoft.AspNetCore.Mvc;
using RockPlayerApi.Application.Dtos;
using RockPlayerApi.Application.Feedback;
using RockPlayerApi.Application.Playback;
using RockPlayerApi.Application.Users;
using RockPlayerApi.Domain.Playback;

namespace RockPlayerApi.Api.Controllers;

[Route("users")]
public sealed class UsersController(
    UserService userService,
    FeedbackService feedbackService,
    PlaybackOrchestrator orchestrator) : ApiControllerBase
{
    [HttpPost]
    public async Task<ActionResult<Guid>> CreateUser(CreateUserRequest request)
    {
        var result = await userService.CreateUserAsync(request);

        return ToActionResult(result);
    }

    [HttpGet("{userId:guid}/next-song")]
    public async Task<ActionResult<PlaybackSource>> GetNextSong(Guid userId)
    {
        var result = await orchestrator.GetNextSongAsync(userId);

        return ToActionResult(result);
    }

    [HttpPost("{userId:guid}/feedback")]
    public async Task<IActionResult> SubmitFeedback(Guid userId, FeedbackRequest request)
    {
        await feedbackService.SubmitFeedbackAsync(userId, request);

        return NoContent();
    }
}
