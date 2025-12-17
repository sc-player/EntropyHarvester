using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Resource;
using EntropyHarvester.lib.BreakEternity;
using EntropyHarvester.Pages.MainPage.Upgrades.Template;
using EntropyHarvester.Pages.Models.ReusableControls;
using Newtonsoft.Json;

namespace EntropyHarvester.Code.Prestige;

public abstract partial class PrestigeAmount : GameAmount
{

    public override bool IsChildrenVisible => true;

    public BigDouble TimeInPrestige { get; set; } = 0;
    public abstract ResourceList GetPrestigeAmount(GameStateContainer state);
    public abstract BigDouble GetCurrentMaxLevel(GameStateContainer state);
    public abstract UpgradeTemplateModel GetUpgrades(GameStateContainer state, PrestigeTemplateModel prestige);

    public void AddTime(double dt) => TimeInPrestige += BigDouble.fromDouble(dt);

    public void ActivatePrestige(GameStateContainer state)
    {
        state.Resources.SetAmount(GetPrestigeAmount(state), state);
        TimeInPrestige = 0;
    }
}
