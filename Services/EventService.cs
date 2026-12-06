using EventEase.Models;

namespace EventEase.Services;

/// <summary>
/// Mock data store for events, registrations and attendance.
/// Registered as a singleton so every page shares the same state. Registrations
/// and check-ins are saved to localStorage so they survive a page reload.
/// </summary>
public class EventService(BrowserStorage storage)
{
    private const string RegistrationsKey = "eventease.registrations";

    private readonly List<EventItem> _events =
    [
        new()
        {
            Id = 1,
            Name = "Fall Product Launch",
            Date = new DateTime(2026, 11, 20),
            Location = "Seattle, WA",
            Description = "Unveiling of this year's product line, with live demos.",
            Capacity = 40
        },
        new()
        {
            Id = 2,
            Name = "Tech Innovators Summit",
            Date = new DateTime(2027, 1, 14),
            Location = "San Francisco, CA",
            Description = "A day of keynotes and workshops on emerging technology.",
            Capacity = 120
        },
        new()
        {
            Id = 3,
            Name = "Corporate Leadership Retreat",
            Date = new DateTime(2027, 2, 3),
            Location = "Aspen, CO",
            Description = "Strategy sessions and team-building for senior leaders.",
            Capacity = 25
        },
        new()
        {
            Id = 4,
            Name = "Spring Networking Mixer",
            Date = new DateTime(2027, 3, 21),
            Location = "Chicago, IL",
            Description = "An evening of networking with local professionals.",
            Capacity = 80
        },
        new()
        {
            Id = 5,
            Name = "Annual Charity Gala",
            Date = new DateTime(2027, 4, 10),
            Location = "New York, NY",
            Description = "Black-tie dinner and auction supporting local charities.",
            Capacity = 200
        }
    ];

    // O(1) lookups by id instead of scanning the list on every render.
    private readonly Dictionary<int, EventItem> _eventsById = new();
    private List<Registration> _registrations = [];
    private bool _initialized;

    /// <summary>Raised whenever registrations or check-ins change, so open pages can refresh.</summary>
    public event Action? OnChange;

    public async Task InitializeAsync()
    {
        if (_initialized) return;

        foreach (var e in _events) _eventsById[e.Id] = e;

        var saved = await storage.GetLocalAsync<List<Registration>>(RegistrationsKey);
        // Ignore saved registrations that point at events which no longer exist.
        _registrations = saved?.Where(r => _eventsById.ContainsKey(r.EventId)).ToList() ?? SeedRegistrations();

        _initialized = true;
    }

    public IReadOnlyList<EventItem> GetEvents() => _events;

    public EventItem? GetEvent(int id) => _eventsById.GetValueOrDefault(id);

    public IReadOnlyList<Registration> GetRegistrations(int eventId) =>
        _registrations.Where(r => r.EventId == eventId).OrderBy(r => r.FullName).ToList();

    public Registration? GetRegistration(Guid id) => _registrations.FirstOrDefault(r => r.Id == id);

    public int GetRegistrationCount(int eventId) =>
        _registrations.Where(r => r.EventId == eventId).Sum(r => r.Attendees);

    public int GetCheckedInCount(int eventId) =>
        _registrations.Where(r => r.EventId == eventId && r.CheckedIn).Sum(r => r.Attendees);

    public int GetSeatsRemaining(int eventId) =>
        GetEvent(eventId) is { } e ? Math.Max(0, e.Capacity - GetRegistrationCount(eventId)) : 0;

    /// <summary>
    /// Checks the business rules that attributes on the form can't express:
    /// the event exists, isn't in the past, has room, and this email isn't already registered.
    /// </summary>
    public async Task<RegistrationResult> RegisterAsync(Registration registration)
    {
        var evt = GetEvent(registration.EventId);
        if (evt is null)
            return RegistrationResult.Fail("The selected event no longer exists.", RegistrationErrorField.EventId);

        if (evt.IsPast)
            return RegistrationResult.Fail("Registration is closed: this event has already taken place.", RegistrationErrorField.EventId);

        var email = registration.Email.Trim();
        if (_registrations.Any(r => r.EventId == evt.Id && string.Equals(r.Email, email, StringComparison.OrdinalIgnoreCase)))
            return RegistrationResult.Fail("This email is already registered for this event.", RegistrationErrorField.Email);

        var remaining = GetSeatsRemaining(evt.Id);
        if (remaining == 0)
            return RegistrationResult.Fail("Sorry, this event is sold out.", RegistrationErrorField.EventId);
        if (registration.Attendees > remaining)
            return RegistrationResult.Fail($"Only {remaining} seat{(remaining == 1 ? "" : "s")} left for this event.", RegistrationErrorField.Attendees);

        // Store a copy so later edits to the form object don't change the saved record.
        _registrations.Add(new Registration
        {
            Id = registration.Id,
            EventId = evt.Id,
            FullName = registration.FullName.Trim(),
            Email = email,
            Phone = string.IsNullOrWhiteSpace(registration.Phone) ? null : registration.Phone.Trim(),
            Attendees = registration.Attendees,
            AcceptTerms = registration.AcceptTerms,
            RegisteredAt = DateTime.Now
        });

        await SaveAsync();
        return RegistrationResult.Ok();
    }

    public async Task SetCheckedInAsync(Guid registrationId, bool checkedIn)
    {
        var reg = GetRegistration(registrationId);
        if (reg is null || reg.CheckedIn == checkedIn) return;

        reg.CheckedIn = checkedIn;
        reg.CheckedInAt = checkedIn ? DateTime.Now : null;
        await SaveAsync();
    }

    public async Task CancelRegistrationAsync(Guid registrationId)
    {
        if (_registrations.RemoveAll(r => r.Id == registrationId) > 0)
            await SaveAsync();
    }

    /// <summary>Clears saved data and restores the original mock registrations.</summary>
    public async Task ResetDemoDataAsync()
    {
        _registrations = SeedRegistrations();
        await SaveAsync();
    }

    private async Task SaveAsync()
    {
        await storage.SetLocalAsync(RegistrationsKey, _registrations);
        OnChange?.Invoke();
    }

    private static List<Registration> SeedRegistrations()
    {
        string[] names =
        [
            "Ava Thompson", "Liam Carter", "Sofia Nguyen", "Noah Patel", "Mia Rodriguez",
            "Ethan Brooks", "Isabella Kim", "Lucas Martin", "Amelia Chen", "Mason Rivera",
            "Harper Lewis", "Elijah Scott", "Evelyn Adams", "James Walker", "Aria Johnson"
        ];

        // (eventId, how many registrations, how many of them checked in)
        (int EventId, int Count, int CheckedIn)[] plan = [(1, 14, 11), (2, 9, 0), (3, 6, 0), (4, 4, 0), (5, 12, 0)];

        var list = new List<Registration>();
        foreach (var (eventId, count, checkedIn) in plan)
        {
            for (var i = 0; i < count; i++)
            {
                var name = names[(i + eventId) % names.Length];
                list.Add(new Registration
                {
                    EventId = eventId,
                    FullName = name,
                    Email = $"{name.Replace(' ', '.').ToLowerInvariant()}{eventId}@example.com",
                    Attendees = 1 + (i % 3 == 0 ? 1 : 0),
                    AcceptTerms = true,
                    RegisteredAt = DateTime.Today.AddDays(-(count - i)),
                    CheckedIn = i < checkedIn,
                    CheckedInAt = i < checkedIn ? new DateTime(2026, 11, 20, 9, i, 0) : null
                });
            }
        }
        return list;
    }
}
