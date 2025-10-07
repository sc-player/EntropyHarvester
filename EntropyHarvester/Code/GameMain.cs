using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Interface;
using EntropyHarvester.MainPage;
using Microsoft.Maui.ApplicationModel.Communication;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EntropyHarvester.Code
{
    public class GameMain
    {
        public string _saveFileName;

        private readonly MainPageModel _model;
        private readonly GameStateLoader _serializer;

        private readonly Stopwatch _stopWatch = new();
        private readonly GameStateContainer _state;

        public GameMain(MainPageModel model, string saveFileName)
        {
            _saveFileName = saveFileName;
            _model = model;

            _serializer = new GameStateLoader(saveFileName);
            GameStateContainer? state = Task.Run(async () => await _serializer.LoadAsync()).Result;
            if (state == null)
            {
                _state = new();
                _state.Initialize();
            }
            else
            {
                _state = state;
            }
            _model.InitializeUpgrades(_state);
        }

        public void RestartTimer() => _stopWatch.Restart();

        public async Task<bool> Loop(double? simulate = null)
        {
            var dt = simulate ?? _stopWatch.Elapsed.TotalSeconds;
            RestartTimer();

            Tick(dt);

            await _serializer.SaveAsync(_state);

            UpdateModel(dt);

            return true;
        }

        public void Tick(double dt)
        {
            _state.Tick(dt);
        }

        private void UpdateModel(double dt)
        {
            _model.ResourceDisplayString = _state.Resources.Display();
            _model.UpdateUpgradeTemplates();
        }
    }
}
