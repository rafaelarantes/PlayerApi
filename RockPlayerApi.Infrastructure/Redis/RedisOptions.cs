namespace RockPlayerApi.Infrastructure.Redis;

public sealed class RedisOptions
{
    public static string SectionName => "Redis";

    public string ConnectionString { get; set; } = "";
}
