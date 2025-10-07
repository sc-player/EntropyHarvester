using CommunityToolkit.Mvvm.ComponentModel;
using EntropyHarvester.Code.Events;
using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Pages.Models;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace EntropyHarvester.MainPage.Templates
{
    public partial class UpgradeTemplate(GameAmount amount, GameStateContainer state) : ObservableObject
    {
        private readonly GameAmount _amount = amount;
        private readonly GameStateContainer _state = state;
        private Color _bgcolor = Colors.Red;

        [ObservableProperty]
        public partial string CostDisplay { get; set; }

        [ObservableProperty]
        public partial Color BGColor { get; set; }

        public string Key => _amount.Key;
        public string Name => _amount.Name;
        public string Description => _amount.Description;

        public UpgradeEnabledEvent? EnableEvent = amount.GetEnableEvent();
        public UpgradeDisabledEvent? DisableEvent = amount.GetDisableEvent();

        public void UpdateTemplateValues()
        {
            BGColor = GetBGColor(_amount.GetUpgradeBGState(_state));
            CostDisplay = _amount.ShowCost() ? _amount.CalculateCost(_state)?.Display() ?? "" : "";
        }

        public bool CheckEnableTrigger()
        {
            return EnableEvent?.IsTriggerMet(_state) ?? false;
        }

        public bool CheckDisableTrigger()
        {
            return DisableEvent?.IsTriggerMet(_state) ?? false;
        }

        public Command TapCommand => new(() =>
        {
            _amount.ButtonClicked(_state);
        });

        private static Color GetBGColor(UpgradeState state)
        {
            return state switch
            {
                UpgradeState.CanAfford => Colors.Green,
                UpgradeState.CantAfford => Colors.Red,
                UpgradeState.MaxLevel => Colors.Black,
                UpgradeState.AutobuyerEnabled => Colors.Purple,
                UpgradeState.AutobuyerDisabled => Colors.MediumPurple,
                _ => throw new Exception(),
            };
        }

        internal void Enable(bool enable)
        {
            _amount.Enabled = enable;
        }

        public enum UpgradeState
        {
            CanAfford, CantAfford, MaxLevel, AutobuyerEnabled, AutobuyerDisabled
        }
    }
}