using RockPlayerApi.Domain.Common;
using RockPlayerApi.Domain.Playback;
using RockPlayerApi.Domain.Recommendations;

namespace RockPlayerApi.Tests.Fakes;

public sealed class FakeMusicProviderAdapter : IMusicProviderAdapter
{
    public Func<NextSong, Result<PlaybackSource>>? FindFunc { get; set; }
    public int CallCount { get; private set; }

    public Task<Result<PlaybackSource>> FindAsync(NextSong song)
    {
        CallCount++;

        var result = FindFunc?.Invoke(song)
            ?? Result<PlaybackSource>.Success(new PlaybackSource(song.SongId, song.Band, song.Title, PlaybackKind.Video, "https://example.test/video", null));

        return Task.FromResult(result);
    }
}
