using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using RockPlayerApi.Domain.Common;
using RockPlayerApi.Domain.Recommendations;
using RockPlayerApi.Infrastructure.Recommender.Dtos;

namespace RockPlayerApi.Infrastructure.Recommender;

public sealed class RecommenderClient(HttpClient httpClient) : IRecommenderClient
{
    private static readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    public async Task<Result<Guid>> CreateUserAsync(IEnumerable<string> likedBands)
    {
        var response = await httpClient.PostAsJsonAsync("users", new CreateRecommenderUserRequest([.. likedBands]));

        if (!response.IsSuccessStatusCode)
            return Result<Guid>.Invalid($"RockRecommender rejected the new user ({(int)response.StatusCode}).");

        var user = await response.Content.ReadFromJsonAsync<RecommenderUserResponse>(_jsonOptions);

        return Result<Guid>.Success(user!.Id);
    }

    public async Task<Result<NextSong>> GetNextSongAsync(Guid userId)
    {
        var response = await httpClient.GetAsync($"users/{userId}/next-song");

        if (response.StatusCode == HttpStatusCode.NotFound)
            return Result<NextSong>.NotFound($"User '{userId}' was not found in RockRecommender.");

        if (!response.IsSuccessStatusCode)
            return Result<NextSong>.Unavailable($"RockRecommender could not pick a song ({(int)response.StatusCode}).");

        var song = await response.Content.ReadFromJsonAsync<RecommenderSongResponse>(_jsonOptions);

        return Result<NextSong>.Success(new NextSong(song!.Id, song.Band, song.Title, song.Genre));
    }

    public async Task SubmitFeedbackAsync(Guid userId, Guid songId, bool liked) =>
        await httpClient.PostAsJsonAsync($"users/{userId}/feedback", new SubmitRecommenderFeedbackRequest(songId, liked));

    public async Task<Result<List<string>>> GetBandsAsync()
    {
        var response = await httpClient.GetAsync("bands");

        if (!response.IsSuccessStatusCode)
            return Result<List<string>>.Unavailable($"RockRecommender could not list the bands ({(int)response.StatusCode}).");

        var bands = await response.Content.ReadFromJsonAsync<List<string>>(_jsonOptions);

        return Result<List<string>>.Success(bands!);
    }
}
