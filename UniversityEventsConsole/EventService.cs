namespace UniversityEventsConsole;

public class EventService
{
    private readonly List<Event> _events = new();
    private readonly EventLogger _logger;
    private int _nextId = 1;

    public EventService(EventLogger logger)
    {
        _logger = logger;
    }

    public void ValidateEventData(string name, DateTime eventDate, int maxParticipants)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidEventException("Tedbirin adi bos ola bilmez.");
        }

        if (maxParticipants <= 0)
        {
            throw new InvalidEventException("Maksimum istirakci sayi 0-dan boyuk olmalidir.");
        }

        if (eventDate.Date < DateTime.Today)
        {
            throw new InvalidEventException("Tedbirin tarixi kecmis tarix ola bilmez.");
        }
    }

    public Event AddEvent(string name, DateTime eventDate, int maxParticipants)
    {
        ValidateEventData(name, eventDate, maxParticipants);

        var newEvent = new Event
        {
            Id = _nextId++,
            Name = name.Trim(),
            EventDate = eventDate,
            MaxParticipants = maxParticipants
        };

        _events.Add(newEvent);
        return newEvent;
    }

    public List<Event> GetAllEvents()
    {
        return _events.ToList();
    }

    public Event GetEventById(int id)
    {
        var found = _events.FirstOrDefault(e => e.Id == id);
        if (found is null)
        {
            throw new KeyNotFoundException($"ID={id} olan tedbir tapilmadi.");
        }

        return found;
    }
}