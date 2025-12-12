namespace EdzesNaplo;

public partial class StatPage : ContentPage
{
    private StatPageViewModel viewModel;
    public StatPage(StatPageViewModel viewModel)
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