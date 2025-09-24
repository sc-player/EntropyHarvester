namespace EntropyHarvester.Pages.Saves;

public partial class Instances : ContentPage
{
	public Instances()
	{
		InitializeComponent();

		BindingContext = new InstancesModel();
    }
}