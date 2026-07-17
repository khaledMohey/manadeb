using WDMS.Infrastructure;
using WDMS.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

// Render (and similar hosts) inject PORT
var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(port))
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

var dataRoot = Environment.GetEnvironmentVariable("WDMS_DATA_DIR");
if (string.IsNullOrWhiteSpace(dataRoot))
    dataRoot = Path.Combine(builder.Environment.ContentRootPath, "data");
Directory.CreateDirectory(dataRoot);
var dbPath = Path.Combine(dataRoot, "wdms.db");
var connectionString = $"Data Source={dbPath}";

builder.Services.AddInfrastructure(connectionString, "Sqlite");
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c => c.SwaggerDoc("v1", new() { Title = "WDMS API", Version = "v1" }));

builder.Services.AddCors(o => o.AddPolicy("Spa", p =>
    p.SetIsOriginAllowed(_ => true).AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<WdmsDbContext>();
    await DatabaseBootstrap.EnsureAsync(db);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("Spa");
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();
app.MapGet("/api/health", () => Results.Ok(new { status = "ok", database = "sqlite", path = dbPath }));

app.MapFallback(async context =>
{
    if (context.Request.Path.StartsWithSegments("/api"))
    {
        context.Response.StatusCode = StatusCodes.Status404NotFound;
        return;
    }

    var index = Path.Combine(app.Environment.WebRootPath ?? "wwwroot", "index.html");
    if (!File.Exists(index))
    {
        context.Response.StatusCode = StatusCodes.Status404NotFound;
        await context.Response.WriteAsync("UI not built. Run client build:web or use the Docker image.");
        return;
    }

    context.Response.ContentType = "text/html; charset=utf-8";
    await context.Response.SendFileAsync(index);
});

app.Run();
