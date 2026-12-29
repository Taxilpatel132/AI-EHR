
using AINotes.Models;
using Microsoft.EntityFrameworkCore;

using AINotes.Interfaces;
using AINotes.Repositories;
using AINotes.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Swagger configuration
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Register repository
builder.Services.AddScoped<IClinicalNoteRepository, ClinicalNoteRepository>();
builder.Services.AddScoped<INoteTemplateRepository, NoteTemplateRepository>();
builder.Services.AddScoped<INoteVersionRepository, NoteVersionRepository>();
builder.Services.AddScoped< ISourceReferenceRepository,SourceReferenceRepository>();
builder.Services.AddScoped<IPendingChartEntryRepository,PendingChartEntryRepository>();
builder.Services.AddScoped<INoteSectionRepository,NoteSectionRepository>();

//Register Services
builder.Services.AddScoped<INoteGenerationService, NoteGenerationService>();
builder.Services.AddScoped<IClinicalNoteService, ClinicalNoteService>();



// Database configuration
builder.Services.AddDbContext<AINotesDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

var app = builder.Build();

// Enable Swagger in development
if(app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider
        .GetRequiredService<AINotesDbContext>();

    try
    {
        var canConnect = await dbContext.Database.CanConnectAsync();

        Console.WriteLine(
            canConnect
                ? "SQL Server connection successful!"
                : "Could not connect to SQL Server."
        );
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Database connection error: {ex.Message}");
    }
}
app.MapControllers();

app.Run();
