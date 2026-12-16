using EventEase.Models;

namespace EventEase.Services;

/// <summary>In-memory event store shared by all users. Returns copies so edits only apply on save.</summary>
public class EventService
{
    private readonly object _gate = new();
    private readonly List<EventItem> _events =
    [
        new() { Id = 1, Name = "Tech Innovators Summit", Date = new(2027, 2, 12), Location = "Karachi Expo Centre" },
        new() { Id = 2, Name = "Annual Company Gala", Date = new(2027, 3, 5), Location = "Lahore" },
        new() { Id = 3, Name = "Developer Meetup", Date = new(2027, 4, 18), Location = "Islamabad" },
    ];

    public IReadOnlyList<EventItem> GetAll()
    {
        lock (_gate) return _events.OrderBy(e => e.Date).Select(e => e.Copy()).ToList();
    }

    public EventItem? Find(int id)
    {
        lock (_gate) return _events.FirstOrDefault(e => e.Id == id)?.Copy();
    }

    public void Update(EventItem item)
    {
        lock (_gate)
        {
            var index = _events.FindIndex(e => e.Id == item.Id);
            if (index >= 0) _events[index] = item.Copy();
        }
    }
}
