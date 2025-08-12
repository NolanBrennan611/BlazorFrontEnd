using System.Collections.Generic;
using MyBlazorApp.Models;

namespace MyBlazorApp.Services
{
    public class EventService
    {
        public List<EventCardModel> Events { get; private set; } = new();

        public EventService()
        {
            // Preload some fake events
            Events.AddRange(
            [
                new EventCardModel
                {
                    Id = Guid.NewGuid(),
                    Name = "Tech Innovators Conference",
                    Description = "A gathering of the brightest minds in technology and innovation.",
                    Date = DateTime.Now.AddDays(10),
                    Location = "Toronto, ON"
                },
                new EventCardModel
                {
                    Id = Guid.NewGuid(),
                    Name = "Community Job Fair",
                    Description = "Meet potential employers and discover career opportunities in your community.",
                    Date = DateTime.Now.AddDays(20),
                    Location = "Vancouver, BC"
                },
                new EventCardModel
                {
                    Id = Guid.NewGuid(),
                    Name = "Startup Pitch Night",
                    Description = "Local startups pitch their ideas to investors and the public.",
                    Date = DateTime.Now.AddDays(30),
                    Location = "Calgary, AB"
                }
            ]);
        }

        public void AddEvent(EventCardModel newEvent)
        {
            Events.Add(newEvent);
        }

        public bool AddAttendee(Guid eventId, string attendeeName)
        {
            var ev = Events.FirstOrDefault(e => e.Id == eventId);
            return ev?.AddAttendee(attendeeName) ?? false;
        }

        public bool RemoveAttendee(Guid eventId, string attendeeName)
        {
            var ev = Events.FirstOrDefault(e => e.Id == eventId);
            return ev?.RemoveAttendee(attendeeName) ?? false;
        }
    }
}
