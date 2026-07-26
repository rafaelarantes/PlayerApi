using RockPlayerApi.Domain.Playback;

namespace RockPlayerApi.Tests.Fakes;

public sealed class FakeProviderLookupCache : IProviderLookupCache
{
    public Dictionary<Guid, PlaybackSource> Entries { get; } = [];

    public Task<PlaybackSource?> GetAsync(Guid songId) =>
        Task.FromResult(Entries.TryGetValue(songId, out var source) ? source : null);

    public Task SetAsync(Guid songId, PlaybackSource source)
    {
        Entries[songId] = source;

        return Task.CompletedTask;
    }
}
