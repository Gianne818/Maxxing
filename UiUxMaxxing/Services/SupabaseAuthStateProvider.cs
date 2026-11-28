using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace UiUxMaxxing.Services;

/// <summary>
/// Bridges SupabaseSessionService into ASP.NET Core Blazor Authorization
/// (`AuthorizeView`, `[Authorize]`, `AuthorizeRouteView`).
/// </summary>
public sealed class SupabaseAuthStateProvider : AuthenticationStateProvider, IDisposable
{
    private static readonly ClaimsPrincipal Anonymous = new(new ClaimsIdentity());
    private readonly SupabaseSessionService _sessionService;

    public SupabaseAuthStateProvider(SupabaseSessionService sessionService)
    {
        _sessionService = sessionService;
        _sessionService.SessionChanged += HandleSessionChanged;
    }

    public async Task InitializeAsync()
    {
        await _sessionService.InitializeAsync();
    }

    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        if (!_sessionService.IsAuthenticated || _sessionService.UserId is null)
        {
            return Task.FromResult(new AuthenticationState(Anonymous));
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, _sessionService.UserId.Value.ToString()),
            new(ClaimTypes.Name, _sessionService.CurrentProfile?.DisplayLabel ?? _sessionService.Email ?? "Designer"),
            new(ClaimTypes.Role, _sessionService.IsAdmin ? "admin" : "user")
        };

        if (!string.IsNullOrWhiteSpace(_sessionService.Email))
        {
            claims.Add(new Claim(ClaimTypes.Email, _sessionService.Email));
        }

        var identity = new ClaimsIdentity(claims, authenticationType: "Supabase");
        return Task.FromResult(new AuthenticationState(new ClaimsPrincipal(identity)));
    }

    private void HandleSessionChanged()
    {
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    public void Dispose()
    {
        _sessionService.SessionChanged -= HandleSessionChanged;
    }
}
