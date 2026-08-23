using SafePass.Models;

namespace SafePass.Views
{
    public partial class CreateAccountPage : ContentPage
    {
        public AccountItems? CreatedAccount { get; private set; }

        public CreateAccountPage()
        {
            InitializeComponent();
        }

        private void ShowHidePassword(object? sender, EventArgs e)
        {
            PasswordEntry.IsPassword = !PasswordEntry.IsPassword;
            PasswordViewButton.Text = PasswordEntry.IsPassword ? "Show" : "Hide";
        }

        private async void OnCreateAccountClicked(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ServiceNameEntry.Text))
            {
                StatusLabel.Text = "Service name is required.";
                StatusLabel.IsVisible = true;
                return;
            }

            if (string.IsNullOrWhiteSpace(PasswordEntry.Text))
            {
                StatusLabel.Text = "Password is required.";
                StatusLabel.IsVisible = true;
                return;
            }

            string passwordKey = $"account-password-{Guid.NewGuid():N}";

            try
            {
                await SecureStorage.Default.SetAsync(passwordKey, PasswordEntry.Text);
            }
            catch (Exception)
            {
                StatusLabel.Text = "Password could not be stored.";
                StatusLabel.IsVisible = true;
                return;
            }

            CreatedAccount = new AccountItems
            {
                ServiceName = ServiceNameEntry.Text.Trim(),
                Category = CategoryEntry.Text?.Trim() ?? string.Empty,
                UsernameOrReference = UsernameEntry.Text?.Trim() ?? string.Empty,
                Notes = NotesEditor.Text?.Trim() ?? string.Empty,
                PasswordKey = passwordKey,
                CreatedDate = DateTime.UtcNow
            };

            ServiceNameEntry.Text = string.Empty;
            CategoryEntry.Text = string.Empty;
            UsernameEntry.Text = string.Empty;
            NotesEditor.Text = string.Empty;
            PasswordEntry.Text = string.Empty;
            PasswordEntry.IsPassword = true;
            PasswordViewButton.Text = "Show";

            StatusLabel.Text = "Account created.";
            StatusLabel.IsVisible = true;
        }
    }
}
