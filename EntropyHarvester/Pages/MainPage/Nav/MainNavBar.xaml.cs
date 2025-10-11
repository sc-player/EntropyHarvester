namespace EntropyHarvester.Pages.MainPage.Nav;

public partial class MainNavBar : ContentView
{
	public MainNavModel Model => _model;
	private readonly MainNavModel _model = new();

    public MainNavBar()
	{
		InitializeComponent();
		BindingContext = _model;
    }
}