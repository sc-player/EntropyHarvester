using EntropyHarvester.Code.Autobuyer;
using EntropyHarvester.Code.Interface;
using EntropyHarvester.Code.Prestige;
using EntropyHarvester.Code.Resource;
using EntropyHarvester.Code.Upgrade;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace EntropyHarvester.Code.Gamedata
{
    public class GameStateContainer
    {
        public ResourceState Resources { get; set; }
        public AutobuyerState AutoBuyers { get; set; }
        public UpgradeState Upgrades { get; set; }
        public PrestigeState Prestiges { get; set; }
        [JsonIgnore]
        private readonly List<ITickable> _tickables = [];

        public GameStateContainer()
        {
            Resources = new();
            Prestiges = new();
            AutoBuyers = new();
            Upgrades = new();
        }

        public void Initialize()
        {
            Resources.Initialize();
            AutoBuyers.Initialize();
            Upgrades.Initialize();
            Prestiges.Initialize();

            _tickables.Add(Resources);
            _tickables.Add(AutoBuyers);
            _tickables.Add(Prestiges);

            foreach (GameAmount amount in List())
            {
                amount.InitGameState(this);
            }
        }

        public List<GameAmount> List() => [
            .. Resources.List().Cast<GameAmount>(),
            .. AutoBuyers.List().Cast<GameAmount>(),
            .. Upgrades.List().Cast<GameAmount>(),
            .. Prestiges.List().Cast<GameAmount>()
        ];

        public GameAmount GetGameAmountByKey(string key) => List().First(a => a.Key == key);

        public void Tick(double dt)
        {
            foreach (ITickable t in _tickables)
            {
                t.Tick(this, dt);
            }
        }
    }
}
