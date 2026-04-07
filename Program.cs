using System.Text.Json;
using YukiWeb.Middleware;
using YukiWeb.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddHttpClient("geo", client =>
    client.Timeout = TimeSpan.FromSeconds(5));

// Load content.json once at startup and register as a singleton
var contentPath = Path.Combine(builder.Environment.ContentRootPath, "content.json");
var contentJson = File.ReadAllText(contentPath);
var siteContent = JsonSerializer.Deserialize<SiteContent>(contentJson, new JsonSerializerOptions
{
    PropertyNameCaseInsensitive = true
}) ?? throw new InvalidOperationException("content.json could not be deserialized.");

builder.Services.AddSingleton(siteContent);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseMiddleware<VisitorLoggingMiddleware>();
app.MapRazorPages();

app.Run();
