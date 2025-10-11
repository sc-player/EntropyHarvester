using EntropyHarvester.Code.Autobuyer.ConcreteAutobuyers;
using EntropyHarvester.Code.Events;
using EntropyHarvester.Code.Prestige;
using EntropyHarvester.Code.Prestige.ConcretePrestiges;
using EntropyHarvester.Code.Resource;
using EntropyHarvester.Code.Resource.ConcreteResources;
using EntropyHarvester.Code.Upgrade.ConcreteUpgrade;
using EntropyHarvester.lib.BreakEternity;
using EntropyHarvester.MainPage.Templates;
using System.Text.Json.Serialization;

namespace EntropyHarvester.Code.Gamedata
{
    public abstract class GameAmount
    {
        [JsonIgnore]
        public abstract string Name { get; }
        [JsonIgnore]
        public abstract string Key { get; }
        [JsonIgnore]
        public abstract string Description { get; }
        public virtual bool Enabled { get; set; }
        [JsonIgnore]
        public virtual PrestigeAmount? Prestige { get; }

        public abstract UpgradeTemplate.UpgradeState GetUpgradeBGState(GameStateContainer state);
        public abstract ResourceList CalculateCost(GameStateContainer state);
        public virtual bool ButtonClicked(GameStateContainer state)
        {
            if (state.Resources.CanSpendResources(CalculateCost(state)))
            {
                state.Resources.ChangeAmount(CalculateCost(state));
                Prestige?.ActivatePrestige(state);
                return true;
            }
            return false;
        }
        public virtual void InitGameState(GameStateContainer state) { }
        public virtual UpgradeEnabledEvent? GetEnableEvent() { return null; }
        public virtual UpgradeDisabledEvent? GetDisableEvent() { return null; }
        public virtual bool ShowCost() => true;

        public virtual BigDouble BulkBuy(GameStateContainer state, BigDouble maxAmount)
        {
            ResourceList singleCost = CalculateCost(state);
            ResourceList totalCost = CalculateCost(state).Multiplier(maxAmount); 

            if (state.Resources.CanSpendResources(totalCost))
            {
                state.Resources.ChangeAmount(totalCost);
                return maxAmount;
            }
            else
            {
                BigDouble affordable = state.Resources.ToResourceList().MinTimesAffordable(singleCost);
                state.Resources.ChangeAmount(singleCost.Multiplier(affordable));
                return affordable;
            }
        }
    }
}