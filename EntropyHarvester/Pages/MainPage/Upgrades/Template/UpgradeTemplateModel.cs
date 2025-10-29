using CommunityToolkit.Mvvm.ComponentModel;
using EntropyHarvester.Code.Gamedata;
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

    public ObservableCollection<UpgradeTemplateModel> Children { get; } = [];

    [ObservableProperty]
    public partial string CostDisplay { get; set; }
    [ObservableProperty]
    public partial Color BGColor { get; set; }

    public Command TapCommand => new(ButtonClicked);

    private readonly GameAmount _amount = amount;
    private readonly GameStateContainer _state = state;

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
            foreach (UpgradeTemplateModel node in Children)
            {
                node.Enabled = true;
            }
        }
    }

    public void UpdateTemplateValues()
    {
        BGColor = GetBGColor(_amount.GetUpgradeBGState(_state));
        CostDisplay = _amount.ShowCost() ? _amount.CalculateCost(_state)?.Display() ?? "" : "";
        if (_amount.IsChildrenVisible)
        {
            foreach(UpgradeTemplateModel node in Children)
            {
                node.Enabled = true;
            }
        }
    }

    public UpgradeTemplateModel Add(UpgradeTemplateModel node)
    {
        node.NodeParent = this;
        Children.Add(node);
        return node;
    }

    public IEnumerator<UpgradeTemplateModel> GetEnumerator()
    {
        Stack<UpgradeTemplateModel> stack = new([this]);

        while (stack.Count > 0)
        {
            UpgradeTemplateModel curr = stack.Pop();
            yield return curr;

            foreach (UpgradeTemplateModel node in Enumerable.Reverse(curr.Children))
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