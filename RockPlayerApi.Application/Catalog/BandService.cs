using RockPlayerApi.Domain.Common;
using RockPlayerApi.Domain.Recommendations;

namespace RockPlayerApi.Application.Catalog;

public sealed class BandService(IRecommenderClient recommenderClient)
{
    public Task<Result<List<string>>> GetBandsAsync() => recommenderClient.GetBandsAsync();
}
