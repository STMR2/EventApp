using EventApp.Mobile.Services;
using EventApp.Shared.Models;

namespace EventApp.Mobile.Pages
{
    public partial class EventListPage : ContentPage
    {
        private readonly IEventService _eventService;
        private List<Event> _allEvents = new();

        public EventListPage(IEventService eventService)
        {
            InitializeComponent();
            _eventService = eventService;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadEvents();
        }

        private async Task LoadEvents()
        {
            _allEvents = await _eventService.GetEventsAsync();
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            var filtered = _allEvents.AsEnumerable();

            // Arama filtresi
            string keyword = SearchBar.Text?.Trim() ?? "";
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                filtered = filtered.Where(e =>
                    e.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    e.Location.Contains(keyword, StringComparison.OrdinalIgnoreCase));
            }

            // Tür filtresi
            if (TypePicker.SelectedItem is string selectedType && selectedType != "Tümü")
            {
                filtered = filtered.Where(e => e.EventType == selectedType);
            }

            // Tarih filtresi
            if (DateFilterCheckBox.IsChecked)
            {
                DateTime selectedDate = (DateTime)FilterDatePicker.Date;
                filtered = filtered.Where(e => e.EventDate.Date == selectedDate);
            }

            // LINQ sıralama
            filtered = filtered.OrderBy(e => e.EventDate);

            EventsCollectionView.ItemsSource = filtered.ToList();
        }

        private void OnSearchClicked(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void OnFilterChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private async void OnDetailClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is int id)
            {
                await Shell.Current.GoToAsync($"//EventDetailPage?eventId={id}");
            }
        }

        private async void OnEditClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is int id)
            {
                await Shell.Current.GoToAsync($"//EventEditPage?eventId={id}");
            }
        }

        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is int id)
            {
                bool confirm = await DisplayAlert("Silme", "Bu etkinliği silmek istediğinize emin misiniz?", "Evet", "Hayır");
                if (confirm)
                {
                    var result = await _eventService.DeleteEventAsync(id);
                    if (result)
                    {
                        await LoadEvents();
                    }
                    else
                    {
                        await DisplayAlert("Hata", "Etkinlik silinemedi!", "Tamam");
                    }
                }
            }
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//MainMenuPage");
        }
    }
}