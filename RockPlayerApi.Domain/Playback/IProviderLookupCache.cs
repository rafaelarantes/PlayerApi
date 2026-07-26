namespace RockPlayerApi.Domain.Playback;

public interface IProviderLookupCache
{
    Task<PlaybackSource?> GetAsync(Guid songId);
    Task SetAsync(Guid songId, PlaybackSource source);
}
