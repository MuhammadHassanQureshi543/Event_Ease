namespace EventEase.Models;

public record Attendee(string FullName, string Email, bool CheckedIn = false);
