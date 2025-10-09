/**
 * Author: IT22341822
 */

using EVStationAPI.Services;
using EVStationAPI.Settings;

var builder = WebApplication.CreateBuilder(args);

// Configure MongoDB settings from app configuration
builder.Services.Configure<MongoDBSettings>(
    builder.Configuration.GetSection("MongoDBSettings"));

// Register services
builder.Services.AddSingleton<IStationService, StationService>();

// Add controllers to handle HTTP requests
builder.Services.AddControllers();

// Configure CORS to allow React app and mobile0
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

// Add Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
// Redirect HTTP requests to HTTPS for security
app.UseHttpsRedirection();

// Enable CORS
app.UseCors("AllowReactApp");
// Enable authorization middleware
app.UseAuthorization();
// Map controller endpoints
app.MapControllers();

app.Run();