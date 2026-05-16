using EventApp.Mobile.Services;
using EventApp.Shared.Models;

namespace EventApp.Mobile.Pages
{
    public partial class LoginPage : ContentPage
    {
        private readonly IUserService _userService;

        public LoginPage(IUserService userService)
        {
            InitializeComponent();
            _userService = userService;
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            ErrorLabel.IsVisible = false;

            string email = EmailEntry.Text?.Trim() ?? "";
            string password = PasswordEntry.Text?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(email))
            {
                ErrorLabel.Text = "E-posta boş bırakılamaz!";
                ErrorLabel.IsVisible = true;
                return;
            }

            if (!email.Contains("@") || !email.Contains("."))
            {
                ErrorLabel.Text = "Geçerli bir e-posta giriniz!";
                ErrorLabel.IsVisible = true;
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                ErrorLabel.Text = "Şifre boş bırakılamaz!";
                ErrorLabel.IsVisible = true;
                return;
            }

            if (password.Length < 6)
            {
                ErrorLabel.Text = "Şifre en az 6 karakter olmalı!";
                ErrorLabel.IsVisible = true;
                return;
            }

            var dto = new LoginDto { Email = email, Password = password };
            var user = await _userService.LoginAsync(dto);

            if (user != null)
            {
                await Shell.Current.GoToAsync("//MainMenuPage");
            }
            else
            {
                ErrorLabel.Text = "E-posta veya şifre hatalı!";
                ErrorLabel.IsVisible = true;
            }
        }

        private async void OnRegisterClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//RegisterPage");
        }
    }
}