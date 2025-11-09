using System.Collections.Concurrent;
using EventEaseBlazor.Models;

namespace EventEaseBlazor.Services;

public class EventService
{
  private readonly ConcurrentDictionary<int, Event> _events = new();
  private readonly ConcurrentDictionary<int, Register> _registers = new();

  private int _nextEventId = 1;
  private int _nextRegisterId = 1;

  public EventService()
  {
    AddEvent(new Event
    {
      Name = "Blazor Server Conference 2026",
      Date = DateTime.Now.AddDays(60),
      Location = ".Net Center",
      Description = "Blazor Server .Net annual conference",
      AttendanceTracker = 150,
    });

    AddEvent(new Event
    {
      Name = "Blazor WASM Conference 2026",
      Date = DateTime.Now.AddDays(65),
      Location = ".Net Center",
      Description = "Blazor WASM .Net annual conference",
      AttendanceTracker = 200,
    });
  }


  public IEnumerable<Event> GetEvents() => _events.Values.OrderBy(e => e.Date);
  public Event? GetEvent(int id) => _events.TryGetValue(id, out var @event) ? @event : null;

  public void AddEvent(Event @event)
  {
    @event.Id = _nextEventId++;
    _events[@event.Id] = @event;
  }

  public IEnumerable<Register> GetRegistrations(int eventId) => _registers.Where(r => r.Value.EventId == eventId).Select(r => r.Value);

  public void RegisterForEvent(Register register)
  {
    register.Id = _nextRegisterId++;
    _registers[register.Id] = register;

    if (_events.TryGetValue(register.EventId, out var @event))
    {
      @event.AttendanceTracker--;
    }
  }
}