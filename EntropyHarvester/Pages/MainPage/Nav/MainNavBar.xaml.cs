namespace EntropyHarvester.Pages.MainPage.Nav;

public partial class MainNavBar : ContentView
{
	private readonly MainNavModel _model = new();
    public MainNavBar()
	{
		InitializeComponent();
		BindingContext = _model;
    }
}