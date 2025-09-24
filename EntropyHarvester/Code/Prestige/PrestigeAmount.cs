using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Prestige.ConcretePrestiges;
using EntropyHarvester.Code.Resource;
using EntropyHarvester.lib.BreakEternity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace EntropyHarvester.Code.Prestige
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
    [JsonDerivedType(typeof(CellTreePrestige), "CellTreePrestige")]
    public abstract class PrestigeAmount : GameAmount
    {
        public BigDouble TimeInPrestige { get; set; } = 0;
        public abstract ResourceList GetPrestigeAmount(GameStateContainer state);

        internal void AddTime(double dt)
        {
            TimeInPrestige += BigDouble.fromDouble(dt);
        }

        internal void ActivatePrestige(GameStateContainer state)
        {
            state.Resources.SetAmount(GetPrestigeAmount(state));
            TimeInPrestige = 0;
        }
    }
}
