using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Pages.Models.ReusableControls;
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
        public ObservableCollection<SaveFile>? _saveFiles;
        public ObservableCollection<SaveFile> SaveFiles => _saveFiles ??= [.. GameStateLoader.GetSaveFiles().Select(f => new SaveFile(Path.GetFileNameWithoutExtension(f.Name), f.LastWriteTime))];
        public Command GoToNewSave => new(async () => await Shell.Current.GoToAsync(nameof(Saves), true));
    }
}
