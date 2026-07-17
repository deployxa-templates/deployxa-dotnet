var builder = WebApplication.CreateBuilder(args);
var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
builder.WebHost.UseUrls($"http://*:{port}");

var app = builder.Build();

app.MapGet("/health", () => new { status = "ok" });
app.MapGet("/", () => new { message = "Deployxa .NET Template" });

app.Run();