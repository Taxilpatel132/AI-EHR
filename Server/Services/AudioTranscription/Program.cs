using AudioTranscription.Models;
using AudioTranscription.Services;
using Microsoft.EntityFrameworkCore;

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

var cloudinaryOptions = CloudinaryOptions.FromConfiguration(builder.Configuration);

builder.Services.AddDbContext<AudioTranscriptionDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddSingleton(cloudinaryOptions);
builder.Services.AddHttpClient<ICloudinaryStorage, CloudinaryStorageService>();
builder.Services.AddScoped<IAudioFileService, AudioFileService>();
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

app.MapAudioFileEndpoints();

app.Run();
