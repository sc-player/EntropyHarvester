using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Interface;
using EntropyHarvester.Code.Prestige.ConcretePrestiges;
using Newtonsoft.Json;

namespace EntropyHarvester.Code.Prestige;

[method: JsonConstructor]
[JsonObject]
public partial class PrestigeState(Dictionary<string, PrestigeAmount>? ItemsSerialize = null) : GameState<PrestigeAmount>(ItemsSerialize), ITickable
{
    [JsonIgnore]
    public override Dictionary<string, PrestigeAmount> BASE_ITEMS => new()
    {
        { CellTreePrestige.KEY, new CellTreePrestige() },
        { ComplexLifePrestige.KEY, new ComplexLifePrestige() },
    };

    public void Tick(GameStateContainer state, double dt)
    {
        foreach(PrestigeAmount amount in this)
        {
            amount.AddTime(dt);
        }
    }
}
