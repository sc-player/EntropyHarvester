using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EntropyHarvester.Pages.Models.ReusableControls
{
    public class SaveFile(string saveName, DateTime creationTime)
    {
        public string SaveName { get; set; } = saveName;

        public Command? _command;
        public Command Command => _command ??= new(async () => 
        {
            await Shell.Current.GoToAsync($"///{nameof(MainPage.MainPage)}", true, new()
            {
                { "LoadFileName", SaveName }
            });
        });
        public DateTime CreationTime { get; set; } = creationTime;

        public string SaveFileDisplay => $"{SaveName}     -     {CreationTime.ToLocalTime():g}";
    }
}
