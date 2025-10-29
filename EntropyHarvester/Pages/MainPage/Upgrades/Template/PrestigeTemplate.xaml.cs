namespace EntropyHarvester.Pages.MainPage.Upgrades.Template;

public partial class PrestigePage : ContentView
{
    private PrestigeTemplateModel? _model;
    public PrestigePage()
	{
		InitializeComponent();
        BindingContextChanged += (_,_) => SetModel();
    }

    protected void SetModel()
    {
        _model = BindingContext as PrestigeTemplateModel ?? _model;
    }
}