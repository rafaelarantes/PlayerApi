using RockPlayerApi.Domain.Common;
using RockPlayerApi.Domain.Recommendations;

namespace RockPlayerApi.Tests.Fakes;

public sealed class FakeRecommenderClient : IRecommenderClient
{
    public Result<Guid> CreateUserResult { get; set; } = Result<Guid>.Success(Guid.NewGuid());
    public Result<NextSong> NextSongResult { get; set; } = Result<NextSong>.NotFound("No song configured.");
    public Result<List<string>> BandsResult { get; set; } = Result<List<string>>.Success([]);
    public List<(Guid UserId, Guid SongId, bool Liked)> SubmittedFeedback { get; } = [];

    public Task<Result<Guid>> CreateUserAsync(IEnumerable<string> likedBands) => Task.FromResult(CreateUserResult);

    public Task<Result<NextSong>> GetNextSongAsync(Guid userId) => Task.FromResult(NextSongResult);

    public Task SubmitFeedbackAsync(Guid userId, Guid songId, bool liked)
    {
        SubmittedFeedback.Add((userId, songId, liked));

        return Task.CompletedTask;
    }

    public Task<Result<List<string>>> GetBandsAsync() => Task.FromResult(BandsResult);
}
