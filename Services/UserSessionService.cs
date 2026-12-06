using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;

namespace EventEase.Services;

/// <summary>What we remember about the current browser session.</summary>
public class UserSession
{
    public Guid SessionId { get; set; } = Guid.NewGuid();
    public DateTime StartedAt { get; set; } = DateTime.Now;
    public DateTime LastActiveAt { get; set; } = DateTime.Now;
    public string? UserName { get; set; }
    public string? Email { get; set; }
    public int PageViews { get; set; }
    public List<PageVisit> RecentPages { get; set; } = [];
    public List<Guid> RegistrationIds { get; set; } = [];
}

public record PageVisit(string Path, DateTime VisitedAt);

/// <summary>
/// Tracks the user across pages for the life of the browser tab: who they are
/// (remembered from their first registration and used to prefill the form),
/// which pages they visited, and which registrations they made.
/// State is kept in sessionStorage, so it survives reloads but ends when the tab closes.
/// </summary>
public sealed class UserSessionService(BrowserStorage storage, NavigationManager navigation) : IDisposable
{
    private const string SessionKey = "eventease.session";
    private const int MaxRecentPages = 10;

    public UserSession Session { get; private set; } = new();

    public bool IsIdentified => !string.IsNullOrWhiteSpace(Session.UserName);

    /// <summary>Raised when session state changes, so the header and session page can refresh.</summary>
    public event Action? OnChange;

    public async Task InitializeAsync()
    {
        Session = await storage.GetSessionAsync<UserSession>(SessionKey) ?? new UserSession();
        navigation.LocationChanged += HandleLocationChanged;
        await TrackPageAsync(navigation.Uri);
    }

    public async Task SetUserAsync(string userName, string email)
    {
        Session.UserName = userName.Trim();
        Session.Email = email.Trim();
        await SaveAsync();
    }

    public async Task AddRegistrationAsync(Guid registrationId)
    {
        if (!Session.RegistrationIds.Contains(registrationId))
            Session.RegistrationIds.Add(registrationId);
        await SaveAsync();
    }

    public async Task RemoveRegistrationAsync(Guid registrationId)
    {
        Session.RegistrationIds.Remove(registrationId);
        await SaveAsync();
    }

    /// <summary>Ends the session and starts a fresh, anonymous one.</summary>
    public async Task ResetAsync()
    {
        await storage.RemoveSessionAsync(SessionKey);
        Session = new UserSession();
        await SaveAsync();
    }

    private async void HandleLocationChanged(object? sender, LocationChangedEventArgs e)
    {
        // async void is required for an event handler, so never let an exception escape.
        try
        {
            await TrackPageAsync(e.Location);
        }
        catch
        {
            // Page tracking is best effort and must never break navigation.
        }
    }

    private async Task TrackPageAsync(string uri)
    {
        var path = "/" + navigation.ToBaseRelativePath(uri).Split('?', '#')[0];
        Session.PageViews++;
        Session.RecentPages.Insert(0, new PageVisit(path, DateTime.Now));
        if (Session.RecentPages.Count > MaxRecentPages)
            Session.RecentPages.RemoveRange(MaxRecentPages, Session.RecentPages.Count - MaxRecentPages);
        await SaveAsync();
    }

    private async Task SaveAsync()
    {
        Session.LastActiveAt = DateTime.Now;
        await storage.SetSessionAsync(SessionKey, Session);
        OnChange?.Invoke();
    }

    public void Dispose() => navigation.LocationChanged -= HandleLocationChanged;
}
