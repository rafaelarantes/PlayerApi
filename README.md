# RockPlayerApi

RockPlayerApi is the backend that turns a [RockRecommender](https://github.com/rafaelarantes/RockRecommender) recommendation into a song you can actually listen to. RockRecommender only ever returns a band, a title and a song id, it doesn't play anything. RockPlayerApi asks RockRecommender for the next song, finds where to play it through a music provider adapter (YouTube for now), caches that lookup in Redis, and exposes all of this to the Angular front-end, [RockPlayerWeb](https://github.com/rafaelarantes/RockPlayerWeb). It has no database of its own.

It is the companion code for an 8-part blog series:

1. [Introducing RockPlayer](https://devfullstack.net/blog/introducing-rockplayer)
2. [Adapters: isolating the YouTube provider](https://devfullstack.net/blog/adapters-isolating-the-youtube-provider)
3. [No database: caching lookups with Redis](https://devfullstack.net/blog/no-database-caching-lookups-with-redis)
4. [Angular 22 in practice](https://devfullstack.net/blog/angular-22-in-practice)
5. [Building the RockPlayer API, layer by layer](https://devfullstack.net/blog/building-the-rockplayer-api)
6. [The YouTube adapter: finding and playing the full song](https://devfullstack.net/blog/the-youtube-adapter-finding-and-playing-the-song)
7. [RockPlayer in Angular 22: structure and onboarding](https://devfullstack.net/blog/rockplayer-in-angular-22-onboarding)
8. [Putting it all together](https://devfullstack.net/blog/rockplayer-putting-it-all-together)

## Solution structure

```
RockPlayerApi.Domain          ports (IRecommenderClient, IMusicProviderAdapter, IProviderLookupCache), the
                               records that flow between them (NextSong, PlaybackSource), Result<T>, no
                               external dependencies
RockPlayerApi.Application     UserService, FeedbackService, BandService and PlaybackOrchestrator (the
                               orchestration at the heart of the API) plus the request DTOs
RockPlayerApi.Infrastructure  the HTTP client that talks to RockRecommender, the Redis-backed cache, and
                               the YouTube adapter
RockPlayerApi.Api             ASP.NET Core Web API (controllers, Swagger, the same ApiControllerBase
                               pattern used in RockRecommender)
RockPlayerApi.Tests           xUnit tests for the orchestrator and the application services, using fakes
                               for every port
```

A controller only ever talks to a service, never straight to a port, same rule as RockRecommender.

## Prerequisites

- .NET SDK 10.0 or later (`dotnet --version`)
- Docker (to run Redis locally)
- A running instance of [RockRecommender's API](https://github.com/rafaelarantes/RockRecommender)
- A YouTube Data API v3 key

## 1. Start RockRecommender

RockPlayerApi is a client of RockRecommender, so RockRecommender's API needs to be running first (defaults to `http://localhost:5110`, see its own README).

## 2. Start Redis

```bash
docker compose up -d
```

This starts Redis on port `6380` (mapped to avoid colliding with any other Redis instance already using the default `6379`) with a named volume. The connection string is configured in `RockPlayerApi.Api/appsettings.json` under `"Redis"`.

## 3. Get a YouTube Data API key

1. Create or select a project at [console.cloud.google.com](https://console.cloud.google.com).
2. Enable the **YouTube Data API v3** under "APIs & Services" > "Library".
3. Create a key under "APIs & Services" > "Credentials" > "Create Credentials" > "API key".
4. Restrict the key to "YouTube Data API v3". If you restrict by origin, use "IP addresses", not "HTTP referrer", since this call happens server-side.
5. Paste the key into `RockPlayerApi.Api/appsettings.json`, under `"YouTube": { "ApiKey": "..." }`.

Without a valid key, every search fails with a 403 and the message "Method doesn't allow unregistered callers", logged on the server with the full response body from Google. The client only ever sees a generic "Could not reach the music provider right now."

## 4. Run the API

```bash
cd RockPlayerApi.Api
dotnet run
```

By default it listens on `http://localhost:5200` (see `Properties/launchSettings.json`). Swagger is served at the root.

### List the available bands

```bash
curl http://localhost:5200/bands
```

Proxies RockRecommender's own `GET /bands`, used by the onboarding screen to let a new user pick their favorite bands.

### Create a user

```bash
curl -X POST http://localhost:5200/users \
  -H "Content-Type: application/json" \
  -d '{"likedBands": ["Metallica", "Iron Maiden"]}'
```

Returns the new user's id, created through RockRecommender.

### Get the next song, ready to play

```bash
curl http://localhost:5200/users/007471e0-a1f3-434e-9469-fdc087d61f42/next-song
```

Asks RockRecommender for the next recommendation, checks the Redis cache for where to play it, and only calls the YouTube adapter on a cache miss. Returns a `PlaybackSource`: the song id, band, title, a `kind` (`Video` or `AudioWithCover`), a playback URL and an optional cover image URL.

### Send feedback for a song

```bash
curl -X POST http://localhost:5200/users/007471e0-a1f3-434e-9469-fdc087d61f42/feedback \
  -H "Content-Type: application/json" \
  -d '{"songId": "3f1c9b2a-6d4e-4a1a-9c3d-8e2f7a5b1c0d", "liked": true}'
```

Forwarded straight to RockRecommender, no state kept here.

## Running the tests

```bash
dotnet test RockPlayerApi.Tests
```

Every port (`IRecommenderClient`, `IProviderLookupCache`, `IMusicProviderAdapter`) has a fake implementation in `RockPlayerApi.Tests/Fakes`, so the orchestrator and the application services are tested without a network call in sight.
