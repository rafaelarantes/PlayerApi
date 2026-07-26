using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using RockPlayerApi.Domain.Playback;
using RockPlayerApi.Domain.Recommendations;
using RockPlayerApi.Infrastructure.Recommender;
using RockPlayerApi.Infrastructure.Redis;
using RockPlayerApi.Infrastructure.YouTube;
using StackExchange.Redis;

namespace RockPlayerApi.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddRockPlayerApiInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<RecommenderOptions>(configuration.GetSection(RecommenderOptions.SectionName));
        services.Configure<RedisOptions>(configuration.GetSection(RedisOptions.SectionName));
        services.Configure<YouTubeOptions>(configuration.GetSection(YouTubeOptions.SectionName));

        services.AddSingleton<IConnectionMultiplexer>(serviceProvider =>
        {
            var redisOptions = serviceProvider.GetRequiredService<IOptions<RedisOptions>>().Value;

            return ConnectionMultiplexer.Connect(redisOptions.ConnectionString);
        });
        services.AddSingleton<IProviderLookupCache, RedisProviderLookupCache>();

        services.AddHttpClient<IRecommenderClient, RecommenderClient>((serviceProvider, client) =>
        {
            var recommenderOptions = serviceProvider.GetRequiredService<IOptions<RecommenderOptions>>().Value;

            client.BaseAddress = new Uri(recommenderOptions.BaseUrl);
        });

        services.AddHttpClient<IMusicProviderAdapter, YouTubeMusicProviderAdapter>(client =>
        {
            client.BaseAddress = new Uri("https://www.googleapis.com/youtube/v3/");
        });

        return services;
    }
}
