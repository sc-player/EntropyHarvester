using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.IO;
using EntropyHarvester.MainPage;

namespace EntropyHarvester.Pages.Saves;

public partial class Saves : ContentPage
{
	public NewSaveModel Model { get; } = new NewSaveModel();

    public Saves()
	{
		InitializeComponent();
		BindingContext = Model;
    }

	private async void OnStartButtonClicked(object sender, EventArgs e)
	{
		if (!string.IsNullOrWhiteSpace(Model.SaveFileName))
		{
            await Shell.Current.GoToAsync($"///{nameof(MainPage.MainPage)}", true);
        }
    }
}