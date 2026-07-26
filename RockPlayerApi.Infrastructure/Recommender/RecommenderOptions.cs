namespace RockPlayerApi.Infrastructure.Recommender;

public sealed class RecommenderOptions
{
    public static string SectionName => "Recommender";

    public string BaseUrl { get; set; } = "";
}
