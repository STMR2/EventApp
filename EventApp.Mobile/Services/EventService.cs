using EventApp.Shared.Models;
using System.Net.Http.Json;

namespace EventApp.Mobile.Services
{
    public class EventService : IEventService
    {
        private readonly HttpClient _httpClient;

        public EventService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Event>> GetEventsAsync()
        {
            var result = await _httpClient.GetFromJsonAsync<List<Event>>("api/events");
            return result ?? new List<Event>();
        }

        public async Task<Event?> GetEventByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<Event>($"api/events/{id}");
        }

        public async Task<bool> CreateEventAsync(Event newEvent)
        {
            var response = await _httpClient.PostAsJsonAsync("api/events", newEvent);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateEventAsync(Event updatedEvent)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/events/{updatedEvent.Id}", updatedEvent);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteEventAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/events/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<Event>> SearchEventsAsync(string keyword)
        {
            var result = await _httpClient.GetFromJsonAsync<List<Event>>($"api/events/search?keyword={keyword}");
            return result ?? new List<Event>();
        }

        public async Task<List<Event>> FilterByTypeAsync(string eventType)
        {
            var result = await _httpClient.GetFromJsonAsync<List<Event>>($"api/events/filter/type?type={eventType}");
            return result ?? new List<Event>();
        }

        public async Task<List<Event>> FilterByDateAsync(DateTime date)
        {
            var result = await _httpClient.GetFromJsonAsync<List<Event>>($"api/events/filter/date?date={date:yyyy-MM-dd}");
            return result ?? new List<Event>();
        }
    }
}