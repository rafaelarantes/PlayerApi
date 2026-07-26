using System.Text.Json.Serialization;
using RockPlayerApi.Application.Catalog;
using RockPlayerApi.Application.Feedback;
using RockPlayerApi.Application.Playback;
using RockPlayerApi.Application.Users;
using RockPlayerApi.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRockPlayerApiInfrastructure(builder.Configuration);
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<FeedbackService>();
builder.Services.AddScoped<BandService>();
builder.Services.AddScoped<PlaybackOrchestrator>();
builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

app.UseExceptionHandler();
app.UseCors();
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.RoutePrefix = string.Empty;
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "RockPlayerApi v1");
});
app.MapControllers();

app.Run();
