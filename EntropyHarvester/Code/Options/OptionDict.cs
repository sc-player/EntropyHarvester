using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntropyHarvester.Code.Options
{
    public class OptionDict
    {
        public List<Option> Options { get; set; } =
        [
            new Option{ Name = "Theme", Value = "Light" },
        ];
    }
}
