using AudioTranscription.Models;
using AudioTranscription.Repositories;
using AudioTranscription.Services;
using AudioTranscription.Middleware;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;

var envPath = Path.Combine(Directory.GetCurrentDirectory(), ".env");
if (File.Exists(envPath))
{
    DotNetEnv.Env.Load(envPath);
}

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration["DATABASE_URL"];
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("DATABASE_URL must be set in the environment or .env file.");
}

builder.Services.AddDbContext<AudioTranscriptionDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<IAudioTranscriptionRepository, AudioTranscriptionRepository>();
builder.Services.AddScoped<CloudinaryService>();
builder.Services.AddSingleton<IConnection>(sp =>
{
    var factory = new ConnectionFactory
    {
        Uri = new Uri(sp.GetRequiredService<IConfiguration>()["RABBITMQ_URL"]
            ?? throw new InvalidOperationException("RABBITMQ_URL must be set in the environment or .env file."))
    };
    return factory.CreateConnection();
});
builder.Services.AddSingleton<IRabbitMqPublisher, RabbitMqPublisher>();
builder.Services.AddScoped<IScribeService, ScribeService>();
builder.Services.AddControllers();
builder.Services.AddExceptionHandler<NotImplementedExceptionHandler>();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AudioTranscriptionDbContext>();
    await db.Database.MigrateAsync();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();

app.Run();
