using RockPlayerApi.Application.Dtos;
using RockPlayerApi.Domain.Recommendations;

namespace RockPlayerApi.Application.Feedback;

public sealed class FeedbackService(IRecommenderClient recommenderClient)
{
    public Task SubmitFeedbackAsync(Guid userId, FeedbackRequest request) =>
        recommenderClient.SubmitFeedbackAsync(userId, request.SongId, request.Liked);
}
