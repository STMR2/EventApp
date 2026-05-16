using EventApp.Mobile.Services;

namespace EventApp.Mobile.Pages
{
    public partial class MainMenuPage : ContentPage
    {
        private readonly IUserService _userService;

        public MainMenuPage(IUserService userService)
        {
            InitializeComponent();
            _userService = userService;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            var user = await _userService.GetCurrentUserAsync();
            if (user != null)
            {
                WelcomeLabel.Text = $"Hoş geldiniz, {user.FullName}!";
            }
        }

        private async void OnEventListClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//EventListPage");
        }

        private async void OnCreateEventClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//EventCreatePage");
        }

        private async void OnMyTicketsClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//MyTicketsPage");
        }

        private async void OnChangePasswordClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//ChangePasswordPage");
        }

        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            bool confirm = await DisplayAlert("Çıkış", "Çıkış yapmak istediğinize emin misiniz?", "Evet", "Hayır");
            if (confirm)
            {
                await Shell.Current.GoToAsync("//LoginPage");
            }
        }
    }
}