using SafePass.Data;

namespace SafePass.Views
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            AccountsCollectionView.ItemsSource = await AccountDatabase.GetAccountsAsync();
        }
    }
}
