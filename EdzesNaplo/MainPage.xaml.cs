namespace EdzesNaplo
{
    public partial class MainPage : ContentPage
    {
       private MainPageViewModel viewModel;

        public MainPage(MainPageViewModel viewModel)
        {
            InitializeComponent();
            this.viewModel = viewModel;
            BindingContext = viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            await viewModel.InitializeAsync();
        }


    }
}
