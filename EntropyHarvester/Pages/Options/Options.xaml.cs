using EntropyHarvester.Code.Options;

namespace EntropyHarvester.Pages.Options;

public partial class Options : ContentPage
{
	public Options()
	{
		InitializeComponent();

		BindingContext = new OptionDict();
    }
}