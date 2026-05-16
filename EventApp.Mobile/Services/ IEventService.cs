using EventApp.Shared.Models;

namespace EventApp.Mobile.Services
{
    public interface IEventService
    {
        Task<List<Event>> GetEventsAsync();
        Task<Event?> GetEventByIdAsync(int id);
        Task<bool> CreateEventAsync(Event newEvent);
        Task<bool> UpdateEventAsync(Event updatedEvent);
        Task<bool> DeleteEventAsync(int id);
        Task<List<Event>> SearchEventsAsync(string keyword);
        Task<List<Event>> FilterByTypeAsync(string eventType);
        Task<List<Event>> FilterByDateAsync(DateTime date);
    }
}