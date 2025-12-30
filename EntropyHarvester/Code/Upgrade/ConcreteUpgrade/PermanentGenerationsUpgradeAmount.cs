using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Prestige;
using EntropyHarvester.Code.Prestige.ConcretePrestiges;
using EntropyHarvester.Code.Resource;
using EntropyHarvester.Code.Resource.ConcreteResources;
using EntropyHarvester.lib.BreakEternity;
using Newtonsoft.Json;

namespace EntropyHarvester.Code.Upgrade.ConcreteUpgrade;

public class PermanentGenerationsUpgradeAmount : UpgradeAmount
{
    public const string KEY = "Permanent Generations";
    public override string Name => KEY;
    public override string Key => KEY;
    public override string Description => "Previous Generations and Metabolism do not get reset on a complex life reset";

    private PrestigeAmount? _prestige;

    [JsonIgnore]
    public override PrestigeAmount? Prestige => _prestige;

    public override void InitGameState(GameStateContainer state) => _prestige = state.Prestiges[ComplexLifePrestige.KEY];

    public override BigDouble GetMaxLevel(GameStateContainer state) => BigDouble.fromDouble(1);

    public override ResourceList CalculateCost(GameStateContainer state) => 
        new(new Dictionary<string, ResourceAmount>()
        {
            { EntropyAmount.KEY, new EntropyAmount(BigDouble.fromDouble(-1e90)) }
        });

    public override BigDouble GetMultiplier(GameStateContainer state) => 
        state.Upgrades[PreviousGenerationsUpgradeAmount.KEY].GetMultiplier(state);

    public override bool ButtonClicked(GameStateContainer state)
    {
        if (base.ButtonClicked(state))
        {
            state.Resources[SymbioteAmount.KEY].Add(GetMultiplier(state));
            state.Upgrades[PreviousGenerationsUpgradeAmount.KEY].Level = 1;
            return true;
        }
        return false;
    }
}
