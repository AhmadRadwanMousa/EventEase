using EventEase.Models;

namespace EventEase.Services;

public class EventService
{
    private readonly List<Event> _events = new()
    {
        new Event { Id = 1, Name = "Tech Innovators Summit", Date = new DateTime(2026, 9, 14, 9, 0, 0), Location = "Dubai World Trade Centre" },
        new Event { Id = 2, Name = "Blazor Developers Meetup", Date = new DateTime(2026, 9, 27, 18, 30, 0), Location = "Sharjah Innovation Park" },
        new Event { Id = 3, Name = "Cloud Architecture Workshop", Date = new DateTime(2026, 10, 5, 10, 0, 0), Location = "Abu Dhabi Convention Hall" },
        new Event { Id = 4, Name = "AI in Education Conference", Date = new DateTime(2026, 10, 19, 8, 45, 0), Location = "Khorfakkan University Auditorium" },
        new Event { Id = 5, Name = "Startup Pitch Night", Date = new DateTime(2026, 11, 3, 19, 0, 0), Location = "Fujairah Business Hub" },
        new Event { Id = 6, Name = "Cybersecurity Bootcamp", Date = new DateTime(2026, 11, 21, 9, 30, 0), Location = "Al Ain Technology Center" }
    };

    public IReadOnlyList<Event> GetEvents() => _events;

    public Event? GetEventById(int id) => _events.FirstOrDefault(e => e.Id == id);
}
