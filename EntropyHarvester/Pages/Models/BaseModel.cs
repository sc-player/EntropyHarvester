using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace EntropyHarvester.Pages.Models
{
    public partial class BaseModel : INotifyPropertyChanged
    {
        private static bool _shutdownInitiated = false;
        public static void InitiateShutdown() => _shutdownInitiated = true;

        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string name = "")
        {
            if (!_shutdownInitiated)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
            }
        }
    }
}
