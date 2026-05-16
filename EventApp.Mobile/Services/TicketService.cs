using EventApp.Shared.Models;
using System.Net.Http.Json;

namespace EventApp.Mobile.Services
{
    public class TicketService : ITicketService
    {
        private readonly HttpClient _httpClient;

        public TicketService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> PurchaseTicketAsync(Ticket ticket)
        {
            var response = await _httpClient.PostAsJsonAsync("api/tickets", ticket);
            return response.IsSuccessStatusCode;
        }

        public async Task<List<Ticket>> GetUserTicketsAsync(int userId)
        {
            var result = await _httpClient.GetFromJsonAsync<List<Ticket>>($"api/tickets/user/{userId}");
            return result ?? new List<Ticket>();
        }
    }
}