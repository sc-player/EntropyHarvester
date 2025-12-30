using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Resource;
using EntropyHarvester.lib.BreakEternity;
using EntropyHarvester.Pages.MainPage.Upgrades.Template;
using EntropyHarvester.Pages.Models.ReusableControls;
using Newtonsoft.Json;

namespace EntropyHarvester.Code.Prestige;

public abstract partial class PrestigeAmount : GameAmount
{
    [JsonIgnore]
    public PrestigeAmount? PreviousPrestige { get; protected set; }
    public override bool IsChildrenVisible => true;

    public BigDouble TimeInPrestige { get; set; } = 0;
    public virtual ResourceList GetPrestigeResources(GameStateContainer state) => new([]);
    public virtual List<string> GetPrestigeUpgrades(GameStateContainer state) => [];
    public abstract UpgradeTemplateModel GetUpgrades(GameStateContainer state, PrestigeTemplateModel prestige);

    public void AddTime(double dt) => TimeInPrestige += BigDouble.fromDouble(dt);

    public void ActivatePrestige(GameStateContainer state)
    {
        PrestigeAmount? prev = PreviousPrestige;
        state.Resources.SetAmount(GetPrestigeResources(state), state);
        state.Upgrades.SetUpgrades(GetPrestigeUpgrades(state));
        TimeInPrestige = 0;

        while (prev is not null)
        {
            state.Upgrades.SetUpgrades(prev.GetPrestigeUpgrades(state));
            state.Resources.SetAmount(prev.GetPrestigeResources(state), state);
            prev.TimeInPrestige = 0;
            prev = prev.PreviousPrestige;
        }

        state.AutoBuyers.ResetAllAutoBuyers(state);
    }

    public override ResourceList CalculateCost(GameStateContainer state) => throw new NotImplementedException();

    public override UpgradeTemplateModel.UpgradeState GetUpgradeBGState(GameStateContainer state) => throw new NotImplementedException();
}
