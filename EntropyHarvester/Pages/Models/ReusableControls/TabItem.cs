using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntropyHarvester.Pages.Models.ReusableControls
{
    public class TabItem(string title, Command command)
    {
        public string Title { get; set; } = title;
        public Command Command { get; set; } = command;
    }
}
