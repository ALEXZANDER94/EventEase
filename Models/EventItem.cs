namespace EventEase.Models;

public class EventItem
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime Date { get; set; } = DateTime.Today;
    public string Location { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    /// <summary>Maximum number of attendees (seats) for the event.</summary>
    public int Capacity { get; set; } = 50;

    public bool IsPast => Date.Date < DateTime.Today;
}
