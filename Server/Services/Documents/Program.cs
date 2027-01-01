
using AI.EHR.Documents.Application.Interfaces;
using AI.EHR.Documents.Infrastructure.Persistence;
using AI.EHR.Documents.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using AI.EHR.Documents.Infrastructure.Storage;
using AI.EHR.Documents.Application.Services;
using AI.EHR.Documents.Application.Validators;
using AI.EHR.Documents.Infrastructure.Processing;
using AI.EHR.Documents.Infrastructure.Processing.Imaging;
using AI.EHR.Documents.Infrastructure.Processing.Pdf;
using AI.EHR.Documents.Infrastructure.Processing.Quality;

var builder = WebApplication.CreateBuilder(args);

// Configure native image processing resource limits.
ImageProcessingResourceLimits.Configure();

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

// Configure document storage options
builder.Services.Configure<DocumentStorageOptions>(
    builder.Configuration.GetSection(
        DocumentStorageOptions.SectionName));

// Register local document storage service
builder.Services.AddScoped<
    IDocumentFileStorage,
    LocalDocumentFileStorage>();

// Register document upload application service
builder.Services.AddScoped<
    IDocumentUploadService,
    DocumentUploadService>();

// Register document file validator
builder.Services.AddScoped<DocumentFileValidator>();

// Register individual document page loaders
builder.Services.AddScoped<ImageDocumentPageLoader>();

builder.Services.AddScoped<PdfDocumentPageLoader>();

// Register unified document page loader
builder.Services.AddScoped<
    IDocumentPageLoader,
    DocumentPageLoader>();

// Register digital PDF text extraction service
builder.Services.AddScoped<
    IPdfTextExtractor,
    PdfTextExtractor>();

// Register document quality analysis service
builder.Services.AddScoped<
    IDocumentQualityAnalyzer,
    DocumentQualityAnalyzer>();

// Configure document quality assessment thresholds
builder.Services
    .AddOptions<DocumentQualityThresholds>()
    .Bind(
        builder.Configuration.GetSection(
            DocumentQualityThresholds.SectionName))
    .Validate(
        thresholds => thresholds.IsValid(),
        "Invalid document quality thresholds.")
    .ValidateOnStart();

// Register document quality assessment service
builder.Services.AddScoped<
    IDocumentQualityAssessor,
    DocumentQualityAssessor>();

// Register image preprocessing service
builder.Services.AddScoped<
    IImagePreprocessor,
    ImagePreprocessor>();

// Register automatic preprocessing selector
builder.Services.AddScoped<
    IImagePreprocessingSelector,
    ImagePreprocessingSelector>();

// Register integrated document preprocessing pipeline
builder.Services.AddScoped<
    IDocumentPreprocessingPipeline,
    DocumentPreprocessingPipeline>();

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
