using CommunityToolkit.Mvvm.ComponentModel;
using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Upgrade;
using EntropyHarvester.lib.BreakEternity;
using System.Collections;
using System.Collections.ObjectModel;

namespace EntropyHarvester.Pages.MainPage.Upgrades.Template;

public partial class UpgradeTemplateModel(GameAmount amount, GameStateContainer state, PrestigeTemplateModel parent) : ObservableObject, IEnumerable<UpgradeTemplateModel>
{
    private const bool VISUAL_DEBUG = false;

    public enum UpgradeState
    {
        CanAfford, CantAfford, MaxLevel, AutobuyerEnabled, AutobuyerDisabled
    }

    private static Color GetBGColor(UpgradeState state) => VISUAL_DEBUG ? Colors.Transparent : state switch
    {
        UpgradeState.CanAfford => Colors.Green,
        UpgradeState.CantAfford => Colors.Red,
        UpgradeState.MaxLevel => Colors.Black,
        UpgradeState.AutobuyerEnabled => Colors.Purple,
        UpgradeState.AutobuyerDisabled => Colors.MediumPurple,
        _ => throw new Exception(),
    };

    [ObservableProperty]
    public partial UpgradeTemplateModel? NodeParent { get; set; }

    [ObservableProperty]
    public partial UpgradeTemplateModel LeftBranch { get; set; }

    [ObservableProperty]
    public partial UpgradeTemplateModel ChildNode { get; set; }

    [ObservableProperty]
    public partial UpgradeTemplateModel RightBranch { get; set; }

    [ObservableProperty]
    public partial string CostDisplay { get; set; }
    [ObservableProperty]
    public partial Color BGColor { get; set; }

    public Command TapCommand => new(ButtonClicked);

    private readonly GameAmount _amount = amount;
    private readonly GameStateContainer _state = state;

    public BigDouble Level => (_amount as UpgradeAmount)?.Level ?? BigDouble.dOne;
    public bool ShowLevel
    {
        get
        {
            UpgradeAmount? amt = _amount as UpgradeAmount;
            return amt is not null && !amt.LevelMaxed && amt.Level > 0;
        }
    }

    public string Key => _amount.Key;
    public string Name => _amount.Name;
    public string Description => _amount.Description;

    [ObservableProperty]
    public partial bool Enabled { get; set; }
    public PrestigeTemplateModel Prestige { get; } = parent;

    private void ButtonClicked()
    {
        if (_amount.ButtonClicked(_state))
        {
            EnableChildren();
        }
    }

    public void UpdateTemplateValues()
    {
        BGColor = GetBGColor(_amount.GetUpgradeBGState(_state));
        CostDisplay = _amount.ShowCost() ? _amount.CalculateCost(_state)?.Display() ?? "" : "";
        if (_amount.IsChildrenVisible)
        {
            EnableChildren();
        }
    }

    private void EnableChildren()
    {
        foreach (UpgradeTemplateModel node in GetChildren())
        {
            node.Enabled = true;
        }
    }

    private IEnumerable<UpgradeTemplateModel> GetChildren() => 
        new List<UpgradeTemplateModel>() { LeftBranch, ChildNode, RightBranch }.Where(c => c is not null);

    public IEnumerator<UpgradeTemplateModel> GetEnumerator()
    {
        Stack<UpgradeTemplateModel> stack = new([this]);

        while (stack.Count > 0)
        {
            UpgradeTemplateModel curr = stack.Pop();
            yield return curr;

            foreach (UpgradeTemplateModel node in curr.GetChildren())
            {
                stack.Push(node);
            }
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}