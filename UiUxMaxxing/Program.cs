using DotNetEnv;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.HttpOverrides;
using UiUxMaxxing.Components;
using UiUxMaxxing.Models;
using UiUxMaxxing.Services;

Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<SupabaseOptions>(options =>
{
    options.Url = SupabaseOptions.NormalizeBaseUrl(
        Environment.GetEnvironmentVariable("SUPABASE_URL")
        ?? builder.Configuration["Supabase:Url"]);
    options.PublishableKey = Environment.GetEnvironmentVariable("SUPABASE_PUBLISHABLE_KEY")
        ?? Environment.GetEnvironmentVariable("SUPABASE_ANON_KEY")
        ?? builder.Configuration["Supabase:PublishableKey"]
        ?? string.Empty;
});

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddHubOptions(options =>
    {
        options.MaximumReceiveMessageSize = 12 * 1024 * 1024;
    });

builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<ToastService>();
builder.Services.AddScoped<SupabaseClientFactory>();
builder.Services.AddScoped<SupabaseSessionService>();
builder.Services.AddScoped<SupabaseAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<SupabaseAuthStateProvider>());
builder.Services.AddScoped<AuthModalService>();
builder.Services.AddScoped<CatalogService>();
builder.Services.AddScoped<EditorService>();
builder.Services.AddScoped<CollectionService>();
builder.Services.AddScoped<CollectionPickerService>();
builder.Services.AddScoped<ImportService>();
builder.Services.AddScoped<AdminStudioService>();
builder.Services.AddSingleton<LandingSpecimenService>();

var app = builder.Build();

if (args.Contains("--verify-supabase", StringComparer.OrdinalIgnoreCase))
{
    using var scope = app.Services.CreateScope();
    var factory = scope.ServiceProvider.GetRequiredService<SupabaseClientFactory>();
    try
    {
        var client = await factory.GetClientAsync();
        var designs = (await client.From<DesignRecord>().Get()).Models;
        var fonts = (await client.From<FontRecord>().Get()).Models;
        var animations = (await client.From<AnimationRecord>().Get()).Models;
        var palettes = (await client.From<ColorPaletteRecord>().Get()).Models;
        var links = (await client.From<InspirationLinkRecord>().Get()).Models;

        var weeklyDropCount = designs.Count(d => d.IsWeeklyDrop);
        var firstDesign = designs.FirstOrDefault();
        var firstFont = fonts.FirstOrDefault();
        var firstLink = links.FirstOrDefault();

        Console.WriteLine($"Supabase SDK verification succeeded:");
        Console.WriteLine($"  designs:           {designs.Count} (weekly drops: {weeklyDropCount})");
        Console.WriteLine($"  fonts:             {fonts.Count}");
        Console.WriteLine($"  animations:        {animations.Count}");
        Console.WriteLine($"  color_palettes:    {palettes.Count}");
        Console.WriteLine($"  inspiration_links: {links.Count}");
        if (firstDesign is not null)
        {
            Console.WriteLine($"  sample design:     {firstDesign.Slug} | brand='{firstDesign.DefaultConfig.BrandName}' | fonts=[{string.Join(", ", firstDesign.FontsUsed)}]");
        }
        if (firstFont is not null)
        {
            Console.WriteLine($"  sample font:       {firstFont.Name} | weights=[{string.Join(", ", firstFont.Weights)}]");
        }
        if (firstLink is not null)
        {
            Console.WriteLine($"  sample link:       {firstLink.Title} | tags=[{string.Join(", ", firstLink.Tags)}]");
        }

        Environment.ExitCode = (designs.Count >= 12 && fonts.Count >= 16 && animations.Count >= 12 && palettes.Count >= 12 && links.Count >= 10) ? 0 : 1;
    }
    catch (Exception ex)
    {
        Console.Error.WriteLine($"Supabase SDK verification failed: {ex.GetType().Name}: {ex.Message}");
        Environment.ExitCode = 1;
    }

    return;
}

app.UseForwardedHeaders();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseAntiforgery();
app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();
