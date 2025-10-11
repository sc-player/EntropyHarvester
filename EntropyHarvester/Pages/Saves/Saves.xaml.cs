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

    protected override void OnAppearing()
	{
        SaveFileEntry.Focus();
    }


    private async void OnStartButtonClicked(object sender, EventArgs e)
	{
		if (!string.IsNullOrWhiteSpace(Model.SaveFileName))
		{
            await Shell.Current.GoToAsync($"///{nameof(MainPage)}", true, [.. new Dictionary<string, object>() { { "NewSave", Model.SaveFileName } }]);
        }
    }
}