using CommunityToolkit.Mvvm.ComponentModel;
using EntropyHarvester.Pages.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace EntropyHarvester.Pages.Saves
{
    public partial class NewSaveModel : ObservableObject
    {
        [ObservableProperty]
        public partial string SaveFileName { get; set; }
    }
}
