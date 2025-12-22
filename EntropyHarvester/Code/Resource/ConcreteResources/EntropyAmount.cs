using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Upgrade.ConcreteUpgrade;
using EntropyHarvester.lib.BreakEternity;
using Newtonsoft.Json;

namespace EntropyHarvester.Code.Resource.ConcreteResources;

[method: JsonConstructor]
public class EntropyAmount(BigDouble amount = default) : ResourceAmount(amount)
{
    public const string KEY = "Entropy";
    public override string Name => KEY;
    protected override string DisplayNamePlural => Name;
    public override string Key => KEY;
    public override double DecimalPlaces => 2;
    public override string Description => "Entropy";

    public override void InitGameState(GameStateContainer state) => IsVisible = true;

    public override void CalculateResourceGain(GameStateContainer state, double dt)
    {
        BigDouble multiplier = (state.Upgrades[MetabolismUpgradeAmount.KEY].GetMultiplier(state) *
            state.Upgrades[BiologicalMembraneUpgradeAmount.KEY].GetMultiplier(state) *
            state.Upgrades[GeneticDriftUpgradeAmount.KEY].GetMultiplier(state) *
            state.Upgrades[EpigeneticModificationUpgradeAmount.KEY].GetMultiplier(state)
            ).pow(state.Upgrades[PunnetSquareUpgradeAmount.KEY].GetMultiplier(state));
        Amount += state.Resources[SymbioteAmount.KEY].Amount *
            multiplier *
            dt;
    }

    public override void Set(BigDouble amount, GameStateContainer state)
    {
        state.Resources[HarvestedEntropyAmount.KEY].Add(Amount);
        base.Set(amount, state);
    }

    protected override ResourceList CalculateResourceBought(GameStateContainer state)
    {
        throw new NotImplementedException();
    }

    public override ResourceList CalculateCost(GameStateContainer state)
    {
        throw new NotImplementedException();
    }
}
