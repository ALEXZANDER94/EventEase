using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;

namespace EventEase.Services;

/// <summary>
/// Small wrapper over the browser's localStorage / sessionStorage.
/// Every call is defensive: storage can be full, disabled (private mode) or hold
/// corrupt JSON, and none of that should crash the app; it just falls back to defaults.
/// </summary>
public class BrowserStorage(IJSRuntime js, ILogger<BrowserStorage> logger)
{
    public Task<T?> GetLocalAsync<T>(string key) => GetAsync<T>("localStorage", key);
    public Task SetLocalAsync<T>(string key, T value) => SetAsync("localStorage", key, value);

    public Task<T?> GetSessionAsync<T>(string key) => GetAsync<T>("sessionStorage", key);
    public Task SetSessionAsync<T>(string key, T value) => SetAsync("sessionStorage", key, value);
    public Task RemoveSessionAsync(string key) => RemoveAsync("sessionStorage", key);

    private async Task<T?> GetAsync<T>(string store, string key)
    {
        try
        {
            var json = await js.InvokeAsync<string?>($"{store}.getItem", key);
            return string.IsNullOrEmpty(json) ? default : JsonSerializer.Deserialize<T>(json);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Could not read '{Key}' from {Store}; using defaults.", key, store);
            return default;
        }
    }

    private async Task SetAsync<T>(string store, string key, T value)
    {
        try
        {
            await js.InvokeVoidAsync($"{store}.setItem", key, JsonSerializer.Serialize(value));
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Could not write '{Key}' to {Store}.", key, store);
        }
    }

    private async Task RemoveAsync(string store, string key)
    {
        try
        {
            await js.InvokeVoidAsync($"{store}.removeItem", key);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Could not remove '{Key}' from {Store}.", key, store);
        }
    }
}
