// Existing content replaced with the provided Program.cs
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using ProductSignalRDemo;
using ProductSignalRDemo.Hubs;
using ProductSignalRDemo.Services;

var builder = WebApplication.CreateBuilder(args);

// Razor Pages + Blazor Server
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// Our domain service (singleton keeps the in‑memory list alive)
builder.Services.AddSingleton<IProductService, ProductService>();

// Register SignalR hub infrastructure
builder.Services.AddSignalR();

var app = builder.Build();

if (!app.Environment.IsDevelopment()) {
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();
app.UseRouting();

app.MapBlazorHub();                      // Blazor Server hub
app.MapFallbackToPage("/_Host");          // Razor Pages fallback

// SignalR hub endpoint – the clients will connect to /productHub
app.MapHub<ProductHub>("/productHub");

app.Run();
