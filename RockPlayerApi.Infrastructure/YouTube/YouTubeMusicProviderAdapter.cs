using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RockPlayerApi.Domain.Common;
using RockPlayerApi.Domain.Playback;
using RockPlayerApi.Domain.Recommendations;
using RockPlayerApi.Infrastructure.YouTube.Dtos;

namespace RockPlayerApi.Infrastructure.YouTube;

public sealed class YouTubeMusicProviderAdapter(
    HttpClient httpClient,
    IOptions<YouTubeOptions> options,
    ILogger<YouTubeMusicProviderAdapter> logger) : IMusicProviderAdapter
{
    private static readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    public async Task<Result<PlaybackSource>> FindAsync(NextSong song)
    {
        var query = Uri.EscapeDataString($"{song.Band} {song.Title}");
        var response = await httpClient.GetAsync(
            $"search?part=snippet&type=video&maxResults=1&q={query}&key={options.Value.ApiKey}");

        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync();

            logger.LogWarning("YouTube search failed ({StatusCode}): {Body}", (int)response.StatusCode, errorBody);

            return Result<PlaybackSource>.Unavailable("Could not reach the music provider right now.");
        }

        var searchResponse = await response.Content.ReadFromJsonAsync<YouTubeSearchResponse>(_jsonOptions);
        var item = searchResponse?.Items.FirstOrDefault();

        if (item is null)
            return Result<PlaybackSource>.NotFound($"No YouTube video found for '{song.Band} - {song.Title}'.");

        var playbackSource = new PlaybackSource(
            song.SongId,
            song.Band,
            song.Title,
            PlaybackKind.Video,
            $"https://www.youtube.com/embed/{item.Id.VideoId}",
            item.Snippet.Thumbnails.High.Url);

        return Result<PlaybackSource>.Success(playbackSource);
    }
}
