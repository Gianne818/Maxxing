using System.Security.Cryptography;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.JSInterop;
using Supabase.Gotrue;
using Supabase.Gotrue.Exceptions;
using UiUxMaxxing.Models;

namespace UiUxMaxxing.Services;

/// <summary>
/// Manages per-circuit Supabase Auth state, Encrypted ProtectedLocalStorage persistence,
/// token refresh sync, and role resolution from public.profiles.
/// </summary>
public sealed class SupabaseSessionService : IDisposable
{
    private const string StorageKey = "uiuxmaxxing.auth.session";

    private readonly SupabaseClientFactory _clientFactory;
    private readonly ProtectedLocalStorage _protectedStorage;
    private readonly ILogger<SupabaseSessionService> _logger;
    private readonly SemaphoreSlim _initLock = new(1, 1);

    private bool _hydrated;
    private bool _listenerAttached;
    private global::Supabase.Client? _attachedClient;

    public SupabaseSessionService(
        SupabaseClientFactory clientFactory,
        ProtectedLocalStorage protectedStorage,
        ILogger<SupabaseSessionService> logger)
    {
        _clientFactory = clientFactory;
        _protectedStorage = protectedStorage;
        _logger = logger;
    }

    public bool IsInitialized { get; private set; }
    public ProfileRecord? CurrentProfile { get; private set; }
    public Guid? UserId { get; private set; }
    public string? Email { get; private set; }

    public bool IsAuthenticated => UserId is not null;
    public bool IsAdmin => CurrentProfile?.IsAdmin == true;

    public event Action? SessionChanged;

    public async Task InitializeAsync()
    {
        if (_hydrated)
        {
            return;
        }

        await _initLock.WaitAsync();
        try
        {
            if (_hydrated)
            {
                return;
            }

            StoredSupabaseSession? stored = null;
            try
            {
                var result = await _protectedStorage.GetAsync<StoredSupabaseSession>(StorageKey);
                if (result.Success)
                {
                    stored = result.Value;
                }
            }
            catch (Exception ex) when (
                ex is InvalidOperationException
                or JSDisconnectedException
                or CryptographicException)
            {
                if (ex is InvalidOperationException)
                {
                    // Prerendering phase: JS interop is not ready yet; wait for interactive render.
                    return;
                }

                await TryDeleteStoredSessionAsync();
            }

            if (stored is not null
                && !string.IsNullOrWhiteSpace(stored.AccessToken)
                && !string.IsNullOrWhiteSpace(stored.RefreshToken)
                && _clientFactory.IsConfigured)
            {
                try
                {
                    var client = await _clientFactory.GetClientAsync();
                    AttachAuthListener(client);

                    var session = await client.Auth.SetSession(stored.AccessToken, stored.RefreshToken);
                    if (session?.User is not null && !string.IsNullOrWhiteSpace(session.AccessToken))
                    {
                        await ApplyAuthenticatedSessionAsync(client, session);
                    }
                    else
                    {
                        await TryDeleteStoredSessionAsync();
                        ClearInMemoryState();
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogDebug(ex, "Stored Supabase session could not be restored; clearing local token.");
                    await TryDeleteStoredSessionAsync();
                    ClearInMemoryState();
                }
            }

            _hydrated = true;
            IsInitialized = true;
            NotifyChanged();
        }
        finally
        {
            _initLock.Release();
        }
    }

    public async Task<AuthResult> SignInAsync(string email, string password)
    {
        var cleanEmail = email?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(cleanEmail) || string.IsNullOrEmpty(password))
        {
            return new AuthResult(false, ErrorMessage: "Please enter both your email address and password.");
        }

        try
        {
            var client = await _clientFactory.GetClientAsync();
            AttachAuthListener(client);

            var session = await client.Auth.SignInWithPassword(cleanEmail, password);
            if (session?.User is null || string.IsNullOrWhiteSpace(session.AccessToken))
            {
                return new AuthResult(false, ErrorMessage: "Sign in did not return an active session.");
            }

            await ApplyAuthenticatedSessionAsync(client, session);
            _hydrated = true;
            IsInitialized = true;
            NotifyChanged();
            return new AuthResult(true);
        }
        catch (GotrueException ex)
        {
            return new AuthResult(false, ErrorMessage: MapAuthError(ex, isSignUp: false));
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Unexpected sign-in failure");
            return new AuthResult(false, ErrorMessage: "Could not reach authentication service. Please try again.");
        }
    }

