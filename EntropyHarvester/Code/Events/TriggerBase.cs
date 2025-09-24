using EntropyHarvester.Code.Gamedata;
using EntropyHarvester.Code.Resource;

namespace EntropyHarvester.Code.Events
{
    public class TriggerBase
    {
        public string? Key { get; set; }
        public ResourceList? ResourceTrigger { get; set; }

        public int UpgradeLevel { get; set; }

        public bool IsTriggerMet(GameStateContainer state)
        {
            if (ResourceTrigger != null)
            {
                return state.Resources.CanSpendResources(ResourceTrigger);
            }
            else if (Key == null)
            {
                return false;
            }
            else if (UpgradeLevel <= 0)
            {
                return state.AutoBuyers[Key].AutobuyerCreated;
            }
            else
            {
                return state.Upgrades[Key].Level >= UpgradeLevel;
            }
        }
    }
}