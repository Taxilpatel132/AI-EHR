using AI.EHR.Documents.Application.Interfaces;
using AI.EHR.Documents.Infrastructure.Persistence;
using AI.EHR.Documents.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Register controllers
builder.Services.AddControllers();

// Register OpenAPI
builder.Services.AddOpenApi();

// Register SQL Server DbContext
builder.Services.AddDbContext<DocumentsDbContext>(
    options =>
    {
        var connectionString =
            builder.Configuration.GetConnectionString(
                "DocumentsDb");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "DocumentsDb connection string is missing.");
        }

        options.UseSqlServer(connectionString);
    });

// Register Document Repository
builder.Services.AddScoped<
    IDocumentRepository,
    DocumentRepository>();

var app = builder.Build();

// Enable OpenAPI in development
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Configure controller routes
app.MapControllers();

// Start web server
app.Run();