    public async Task<AuthResult> SignUpAsync(string email, string password, string? displayName)
    {
        var cleanEmail = email?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(cleanEmail) || string.IsNullOrEmpty(password))
        {
            return new AuthResult(false, ErrorMessage: "Please provide a valid email address and password.");
        }

        if (password.Length < 8)
        {
            return new AuthResult(false, ErrorMessage: "Password must be at least 8 characters long.");
        }

        try
        {
            var client = await _clientFactory.GetClientAsync();
            AttachAuthListener(client);

            SignUpOptions? options = null;
            var cleanDisplayName = displayName?.Trim();
            if (!string.IsNullOrWhiteSpace(cleanDisplayName))
            {
                options = new SignUpOptions
                {
                    Data = new Dictionary<string, object>
                    {
                        ["display_name"] = cleanDisplayName
                    }
                };
            }

            var signUpState = await client.Auth.SignUpAsync(
                Constants.SignUpType.Email,
                cleanEmail,
                password,
                options);
            var session = signUpState?.Session;
            if (session?.User is not null && !string.IsNullOrWhiteSpace(session.AccessToken))
            {
                await ApplyAuthenticatedSessionAsync(client, session);
                _hydrated = true;
                IsInitialized = true;
                NotifyChanged();
                return new AuthResult(true, RequiresEmailConfirmation: false);
            }

            return new AuthResult(true, RequiresEmailConfirmation: true);
        }
        catch (GotrueException ex)
        {
            return new AuthResult(false, ErrorMessage: MapAuthError(ex, isSignUp: true));
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Unexpected sign-up failure");
            return new AuthResult(false, ErrorMessage: "Could not complete registration. Please try again.");
        }
    }

    public async Task SignOutAsync()
    {
        try
        {
            if (_clientFactory.IsConfigured)
            {
                var client = await _clientFactory.GetClientAsync();
                await client.Auth.SignOut(Constants.SignOutScope.Local);
            }
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "Remote local sign-out raised a non-fatal error.");
        }

        await TryDeleteStoredSessionAsync();
        ClearInMemoryState();
        NotifyChanged();
    }

    public async Task RefreshProfileAsync()
    {
        if (UserId is null || !_clientFactory.IsConfigured)
        {
            return;
        }

        var client = await _clientFactory.GetClientAsync();
        CurrentProfile = await FetchProfileAsync(client, UserId.Value, Email);
        NotifyChanged();
    }

    private async Task ApplyAuthenticatedSessionAsync(global::Supabase.Client client, Session session)
    {
        var parsedUserId = Guid.TryParse(session.User?.Id, out var uid) ? uid : Guid.Empty;
        if (parsedUserId == Guid.Empty)
        {
            throw new InvalidOperationException("Supabase session user ID was missing or malformed.");
        }

        UserId = parsedUserId;
        Email = session.User?.Email;

        await PersistTokensAsync(session.AccessToken, session.RefreshToken);
        CurrentProfile = await FetchProfileAsync(client, parsedUserId, Email);
    }

    private async Task<ProfileRecord> FetchProfileAsync(global::Supabase.Client client, Guid userId, string? fallbackEmail)
    {
        try
        {
            var profile = await client
                .From<ProfileRecord>()
                .Filter("id", Supabase.Postgrest.Constants.Operator.Equals, userId.ToString())
                .Single();

            if (profile is not null)
            {
                return profile;
            }
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "Falling back to session metadata for user profile {UserId}", userId);
        }

        return new ProfileRecord
        {
            Id = userId,
            Email = fallbackEmail,
            Role = "user",
            CreatedAt = DateTimeOffset.UtcNow
        };
    }

    private void AttachAuthListener(global::Supabase.Client client)
    {
        if (_listenerAttached && ReferenceEquals(_attachedClient, client))
        {
            return;
        }

        _attachedClient = client;
        _listenerAttached = true;
        client.Auth.AddStateChangedListener(HandleSupabaseAuthEvent);
    }

    private void HandleSupabaseAuthEvent(
        Supabase.Gotrue.Interfaces.IGotrueClient<User, Session> sender,
        Constants.AuthState changed)
    {
        if (changed == Constants.AuthState.TokenRefreshed)
        {
            var session = sender.CurrentSession;
            if (session is not null
                && !string.IsNullOrWhiteSpace(session.AccessToken)
                && !string.IsNullOrWhiteSpace(session.RefreshToken))
            {
                _ = PersistTokensAsync(session.AccessToken, session.RefreshToken);
            }
        }
        else if (changed == Constants.AuthState.SignedOut)
        {
            ClearInMemoryState();
            _ = TryDeleteStoredSessionAsync();
            NotifyChanged();
        }
    }

    private async Task PersistTokensAsync(string? accessToken, string? refreshToken)
    {
        if (string.IsNullOrWhiteSpace(accessToken) || string.IsNullOrWhiteSpace(refreshToken))
        {
            return;
        }

        try
        {
            await _protectedStorage.SetAsync(StorageKey, new StoredSupabaseSession(accessToken, refreshToken));
        }
        catch (Exception ex) when (ex is InvalidOperationException or JSDisconnectedException)
        {
            // Expected during prerender or circuit disconnect.
        }
    }

    private async Task TryDeleteStoredSessionAsync()
    {
        try
        {
            await _protectedStorage.DeleteAsync(StorageKey);
        }
        catch (Exception ex) when (ex is InvalidOperationException or JSDisconnectedException)
        {
            // Ignore during prerender or disconnect.
        }
    }

    private void ClearInMemoryState()
    {
        UserId = null;
        Email = null;
        CurrentProfile = null;
    }

    private void NotifyChanged()
    {
        SessionChanged?.Invoke();
    }

    private static string MapAuthError(GotrueException ex, bool isSignUp)
    {
        var raw = string.Join(" ", new[] { ex.Message, ex.Content }).ToLowerInvariant();

        if (raw.Contains("invalid login credentials") || raw.Contains("invalid_credentials"))
        {
            return "Incorrect email or password.";
        }

        if (raw.Contains("email not confirmed") || raw.Contains("email_not_confirmed"))
        {
            return "Please confirm your email address using the link sent to your inbox before signing in.";
        }

        if (raw.Contains("user already registered") || raw.Contains("user_already_exists"))
        {
            return "An account with this email already exists. Try signing in instead.";
        }

        if (raw.Contains("password should be at least") || raw.Contains("weak_password"))
        {
            return "Password does not meet minimum length requirements (at least 8 characters).";
        }

        if (raw.Contains("rate limit") || raw.Contains("over_email_send_rate_limit") || ex.StatusCode == 429)
        {
            return "Too many attempts right now. Please wait a moment and try again.";
        }

        if (raw.Contains("invalid format") || raw.Contains("unable to validate email") || raw.Contains("email_address_invalid") || raw.Contains("is invalid"))
        {
            return "Please enter a valid email address (reserved test domains are not accepted).";
        }

        return isSignUp
            ? "Could not create your account. Check your details and try again."
            : "Could not sign in. Check your credentials and try again.";
    }

    public void Dispose()
    {
        if (_attachedClient is not null)
        {
            try
            {
                _attachedClient.Auth.RemoveStateChangedListener(HandleSupabaseAuthEvent);
            }
            catch
            {
                // Ignore during shutdown.
            }
        }

        _initLock.Dispose();
    }
}
