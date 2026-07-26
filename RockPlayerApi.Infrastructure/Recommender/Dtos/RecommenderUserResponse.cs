namespace RockPlayerApi.Infrastructure.Recommender.Dtos;

internal sealed record RecommenderUserResponse(Guid Id, List<string> LikedBands);
