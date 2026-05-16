using EventApp.Mobile.Services;
using EventApp.Shared.Models;

namespace EventApp.Mobile.Pages
{
    public partial class ChangePasswordPage : ContentPage
    {
        private readonly IUserService _userService;

        public ChangePasswordPage(IUserService userService)
        {
            InitializeComponent();
            _userService = userService;
        }

        private async void OnChangePasswordClicked(object sender, EventArgs e)
        {
            ErrorLabel.IsVisible = false;

            string currentPassword = CurrentPasswordEntry.Text?.Trim() ?? "";
            string newPassword = NewPasswordEntry.Text?.Trim() ?? "";
            string confirmPassword = NewPasswordConfirmEntry.Text?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(currentPassword))
            {
                ErrorLabel.Text = "Mevcut şifre boş bırakılamaz!";
                ErrorLabel.IsVisible = true;
                return;
            }

            if (string.IsNullOrWhiteSpace(newPassword))
            {
                ErrorLabel.Text = "Yeni şifre boş bırakılamaz!";
                ErrorLabel.IsVisible = true;
                return;
            }

            if (newPassword.Length < 6)
            {
                ErrorLabel.Text = "Yeni şifre en az 6 karakter olmalı!";
                ErrorLabel.IsVisible = true;
                return;
            }

            if (newPassword != confirmPassword)
            {
                ErrorLabel.Text = "Yeni şifreler eşleşmiyor!";
                ErrorLabel.IsVisible = true;
                return;
            }

            if (currentPassword == newPassword)
            {
                ErrorLabel.Text = "Yeni şifre mevcut şifreden farklı olmalı!";
                ErrorLabel.IsVisible = true;
                return;
            }

            var user = await _userService.GetCurrentUserAsync();
            if (user == null)
            {
                ErrorLabel.Text = "Kullanıcı bilgisi bulunamadı!";
                ErrorLabel.IsVisible = true;
                return;
            }

            var dto = new ChangePasswordDto
            {
                UserId = user.Id,
                CurrentPassword = currentPassword,
                NewPassword = newPassword
            };

            var result = await _userService.ChangePasswordAsync(dto);

            if (result)
            {
                await DisplayAlert("Başarılı", "Şifreniz değiştirildi!", "Tamam");
                await Shell.Current.GoToAsync("//MainMenuPage");
            }
            else
            {
                ErrorLabel.Text = "Mevcut şifre hatalı!";
                ErrorLabel.IsVisible = true;
            }
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//MainMenuPage");
        }
    }
}