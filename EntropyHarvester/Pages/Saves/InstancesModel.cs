using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.IO;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntropyHarvester.Pages.Saves
{
    public class InstancesModel
    {
        public ObservableCollection<SaveFileModel>? _saveFiles;
        public ObservableCollection<SaveFileModel> SaveFiles => _saveFiles ??= [.. GameStateLoader.GetSaveFiles().Select(f => new SaveFileModel(f))];
        public Command GoToNewSave => new(async () => await Shell.Current.GoToAsync(nameof(Saves), true));
    }
}
