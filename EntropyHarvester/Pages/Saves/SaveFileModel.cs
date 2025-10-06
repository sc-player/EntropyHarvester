using EntropyHarvester.Code.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntropyHarvester.Pages.Saves
{
    public class SaveFileModel(FileInfo file) : SaveFile(file)
    {
        public Command? _command;
        public Command Command => _command ??= new(async () =>
        {
            File.LastWriteTime = DateTime.Now;
            await Shell.Current.GoToAsync($"///{nameof(MainPage.MainPage)}", true);
        });

        public string Display => $"{SaveName} - {CreationTime}";

        public SaveFileModel(SaveFile file) : this(file.File)
        {
        }
    }
}
