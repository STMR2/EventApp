using EventApp.Mobile.Services;
using EventApp.Shared.Models;

namespace EventApp.Mobile.Pages
{
    [QueryProperty(nameof(EventId), "eventId")]
    public partial class TicketPurchasePage : ContentPage
    {
        private readonly IEventService _eventService;
        private readonly ITicketService _ticketService;
        private readonly IUserService _userService;
        private Event? _currentEvent;

        public string EventId { get; set; } = "";

        public TicketPurchasePage(IEventService eventService, ITicketService ticketService, IUserService userService)
        {
            InitializeComponent();
            _eventService = eventService;
            _ticketService = ticketService;
            _userService = userService;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (int.TryParse(EventId, out int id))
            {
                _currentEvent = await _eventService.GetEventByIdAsync(id);
                if (_currentEvent != null)
                {
                    EventTitleLabel.Text = _currentEvent.Title;
                    UnitPriceLabel.Text = _currentEvent.TicketPrice == 0
                        ? "Ücretsiz"
                        : $"₺{_currentEvent.TicketPrice:F2}";
                    UpdateTotal();
                }
            }
        }

        private void OnQuantityChanged(object sender, ValueChangedEventArgs e)
        {
            int quantity = (int)Math.Round(e.NewValue);
            QuantitySlider.Value = quantity;
            QuantityLabel.Text = quantity.ToString();
            UpdateTotal();
        }

        private void UpdateTotal()
        {
            if (_currentEvent == null) return;
            int quantity = (int)QuantitySlider.Value;
            decimal total = _currentEvent.TicketPrice * quantity;
            TotalPriceLabel.Text = total == 0 ? "Ücretsiz" : $"₺{total:F2}";
        }

        private async void OnPurchaseClicked(object sender, EventArgs e)
        {
            ErrorLabel.IsVisible = false;

            if (_currentEvent == null) return;

            var user = await _userService.GetCurrentUserAsync();
            if (user == null)
            {
                ErrorLabel.Text = "Kullanıcı bilgisi bulunamadı!";
                ErrorLabel.IsVisible = true;
                return;
            }

            int quantity = (int)QuantitySlider.Value;

            var ticket = new Ticket
            {
                EventId = _currentEvent.Id,
                UserId = user.Id,
                Quantity = quantity,
                TotalPrice = _currentEvent.TicketPrice * quantity,
                PurchasedAt = DateTime.Now,
                PurchasedByUserName = user.FullName
            };

            bool confirm = await DisplayAlert(
                "Onay",
                $"{_currentEvent.Title} için {quantity} bilet satın almak istiyor musunuz?\nToplam: ₺{ticket.TotalPrice:F2}",
                "Evet", "Hayır");

            if (!confirm) return;

            var result = await _ticketService.PurchaseTicketAsync(ticket);

            if (result)
            {
                await DisplayAlert("Başarılı", "Bilet satın alındı!", "Tamam");
                await Shell.Current.GoToAsync("//MyTicketsPage");
            }
            else
            {
                ErrorLabel.Text = "Bilet satın alınamadı!";
                ErrorLabel.IsVisible = true;
            }
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//EventDetailPage");
        }
    }
}