using System.ComponentModel.DataAnnotations;
namespace MyBlazorApp.Models;

public class EventCardModel
{
    public Guid Id { get; set; }
    [Required(ErrorMessage = "Name is required")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Date is required")]
    public DateTime Date { get; set; } = DateTime.Now;

    [Required(ErrorMessage = "Location is required")]
    public string Location { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required")]
    public string Description { get; set; } = string.Empty;

    public int AttendeeCount => Attendees.Count;

    public List<string> Attendees { get; private set; } = new();

    public bool AddAttendee(string name)
    {
        if (!Attendees.Contains(name))
        {
            Attendees.Add(name);
            return true;
        }
        return false;
    }

    public bool RemoveAttendee(string name)
        {
            return Attendees.Remove(name);
        }
}