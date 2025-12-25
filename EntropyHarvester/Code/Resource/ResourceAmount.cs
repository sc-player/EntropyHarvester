using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Resource.ConcreteResources;
using EntropyHarvester.lib.BreakEternity;
using EntropyHarvester.Pages.MainPage.Upgrades.Template;
using Newtonsoft.Json;

namespace EntropyHarvester.Code.Resource;

public abstract class ResourceAmount(BigDouble amount = default) : GameAmount
{
    public  BigDouble Amount { get; protected set; } = amount == default ? BigDouble.dZero : amount;

    [JsonIgnore]
    protected abstract string DisplayNamePlural { get; }

    [JsonIgnore]
    public abstract double DecimalPlaces { get; }

    public override bool IsChildrenVisible => Amount > 0;

    public virtual void CalculateResourceGain(GameStateContainer state, double dt) { }

    public virtual void Set(BigDouble amount, GameStateContainer state) => Amount = amount;

    public void Add(BigDouble amount)
    {
        Amount += amount;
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

    public string Display() => Amount.abs().toStringWithdecPlaces(DecimalPlaces) + " " + (Amount.abs() == 1 ? Name : DisplayNamePlural);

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

    public override UpgradeTemplateModel.UpgradeState GetUpgradeBGState(GameStateContainer state) => 
        state.Resources.CanSpendResources(CalculateCost(state)) ? UpgradeTemplateModel.UpgradeState.CanAfford : UpgradeTemplateModel.UpgradeState.CantAfford;

    public static ResourceAmount GetNewResourceAmountByKey(string key, BigDouble amount) => key switch
    {
        EntropyAmount.KEY => new EntropyAmount(amount),
        SymbioteAmount.KEY => new SymbioteAmount(amount),
        HarvestedEntropyAmount.KEY => new HarvestedEntropyAmount(amount),
        ProducerAmount.KEY => new ProducerAmount(amount),
        PollinationAmount.KEY => new PollinationAmount(amount),
        _ => throw new ArgumentOutOfRangeException(nameof(key)),
    };
}
