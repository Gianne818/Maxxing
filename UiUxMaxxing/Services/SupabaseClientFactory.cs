using Microsoft.Extensions.Options;
using UiUxMaxxing.Models;

namespace UiUxMaxxing.Services;

/// <summary>
/// Provides a scoped, lazily initialized Supabase client per Blazor circuit so
/// user auth sessions and tokens never cross between concurrent circuits.
/// </summary>
public sealed class SupabaseClientFactory : IDisposable
{
    private readonly SupabaseOptions _options;
    private readonly SemaphoreSlim _initLock = new(1, 1);
    private global::Supabase.Client? _client;
    private bool _initialized;

    public SupabaseClientFactory(IOptions<SupabaseOptions> options)
    {
        _options = options.Value;
    }

    public bool IsConfigured => _options.IsConfigured;

    public async Task<global::Supabase.Client> GetClientAsync(CancellationToken cancellationToken = default)
    {
        if (!_options.IsConfigured)
        {
            throw new InvalidOperationException(
                "Supabase is not configured. Ensure SUPABASE_URL and SUPABASE_PUBLISHABLE_KEY are present in .env.");
        }

        if (_initialized && _client is not null)
        {
            return _client;
        }

        await _initLock.WaitAsync(cancellationToken);
        try
        {
            if (_initialized && _client is not null)
            {
                return _client;
            }

            var sdkOptions = new global::Supabase.SupabaseOptions
            {
                AutoRefreshToken = true,
                AutoConnectRealtime = false
            };

            _client = new global::Supabase.Client(
                _options.NormalizedUrl,
                _options.PublishableKey,
                sdkOptions);

            await _client.InitializeAsync();
            _initialized = true;
            return _client;
        }
        finally
        {
            _initLock.Release();
        }
    }

    public void Dispose()
    {
        _initLock.Dispose();
    }
}
