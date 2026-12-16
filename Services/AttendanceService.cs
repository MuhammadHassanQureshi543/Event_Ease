using EventEase.Models;

namespace EventEase.Services;

/// <summary>Tracks who registered for each event and who has checked in.</summary>
public class AttendanceService
{
    private readonly object _gate = new();
    private readonly Dictionary<int, List<Attendee>> _attendees = new();

    public IReadOnlyList<Attendee> For(int eventId)
    {
        lock (_gate) return _attendees.TryGetValue(eventId, out var list) ? list.ToList() : [];
    }

    /// <returns>False if this email is already registered for the event.</returns>
    public bool TryRegister(int eventId, string fullName, string email)
    {
        lock (_gate)
        {
            if (!_attendees.TryGetValue(eventId, out var list))
                _attendees[eventId] = list = [];

            if (list.Any(a => a.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
                return false;

            list.Add(new Attendee(fullName, email));
            return true;
        }
    }

    public void SetCheckedIn(int eventId, string email, bool checkedIn)
    {
        lock (_gate)
        {
            if (!_attendees.TryGetValue(eventId, out var list)) return;
            var index = list.FindIndex(a => a.Email == email);
            if (index >= 0) list[index] = list[index] with { CheckedIn = checkedIn };
        }
    }
}
