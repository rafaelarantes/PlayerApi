using System.ComponentModel.DataAnnotations;

namespace RockPlayerApi.Application.Dtos;

public sealed record CreateUserRequest([Required, MinLength(1)] List<string> LikedBands);
