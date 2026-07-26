using RockPlayerApi.Domain.Common;

namespace RockPlayerApi.Domain.Recommendations;

public interface IRecommenderClient
{
    Task<Result<Guid>> CreateUserAsync(IEnumerable<string> likedBands);
    Task<Result<NextSong>> GetNextSongAsync(Guid userId);
    Task SubmitFeedbackAsync(Guid userId, Guid songId, bool liked);
    Task<Result<List<string>>> GetBandsAsync();
}
