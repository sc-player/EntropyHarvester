using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EntropyHarvester.Code.IO
{
    public class SaveFile(FileInfo file)
    {
        public FileInfo File { get; set; } = file;
        public string SaveName => Path.GetFileNameWithoutExtension(File.FullName);
        public DateTime CreationTime { get; set; } = file.LastWriteTime;
        public TimeSpan GetTimeSinceLastLoad() => DateTime.Now - File.LastWriteTime;
    }
}
