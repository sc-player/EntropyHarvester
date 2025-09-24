using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntropyHarvester.Code.IO
{
    internal class LastFileLoader : IOBase<LastFileLoader.LastFileData>
    {
        private LastFileData? _data;

        public LastFileLoader() : base("CurrentFileName")
        {

        }

        public async Task<string?> LoadLastFileName()
        {
            _data = await LoadAsync();
            return _data?.LastFileName;
        }

        public async Task SaveLastFileName(string lastFileName)
        {
            _data = new()
            {
                LastFileName = lastFileName
            };
            await SaveAsync(_data);
        }

        public class LastFileData
        {
            public string? LastFileName { get; set; }
        }
    }
}
