using System.ComponentModel.DataAnnotations;

namespace EventEase.Models;

public class Registration
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Range(1, int.MaxValue, ErrorMessage = "Please select an event.")]
    public int EventId { get; set; }

    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Full name must be between 2 and 100 characters.")]
    [RegularExpression(@"^[\p{L}][\p{L}\s'.-]*$",
        ErrorMessage = "Full name can only contain letters, spaces, apostrophes, periods and hyphens.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(254)]
    public string Email { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Please enter a valid phone number.")]
    [StringLength(20)]
    public string? Phone { get; set; }

    [Range(1, 10, ErrorMessage = "You can register 1 to 10 attendees.")]
    public int Attendees { get; set; } = 1;

    [Range(typeof(bool), "true", "true", ErrorMessage = "You must accept the event terms to register.")]
    public bool AcceptTerms { get; set; }

    public DateTime RegisteredAt { get; set; }

    /// <summary>Set by the attendance tracker when the attendee arrives.</summary>
    public bool CheckedIn { get; set; }

    public DateTime? CheckedInAt { get; set; }
}
