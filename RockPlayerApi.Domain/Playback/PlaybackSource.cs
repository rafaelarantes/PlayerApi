namespace RockPlayerApi.Domain.Playback;

public sealed record PlaybackSource(
    Guid SongId,
    string Band,
    string Title,
    PlaybackKind Kind,
    string Url,
    string? CoverImageUrl);
