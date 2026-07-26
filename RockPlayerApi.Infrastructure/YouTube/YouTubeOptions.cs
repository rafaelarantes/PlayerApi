namespace RockPlayerApi.Infrastructure.YouTube;

public sealed class YouTubeOptions
{
    public static string SectionName => "YouTube";

    public string ApiKey { get; set; } = "";
}
