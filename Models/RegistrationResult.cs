namespace EventEase.Models;

/// <summary>Which form field a registration error belongs to, so it can be shown next to it.</summary>
public enum RegistrationErrorField
{
    None,
    EventId,
    Email,
    Attendees
}

public record RegistrationResult(bool Success, string? Error = null, RegistrationErrorField Field = RegistrationErrorField.None)
{
    public static RegistrationResult Ok() => new(true);

    public static RegistrationResult Fail(string error, RegistrationErrorField field = RegistrationErrorField.None) =>
        new(false, error, field);
}
