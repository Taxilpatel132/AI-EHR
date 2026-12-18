
var builder = WebApplication.CreateBuilder(args);

// Register controller support
builder.Services.AddControllers();

var app = builder.Build();

// Map controller endpoints
app.MapControllers();

app.Run();
