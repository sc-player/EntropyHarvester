using CommunityToolkit.Mvvm.ComponentModel;
using EntropyHarvester.Code.Autobuyer;
using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Prestige;
using EntropyHarvester.Code.Upgrade;
using EntropyHarvester.lib.BreakEternity;
using System.Collections;

namespace EntropyHarvester.Pages.MainPage.Upgrades.Template;

public partial class UpgradeTemplateModel(GameAmount amount, GameStateContainer state, PrestigeTemplateModel parent) : ObservableObject, IEnumerable<UpgradeTemplateModel>
{
    public enum UpgradeState
    {
        CanAfford, CantAfford, MaxLevel, AutobuyerEnabled, AutobuyerDisabled
    }

    private static Color GetBGColor(UpgradeState state) => state switch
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

    public Command StartCommand => new(StartClicking);

    private void StartClicking(object obj)
    {
        if(_amount is AutobuyerAmount)
        {
            ButtonClicked();
        }
        else
        {
            _clicking = true;
        }
    }

    public Command StopCommand => new(StopClicking);

    private void StopClicking(object obj) => _clicking = false;

    private readonly GameAmount _amount = amount;
    private readonly GameStateContainer? _state = state;

    [ObservableProperty]
    public partial double Level { get; set; }
    [ObservableProperty]
    public partial bool ShowLevel { get; set; }

    public string Key => _amount.Key;
    public string Name => _amount.Name;
    public string Description => _amount.Description;

    [ObservableProperty]
    public partial bool Enabled { get; set; }
    public PrestigeTemplateModel Prestige { get; } = parent;

    public event EventHandler? OnButtonClicked;

    private bool _clicking = false;

    private void ButtonClicked()
    {
        if (_state is not null && _amount.ButtonClicked(_state))
        {
            OnButtonClicked?.Invoke(this, new());
        }
    }

    public void UpdateTemplateValues()
    {
        if (_state is null)
        {
            return;
        }

        BGColor = GetBGColor(_amount.GetUpgradeBGState(_state));
        CostDisplay = _amount.ShowCost(_state) ? _amount.CalculateCost(_state)?.Display() ?? "" : "";
        _amount.IsVisible = Enabled;

        if (_amount is UpgradeAmount amt)
        {
            Level = amt.Level.round().toDouble();
            ShowLevel = !amt.IsMaxLevel(_state) && amt.Level > 0;
        }
        else
        {
            ShowLevel = false;
        }

        if (_amount.IsChildrenVisible)
        {
            EnableChildren();
        }

        if (_clicking)
        {
            ButtonClicked();
        }
    }

    private void EnableChildren()
    {
        IEnumerable<UpgradeTemplateModel> children = GetChildren();
        if (children.Any())
        {
            foreach (UpgradeTemplateModel node in GetChildren())
            {
                node.Enabled = true;
                node._amount.IsVisible = true;
            }
        }
        else
        {
            Prestige.NextPrestige?.IsVisible = true;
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

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}