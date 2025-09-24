using EntropyHarvester.Code.Autobuyer.ConcreteAutobuyers;
using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Interface;
using EntropyHarvester.Code.Prestige.ConcretePrestiges;
using System.Text.Json.Serialization;

namespace EntropyHarvester.Code.Prestige
{
    [method: JsonConstructor]
    public class PrestigeState(Dictionary<string, PrestigeAmount>? ItemsSerialize = null) : GameState<PrestigeAmount>(ItemsSerialize), ITickable
    {
        [JsonIgnore]
        public override Dictionary<string, PrestigeAmount> BASE_ITEMS => new()
        {
            { CellTreePrestige.KEY, new CellTreePrestige() }
        };

        public void Tick(GameStateContainer state, double dt)
        {
            foreach(PrestigeAmount amount in List())
            {
                amount.AddTime(dt);
            }
        }
    }
}
