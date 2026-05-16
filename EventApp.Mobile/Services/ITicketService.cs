using EventApp.Shared.Models;

namespace EventApp.Mobile.Services
{
    public interface ITicketService
    {
        Task<bool> PurchaseTicketAsync(Ticket ticket);
        Task<List<Ticket>> GetUserTicketsAsync(int userId);
    }
}