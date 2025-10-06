using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Resource.ConcreteResources;
using EntropyHarvester.lib.BreakEternity;
using EntropyHarvester.MainPage.Templates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Resources;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace EntropyHarvester.Code.Resource
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
    [JsonDerivedType(typeof(EntropyAmount), "EntropyAmount")]
    [JsonDerivedType(typeof(SymbioteAmount), "SymbioteAmount")]
    public abstract class ResourceAmount(BigDouble amount = default) : GameAmount
    {
        public  BigDouble Amount { get; protected set; } = amount == default ? BigDouble.dZero : amount;

        [JsonIgnore]
        protected abstract string DisplayNamePlural { get; }
        [JsonIgnore]
        public abstract double DecimalPlaces { get; }

        public abstract void CalculateResourceGain(GameStateContainer state, double dt);

        internal void Set(BigDouble amount)
        {
            Amount = amount;
        }

        public ResourceAmount ChangeAmount(BigDouble amount)
        {
            Amount += amount;
            return this;
        }

        public ResourceAmount Multiplier(BigDouble multiplier)
        {
            Amount *= multiplier;
            return this;
        }

        public string Display()
        {
            return Amount == BigDouble.dZero ? "" : Amount.abs().toStringWithdecPlaces(DecimalPlaces) + " " + (Amount.abs() == 1 ? Name : DisplayNamePlural);
        }

        public override bool ButtonClicked(GameStateContainer state)
        {
            if (!base.ButtonClicked(state))
            {
                return false;
            }
            state.Resources.ChangeAmount(CalculateResourceBought(state));
            return true;
        }

        public override BigDouble BulkBuy(GameStateContainer state, BigDouble maxAmount)
        {
            BigDouble amt = base.BulkBuy(state, maxAmount);
            state.Resources.ChangeAmount(CalculateResourceBought(state).Multiplier(amt));
            return amt;
        }

        protected abstract ResourceList CalculateResourceBought(GameStateContainer state);
        public virtual void CheckAmountEvents() { }

        public override UpgradeTemplate.UpgradeState GetUpgradeBGState(GameStateContainer state)
        {
            return state.Resources.CanSpendResources(CalculateCost(state)) ? UpgradeTemplate.UpgradeState.CanAfford : UpgradeTemplate.UpgradeState.CantAfford;
        }

        public static ResourceAmount GetNewResourceAmountByKey(string key, BigDouble amount)
        {
            return key switch
            {
                EntropyAmount.KEY => new EntropyAmount(amount),
                SymbioteAmount.KEY => new SymbioteAmount(amount),
                _ => throw new ArgumentOutOfRangeException(nameof(key)),
            };
        }
    }
}
