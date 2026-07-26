using RockPlayerApi.Application.Playback;
using RockPlayerApi.Domain.Common;
using RockPlayerApi.Domain.Playback;
using RockPlayerApi.Domain.Recommendations;
using RockPlayerApi.Tests.Fakes;

namespace RockPlayerApi.Tests.Application;

public class PlaybackOrchestratorTests
{
    [Fact]
    public async Task GetNextSongAsync_WithNoCacheEntry_CallsTheAdapterAndCachesTheResult()
    {
        // Arrange
        var songId = Guid.NewGuid();
        var recommenderClient = new FakeRecommenderClient
        {
            NextSongResult = Result<NextSong>.Success(new NextSong(songId, "Metallica", "Master of Puppets", "Thrash Metal")),
        };
        var cache = new FakeProviderLookupCache();
        var adapter = new FakeMusicProviderAdapter();
        var orchestrator = new PlaybackOrchestrator(recommenderClient, cache, adapter);

        // Act
        var result = await orchestrator.GetNextSongAsync(Guid.NewGuid());

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(1, adapter.CallCount);
        Assert.True(cache.Entries.ContainsKey(songId));
    }

    [Fact]
    public async Task GetNextSongAsync_WithACacheHit_DoesNotCallTheAdapter()
    {
        // Arrange
        var songId = Guid.NewGuid();
        var cachedSource = new PlaybackSource(songId, "Metallica", "Master of Puppets", PlaybackKind.Video, "https://example.test/cached", null);
        var recommenderClient = new FakeRecommenderClient
        {
            NextSongResult = Result<NextSong>.Success(new NextSong(songId, "Metallica", "Master of Puppets", "Thrash Metal")),
        };
        var cache = new FakeProviderLookupCache();
        cache.Entries[songId] = cachedSource;
        var adapter = new FakeMusicProviderAdapter();
        var orchestrator = new PlaybackOrchestrator(recommenderClient, cache, adapter);

        // Act
        var result = await orchestrator.GetNextSongAsync(Guid.NewGuid());

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(0, adapter.CallCount);
        Assert.Equal(cachedSource, result.Value);
    }

    [Fact]
    public async Task GetNextSongAsync_WhenRecommenderHasNoSong_ReturnsNotFound()
    {
        // Arrange
        var recommenderClient = new FakeRecommenderClient
        {
            NextSongResult = Result<NextSong>.NotFound("User was not found."),
        };
        var orchestrator = new PlaybackOrchestrator(recommenderClient, new FakeProviderLookupCache(), new FakeMusicProviderAdapter());

        // Act
        var result = await orchestrator.GetNextSongAsync(Guid.NewGuid());

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ResultFailure.NotFound, result.Failure);
    }
}
