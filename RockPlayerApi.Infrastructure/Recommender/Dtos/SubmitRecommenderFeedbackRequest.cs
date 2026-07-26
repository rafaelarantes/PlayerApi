namespace RockPlayerApi.Infrastructure.Recommender.Dtos;

internal sealed record SubmitRecommenderFeedbackRequest(Guid SongId, bool Liked);
