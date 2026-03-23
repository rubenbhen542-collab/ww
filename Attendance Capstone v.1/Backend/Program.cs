using AttendanceAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Configure to listen on port 7173
builder.WebHost.UseUrls("http://localhost:7173");

// Add services
builder.Services.AddScoped<IStudentService, StudentService>();

builder.Services.AddControllers()
.AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
});

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddLogging();

var app = builder.Build();

app.UseCors();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

Console.WriteLine("? API running on http://localhost:7173");
app.Run();