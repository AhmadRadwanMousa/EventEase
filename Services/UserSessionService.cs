using EventEase.Models;

namespace EventEase.Services;

public class UserSessionService
{
    private readonly List<Event> _registeredEvents = new();

    public string? UserName { get; private set; }

    public string? UserEmail { get; private set; }

    public IReadOnlyList<Event> RegisteredEvents => _registeredEvents;

    public bool IsRegistered(int eventId) => _registeredEvents.Any(e => e.Id == eventId);

    public void RegisterForEvent(string name, string email, Event selectedEvent)
    {
        UserName = name;
        UserEmail = email;

        if (!IsRegistered(selectedEvent.Id))
        {
            _registeredEvents.Add(selectedEvent);
        }
    }
}
