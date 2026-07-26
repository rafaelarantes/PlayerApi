using RockPlayerApi.Application.Dtos;
using RockPlayerApi.Domain.Common;
using RockPlayerApi.Domain.Recommendations;

namespace RockPlayerApi.Application.Users;

public sealed class UserService(IRecommenderClient recommenderClient)
{
    public Task<Result<Guid>> CreateUserAsync(CreateUserRequest request) =>
        recommenderClient.CreateUserAsync(request.LikedBands);
}
