using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using EntropyHarvester.Code.Interface;
using EntropyHarvester.Code.IO;
using EntropyHarvester.Pages.Models.ReusableControls;
using Microsoft.Maui.Storage;

namespace EntropyHarvester.Code.Gamedata
{
    public class GameStateLoader(string saveFile) : IOBase<GameStateContainer>("saves/" + saveFile)
    {
        private static string SavePath => Path.Combine(FileSystem.AppDataDirectory, "saves");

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

        protected override GameStateContainer? Deserialize(string json)
        {
            GameStateContainer state = base.Deserialize(json) ?? throw new JsonException("Unable to deserialize game state.");
            state.Initialize();
            return state;
        }

        public override async Task SaveAsync(GameStateContainer data)
        {
            if(DateTime.Now - _lastSaved > MIN_SAVE_TIME)
            {
                await base.SaveAsync(data);
                _lastSaved = DateTime.Now;
            }
        }
    }
}