using CommunityToolkit.Maui.Extensions;
using EntropyHarvester.Pages.Controls;
using System.Text.Json;

namespace EntropyHarvester.Code.IO
{
    public abstract class IOBase<T>(string file)
    {
        static readonly JsonSerializerOptions SaveFileJsonSerializerOptions = new()
        {
            WriteIndented = true,
        };

        private readonly string _fileName = file;
        private string FileName => _fileName + ".json";

        public async Task<T?> LoadAsync()
        {
            string filePath = Path.Combine(FileSystem.AppDataDirectory, FileName);

            if (!File.Exists(filePath))
            {
                return default;
            }

            return Deserialize(await File.ReadAllTextAsync(filePath));
        }

        protected virtual T? Deserialize(string json) => JsonSerializer.Deserialize<T>(json);

        public virtual async Task SaveAsync(T data)
        {
            string tmp = Path.GetTempFileName();
            string json = JsonSerializer.Serialize(data, SaveFileJsonSerializerOptions);
            string filePath = Path.Combine(FileSystem.AppDataDirectory, tmp);

            await File.WriteAllTextAsync(filePath, json);

            filePath = Path.Combine(FileSystem.AppDataDirectory, FileName);
            Directory.CreateDirectory(Path.GetDirectoryName(filePath) ?? throw new DirectoryNotFoundException(filePath));
            File.Copy(tmp, filePath, true);
            File.Delete(tmp);
        }
    }
}