using EventApp.Mobile.Services;
using EventApp.Shared.Models;

namespace EventApp.Mobile.Pages
{
    public partial class RegisterPage : ContentPage
    {
        private readonly IUserService _userService;

        public RegisterPage(IUserService userService)
        {
            InitializeComponent();
            _userService = userService;
        }

        private async void OnRegisterClicked(object sender, EventArgs e)
        {
            ErrorLabel.IsVisible = false;

            string fullName = FullNameEntry.Text?.Trim() ?? "";
            string email = EmailEntry.Text?.Trim() ?? "";
            string password = PasswordEntry.Text?.Trim() ?? "";
            string confirmPassword = PasswordConfirmEntry.Text?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(fullName))
            {
                ErrorLabel.Text = "Ad Soyad boş bırakılamaz!";
                ErrorLabel.IsVisible = true;
                return;
            }

            if (fullName.Length < 3)
            {
                ErrorLabel.Text = "Ad Soyad en az 3 karakter olmalı!";
                ErrorLabel.IsVisible = true;
                return;
            }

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

            if (password != confirmPassword)
            {
                ErrorLabel.Text = "Şifreler eşleşmiyor!";
                ErrorLabel.IsVisible = true;
                return;
            }

            var dto = new RegisterDto
            {
                FullName = fullName,
                Email = email,
                Password = password
            };

            var result = await _userService.RegisterAsync(dto);

            if (result)
            {
                await DisplayAlert("Başarılı", "Kayıt tamamlandı! Giriş yapabilirsiniz.", "Tamam");
                await Shell.Current.GoToAsync("//LoginPage");
            }
            else
            {
                ErrorLabel.Text = "Kayıt başarısız! Bu e-posta zaten kullanılıyor olabilir.";
                ErrorLabel.IsVisible = true;
            }
        }

        private async void OnBackToLoginClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//LoginPage");
        }
    }
}