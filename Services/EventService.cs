using EventEase.Models;

namespace EventEase.Services;

/// <summary>
/// In-memory mock data store. Registered as a singleton so edits made on one
/// page (e.g. the details page) are visible on the others for the session.
/// </summary>
public class EventService
{
    private readonly List<EventItem> _events =
    [
        new()
        {
            Id = 1,
            Name = "Tech Innovators Summit",
            Date = new DateTime(2027, 1, 14),
            Location = "San Francisco, CA",
            Description = "A day of keynotes and workshops on emerging technology."
        },
        new()
        {
            Id = 2,
            Name = "Corporate Leadership Retreat",
            Date = new DateTime(2027, 2, 3),
            Location = "Aspen, CO",
            Description = "Strategy sessions and team-building for senior leaders."
        },
        new()
        {
            Id = 3,
            Name = "Spring Networking Mixer",
            Date = new DateTime(2027, 3, 21),
            Location = "Chicago, IL",
            Description = "An evening of networking with local professionals."
        },
        new()
        {
            Id = 4,
            Name = "Annual Charity Gala",
            Date = new DateTime(2027, 4, 10),
            Location = "New York, NY",
            Description = "Black-tie dinner and auction supporting local charities."
        }
    ];

    private readonly List<Registration> _registrations = [];

    public IReadOnlyList<EventItem> GetEvents() => _events;

    public EventItem? GetEvent(int id) => _events.FirstOrDefault(e => e.Id == id);

    public void Register(Registration registration) => _registrations.Add(registration);

    public int GetRegistrationCount(int eventId) =>
        _registrations.Where(r => r.EventId == eventId).Sum(r => r.Attendees);
}
