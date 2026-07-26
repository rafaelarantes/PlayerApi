using System.Text.Json;
using RockPlayerApi.Domain.Playback;
using StackExchange.Redis;

namespace RockPlayerApi.Infrastructure.Redis;

public sealed class RedisProviderLookupCache(IConnectionMultiplexer connectionMultiplexer) : IProviderLookupCache
{
    private static readonly TimeSpan _expiration = TimeSpan.FromDays(1);

    public async Task<PlaybackSource?> GetAsync(Guid songId)
    {
        var database = connectionMultiplexer.GetDatabase();
        var value = await database.StringGetAsync(BuildKey(songId));

        return value.IsNullOrEmpty ? null : JsonSerializer.Deserialize<PlaybackSource>((string)value!);
    }

    public async Task SetAsync(Guid songId, PlaybackSource source)
    {
        var database = connectionMultiplexer.GetDatabase();

        await database.StringSetAsync(BuildKey(songId), JsonSerializer.Serialize(source), _expiration);
    }

    private static string BuildKey(Guid songId) => $"playback-source:{songId}";
}
