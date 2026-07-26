using RockPlayerApi.Application.Catalog;
using RockPlayerApi.Domain.Common;
using RockPlayerApi.Tests.Fakes;

namespace RockPlayerApi.Tests.Application;

public class BandServiceTests
{
    [Fact]
    public async Task GetBandsAsync_ReturnsWhatTheRecommenderClientReturns()
    {
        // Arrange
        var recommenderClient = new FakeRecommenderClient
        {
            BandsResult = Result<List<string>>.Success(["Metallica", "Black Sabbath"]),
        };
        var service = new BandService(recommenderClient);

        // Act
        var result = await service.GetBandsAsync();

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(["Metallica", "Black Sabbath"], result.Value);
    }
}
