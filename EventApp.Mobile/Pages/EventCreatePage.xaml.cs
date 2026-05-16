using EventApp.Mobile.Services;
using EventApp.Shared.Models;

namespace EventApp.Mobile.Pages
{
    public partial class EventCreatePage : ContentPage
    {
        private readonly IEventService _eventService;
        private readonly IUserService _userService;

        public EventCreatePage(IEventService eventService, IUserService userService)
        {
            InitializeComponent();
            _eventService = eventService;
            _userService = userService;
        }

        private void OnTicketTypeChanged(object sender, CheckedChangedEventArgs e)
        {
            PriceSection.IsVisible = PaidRadio.IsChecked;
        }

        private async void OnCreateClicked(object sender, EventArgs e)
        {
            ErrorLabel.IsVisible = false;

            string title = TitleEntry.Text?.Trim() ?? "";
            string description = DescriptionEditor.Text?.Trim() ?? "";
            string location = LocationEntry.Text?.Trim() ?? "";
            string capacityText = CapacityEntry.Text?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(title))
            {
                ErrorLabel.Text = "Etkinlik adı boş bırakılamaz!";
                ErrorLabel.IsVisible = true;
                return;
            }

            if (title.Length < 3)
            {
                ErrorLabel.Text = "Etkinlik adı en az 3 karakter olmalı!";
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

            if (capacity > 100000)
            {
                ErrorLabel.Text = "Kapasite en fazla 100.000 olabilir!";
                ErrorLabel.IsVisible = true;
                return;
            }

            decimal price = 0;
            if (PaidRadio.IsChecked)
            {
                string priceText = PriceEntry.Text?.Trim() ?? "";
                if (!decimal.TryParse(priceText, out price) || price <= 0)
                {
                    ErrorLabel.Text = "Geçerli bir fiyat giriniz!";
                    ErrorLabel.IsVisible = true;
                    return;
                }
            }

            var user = await _userService.GetCurrentUserAsync();

            var newEvent = new Event
            {
                Title = title,
                Description = description,
                Location = location,
                EventType = EventTypePicker.SelectedItem.ToString()!,
                EventDate = (DateTime)EventDatePicker.Date,
                EventTime = (TimeSpan)EventTimePicker.Time,
                Capacity = capacity,
                TicketPrice = price,
                CreatedByUserId = user?.Id ?? 0,
                CreatedAt = DateTime.Now
            };

            var result = await _eventService.CreateEventAsync(newEvent);

            if (result)
            {
                await DisplayAlert("Başarılı", "Etkinlik oluşturuldu!", "Tamam");
                await Shell.Current.GoToAsync("//EventListPage");
            }
            else
            {
                ErrorLabel.Text = "Etkinlik oluşturulamadı!";
                ErrorLabel.IsVisible = true;
            }
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//MainMenuPage");
        }
    }
}