using System.ComponentModel.DataAnnotations;

namespace EventEase.Models;

public class EventItem
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Event name is required.")]
    [StringLength(80, MinimumLength = 3, ErrorMessage = "Name must be 3 to 80 characters.")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Date is required.")]
    public DateOnly? Date { get; set; }

    [Required(ErrorMessage = "Location is required.")]
    [StringLength(100, ErrorMessage = "Location must be 100 characters or fewer.")]
    public string Location { get; set; } = "";

    public EventItem Copy() => (EventItem)MemberwiseClone();
}
