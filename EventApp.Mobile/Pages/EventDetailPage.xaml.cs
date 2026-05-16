using EventApp.Mobile.Services;
using EventApp.Shared.Models;

namespace EventApp.Mobile.Pages
{
    [QueryProperty(nameof(EventId), "eventId")]
    public partial class EventDetailPage : ContentPage
    {
        private readonly IEventService _eventService;
        private Event? _currentEvent;

        public string EventId { get; set; } = "";

        public EventDetailPage(IEventService eventService)
        {
            InitializeComponent();
            _eventService = eventService;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (int.TryParse(EventId, out int id))
            {
                _currentEvent = await _eventService.GetEventByIdAsync(id);
                if (_currentEvent != null)
                {
                    TitleLabel.Text = _currentEvent.Title;
                    DescriptionLabel.Text = _currentEvent.Description;
                    LocationLabel.Text = _currentEvent.Location;
                    TypeLabel.Text = _currentEvent.EventType;
                    DateTimeLabel.Text = $"{_currentEvent.EventDate:dd.MM.yyyy} - {_currentEvent.EventTime:hh\\:mm}";
                    CapacityLabel.Text = _currentEvent.Capacity.ToString();
                    PriceLabel.Text = _currentEvent.TicketPrice == 0 ? "Ücretsiz" : $"₺{_currentEvent.TicketPrice:F2}";
                    StatusLabel.Text = _currentEvent.IsActive ? "✅ Aktif" : "❌ Pasif";
                    CreatedAtLabel.Text = $"Oluşturulma: {_currentEvent.CreatedAt:dd.MM.yyyy HH:mm}";

                    if (_currentEvent.UpdatedAt.HasValue)
                    {
                        UpdatedAtLabel.Text = $"Son güncelleme: {_currentEvent.UpdatedAt:dd.MM.yyyy HH:mm} - {_currentEvent.UpdatedByUserName}";
                        UpdatedAtLabel.IsVisible = true;
                    }
                }
            }
        }

        private async void OnBuyTicketClicked(object sender, EventArgs e)
        {
            if (_currentEvent != null)
            {
                await Shell.Current.GoToAsync($"//TicketPurchasePage?eventId={_currentEvent.Id}");
            }
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//EventListPage");
        }
    }
}