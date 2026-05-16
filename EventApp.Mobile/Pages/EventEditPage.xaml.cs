using EventApp.Mobile.Services;
using EventApp.Shared.Models;

namespace EventApp.Mobile.Pages
{
    [QueryProperty(nameof(EventId), "eventId")]
    public partial class EventEditPage : ContentPage
    {
        private readonly IEventService _eventService;
        private readonly IUserService _userService;
        private Event? _currentEvent;

        public string EventId { get; set; } = "";

        public EventEditPage(IEventService eventService, IUserService userService)
        {
            InitializeComponent();
            _eventService = eventService;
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
                    TitleEntry.Text = _currentEvent.Title;
                    DescriptionEditor.Text = _currentEvent.Description;
                    LocationEntry.Text = _currentEvent.Location;
                    EventDatePicker.Date = (DateTime)_currentEvent.EventDate;
                    EventTimePicker.Time = (TimeSpan)_currentEvent.EventTime;
                    CapacityEntry.Text = _currentEvent.Capacity.ToString();
                    PriceEntry.Text = _currentEvent.TicketPrice.ToString();

                    var types = EventTypePicker.ItemsSource as string[];
                    if (types != null)
                    {
                        for (int i = 0; i < types.Length; i++)
                        {
                            if (types[i] == _currentEvent.EventType)
                            {
                                EventTypePicker.SelectedIndex = i;
                                break;
                            }
                        }
                    }
                }
            }
        }

        private async void OnUpdateClicked(object sender, EventArgs e)
        {
            ErrorLabel.IsVisible = false;

            if (_currentEvent == null) return;

            string title = TitleEntry.Text?.Trim() ?? "";
            string description = DescriptionEditor.Text?.Trim() ?? "";
            string location = LocationEntry.Text?.Trim() ?? "";
            string capacityText = CapacityEntry.Text?.Trim() ?? "";
            string priceText = PriceEntry.Text?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(title))
            {
                ErrorLabel.Text = "Etkinlik adı boş bırakılamaz!";
                ErrorLabel.IsVisible = true;
                return;
            }

            if (string.IsNullOrWhiteSpace(description))
            {
                ErrorLabel.Text = "Açıklama boş bırakılamaz!";
                ErrorLabel.IsVisible = true;
                return;
            }

            if (string.IsNullOrWhiteSpace(location))
            {
                ErrorLabel.Text = "Konum boş bırakılamaz!";
                ErrorLabel.IsVisible = true;
                return;
            }

            if (EventTypePicker.SelectedIndex == -1)
            {
                ErrorLabel.Text = "Etkinlik türü seçiniz!";
                ErrorLabel.IsVisible = true;
                return;
            }

            if (!int.TryParse(capacityText, out int capacity) || capacity <= 0)
            {
                ErrorLabel.Text = "Geçerli bir kapasite giriniz!";
                ErrorLabel.IsVisible = true;
                return;
            }

            if (!decimal.TryParse(priceText, out decimal price) || price < 0)
            {
                ErrorLabel.Text = "Geçerli bir fiyat giriniz!";
                ErrorLabel.IsVisible = true;
                return;
            }

            var user = await _userService.GetCurrentUserAsync();

            _currentEvent.Title = title;
            _currentEvent.Description = description;
            _currentEvent.Location = location;
            _currentEvent.EventType = EventTypePicker.SelectedItem.ToString()!;
            _currentEvent.EventDate = (DateTime)EventDatePicker.Date;
            _currentEvent.EventTime = (TimeSpan)EventTimePicker.Time;
            _currentEvent.Capacity = capacity;
            _currentEvent.TicketPrice = price;
            _currentEvent.UpdatedAt = DateTime.Now;
            _currentEvent.UpdatedByUserName = user?.FullName ?? "Bilinmiyor";

            var result = await _eventService.UpdateEventAsync(_currentEvent);

            if (result)
            {
                await DisplayAlert("Başarılı", "Etkinlik güncellendi!", "Tamam");
                await Shell.Current.GoToAsync("//EventListPage");
            }
            else
            {
                ErrorLabel.Text = "Güncelleme başarısız!";
                ErrorLabel.IsVisible = true;
            }
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//EventListPage");
        }
    }
}