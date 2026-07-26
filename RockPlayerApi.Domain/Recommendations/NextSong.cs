namespace RockPlayerApi.Domain.Recommendations;

public sealed record NextSong(Guid SongId, string Band, string Title, string Genre);
