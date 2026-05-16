using EventApp.Mobile.Services;

namespace EventApp.Mobile.Pages
{
    public partial class MyTicketsPage : ContentPage
    {
        private readonly ITicketService _ticketService;
        private readonly IUserService _userService;

        public MyTicketsPage(ITicketService ticketService, IUserService userService)
        {
            InitializeComponent();
            _ticketService = ticketService;
            _userService = userService;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            var user = await _userService.GetCurrentUserAsync();
            if (user != null)
            {
                var tickets = await _ticketService.GetUserTicketsAsync(user.Id);
                TicketsCollectionView.ItemsSource = tickets;
            }
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//MainMenuPage");
        }
    }
}