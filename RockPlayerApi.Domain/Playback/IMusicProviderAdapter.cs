using RockPlayerApi.Domain.Common;
using RockPlayerApi.Domain.Recommendations;

namespace RockPlayerApi.Domain.Playback;

public interface IMusicProviderAdapter
{
    Task<Result<PlaybackSource>> FindAsync(NextSong song);
}
