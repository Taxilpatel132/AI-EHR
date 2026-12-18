var builder = WebApplication.CreateBuilder(args);

// Register controllers
builder.Services.AddControllers();

// Register OpenAPI services
builder.Services.AddOpenApi();

var app = builder.Build();

// Enable OpenAPI only in development
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Configure controller routes
app.MapControllers();

// Start web server
app.Run();