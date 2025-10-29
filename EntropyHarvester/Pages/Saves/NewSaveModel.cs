using CommunityToolkit.Mvvm.ComponentModel;

namespace EntropyHarvester.Pages.Saves;

public partial class NewSaveModel : ObservableObject
{
    [ObservableProperty]
    public partial string SaveFileName { get; set; }
}
