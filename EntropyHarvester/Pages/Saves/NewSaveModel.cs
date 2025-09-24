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
    public partial class NewSaveModel : BaseModel
    {
        private string _saveFileName = "";

        public string SaveFileName 
        {
            get => _saveFileName;
            set
            {
                if (_saveFileName != value)
                {
                    _saveFileName = value;
                    OnPropertyChanged();
                }
            }
        }
    }
}
