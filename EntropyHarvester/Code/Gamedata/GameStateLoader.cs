using EntropyHarvester.Code.IO;
using Newtonsoft.Json;

namespace EntropyHarvester.Code.Gamedata;

public class GameStateLoader(string saveFile) 
{
    private static string SavePath => Path.Combine(FileSystem.AppDataDirectory, "saves");

    private static JsonSerializerSettings Settings => new()
    {
        Formatting = Formatting.Indented,
        TypeNameHandling = TypeNameHandling.All
    };

    private readonly string _fileName = "saves/" + saveFile;
    private string FileName => _fileName + ".json";

    public async Task<GameStateContainer?> LoadAsync()
    {
        string filePath = Path.Combine(FileSystem.AppDataDirectory, FileName);

        if (!File.Exists(filePath))
        {
            return null;
        }

        GameStateContainer state = JsonConvert.DeserializeObject<GameStateContainer>(await File.ReadAllTextAsync(filePath), Settings)
            ?? throw new JsonException();
           
        state.Initialize();
        return state;
    }

    public static IEnumerable<SaveFile> GetSaveFiles()
    {
        if(!Directory.Exists(SavePath))
        {
            return [];
        }

        DirectoryInfo directory = new (SavePath);
        return directory.GetFiles().OrderByDescending(f => f.LastWriteTime).Select(f => new SaveFile(f));
    }
    
    private readonly TimeSpan MIN_SAVE_TIME = TimeSpan.FromSeconds(1);

    private DateTime _lastSaved = DateTime.MinValue;

    public async Task SaveAsync(GameStateContainer data)
    {
        if(DateTime.Now - _lastSaved > MIN_SAVE_TIME)
        {
            string tmp = Path.GetTempFileName();
            string json = JsonConvert.SerializeObject(data, Settings);
            string filePath = Path.Combine(FileSystem.AppDataDirectory, tmp);

            await File.WriteAllTextAsync(filePath, json);

            filePath = Path.Combine(FileSystem.AppDataDirectory, FileName);
            Directory.CreateDirectory(Path.GetDirectoryName(filePath) ?? throw new DirectoryNotFoundException(filePath));
            File.Copy(tmp, filePath, true);
            File.Delete(tmp);

            _lastSaved = DateTime.Now;
        }
    }
}