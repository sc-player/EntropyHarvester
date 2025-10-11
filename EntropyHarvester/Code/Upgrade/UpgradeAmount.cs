using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Upgrade.ConcreteUpgrade;
using EntropyHarvester.lib.BreakEternity;
using EntropyHarvester.Pages.MainPage.Upgrades.Template;
using System.Text.Json.Serialization;

namespace EntropyHarvester.Code.Upgrade
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
    [JsonDerivedType(typeof(SymbioteAutobuyerUpgradeAmount), "SymbioteAutobuyerUpgradeAmount")]
    [JsonDerivedType(typeof(MetabolismUpgradeAmount), "MetabolismUpgradeAmount")]
    [JsonDerivedType(typeof(BiologicalMembraneUpgradeAmount), "BiologicalMembraneUpgradeAmount")]
    [JsonDerivedType(typeof(GeneticDriftUpgradeAmount), "GeneticDriftUpgradeAmount")]
    [JsonDerivedType(typeof(PreviousGenerationsUpgradeAmount), "PreviousGenerationsUpgradeAmount")]
    [JsonDerivedType(typeof(AdvGeneticCodeUpgradeAmount), "AdvGeneticCodeUpgradeAmount")]
    [JsonDerivedType(typeof(PunnetSquareUpgradeAmount), "PunnetSquareUpgradeAmount")]
    public abstract class UpgradeAmount : GameAmount
    {
        public int Level { get; set; }
        public int MaxLevel { get; set; }

        [JsonIgnore]
        public bool LevelMaxed => MaxLevel > 0 && Level >= MaxLevel;
        
        public override bool ShowCost() => !LevelMaxed;

        public override bool ButtonClicked(GameStateContainer state)
        {
            if (LevelMaxed || !base.ButtonClicked(state))
            {
                return false;
            }
            Level++;
            return true;
        }

        public abstract BigDouble GetMultiplier(GameStateContainer state);

        public override UpgradeTemplate.UpgradeState GetUpgradeBGState(GameStateContainer state) => 
            LevelMaxed ? UpgradeTemplate.UpgradeState.MaxLevel :
                (state.Resources.CanSpendResources(CalculateCost(state)) ? UpgradeTemplate.UpgradeState.CanAfford : UpgradeTemplate.UpgradeState.CantAfford);
    }
}