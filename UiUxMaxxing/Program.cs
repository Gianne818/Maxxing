using DotNetEnv;
using UiUxMaxxing.Components;
using UiUxMaxxing.Models;
using UiUxMaxxing.Services;

Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<SupabaseOptions>(options =>
{
    options.Url = Environment.GetEnvironmentVariable("SUPABASE_URL")
        ?? builder.Configuration["Supabase:Url"]
        ?? string.Empty;
    options.PublishableKey = Environment.GetEnvironmentVariable("SUPABASE_PUBLISHABLE_KEY")
        ?? Environment.GetEnvironmentVariable("SUPABASE_ANON_KEY")
        ?? builder.Configuration["Supabase:PublishableKey"]
        ?? string.Empty;
});

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddHubOptions(options =>
    {
        options.MaximumReceiveMessageSize = 12 * 1024 * 1024;
    });

builder.Services.AddScoped<ToastService>();
builder.Services.AddSingleton<LandingSpecimenService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseAntiforgery();
app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
