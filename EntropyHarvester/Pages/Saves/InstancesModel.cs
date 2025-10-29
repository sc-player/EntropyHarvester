using EntropyHarvester.Code.Gamedata;
using System.Collections.ObjectModel;

namespace EntropyHarvester.Pages.Saves;

public class InstancesModel
{
    public ObservableCollection<SaveFileModel>? _saveFiles;
    public ObservableCollection<SaveFileModel> SaveFiles => _saveFiles ??= [.. GameStateLoader.GetSaveFiles().Select(f => new SaveFileModel(f))];
    public Command GoToNewSave => new(async () => await Shell.Current.GoToAsync(nameof(Saves), true));
}
