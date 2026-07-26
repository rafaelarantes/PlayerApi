using RockPlayerApi.Domain.Common;
using RockPlayerApi.Domain.Playback;
using RockPlayerApi.Domain.Recommendations;

namespace RockPlayerApi.Application.Playback;

public sealed class PlaybackOrchestrator(
    IRecommenderClient recommenderClient,
    IProviderLookupCache providerLookupCache,
    IMusicProviderAdapter musicProviderAdapter)
{
    public async Task<Result<PlaybackSource>> GetNextSongAsync(Guid userId)
    {
        var nextSongResult = await recommenderClient.GetNextSongAsync(userId);

        if (!nextSongResult.IsSuccess)
            return Result<PlaybackSource>.NotFound(nextSongResult.Error!);

        var nextSong = nextSongResult.Value!;

        var cached = await providerLookupCache.GetAsync(nextSong.SongId);

        if (cached is not null)
            return Result<PlaybackSource>.Success(cached);

        var playbackResult = await musicProviderAdapter.FindAsync(nextSong);

        if (!playbackResult.IsSuccess)
            return Result<PlaybackSource>.Unavailable(playbackResult.Error!);

        await providerLookupCache.SetAsync(nextSong.SongId, playbackResult.Value!);

        return Result<PlaybackSource>.Success(playbackResult.Value!);
    }
}
