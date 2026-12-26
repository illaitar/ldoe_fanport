// PORTED_CLASS: Assets.Core.Game.Battle.AnimationViews.GatheringActionViewNotify.InventoryStackActionViewNotify`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.AnimationViews.GatheringActionViewNotify
{
    public abstract class InventoryStackActionViewNotify<T> : global::Assets.Core.Game.Battle.AnimationViews.GatheringActionViewNotify.GatheringActionViewNotify<T> where T : global::Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.IRewardResult
    {
        private const string GatheredString = "+ {0} {1}";

        // PORTED_RVA: 0x6df17ec
        public InventoryStackActionViewNotify(string type, T rewardResult, global::Client.Models.References.References references, global::Assets.Core.Game.Battle.BattleUiController battleUiController)
            : base(type, rewardResult, references, battleUiController)
        {
        }

        // PORTED_RVA: 0x6df17fc
        protected void ShowNotify(string stackId, int addAmount, int restAmount)
        {
            string stackName = global::I2.Loc.LocalizationManager.GetTermTranslation(_references.InventoryStackViews[stackId].Name);
            int added = addAmount - restAmount;
            if (added > 0)
            {
                _battleUiController.FollowNotify(string.Format(GatheredString, added, stackName), global::Assets.Core.Any.NotifyHud.NotifyHudType.Neutral);
            }
            if (restAmount > 0)
            {
                string fullTerm = global::I2.Loc.LocalizationManager.GetTermTranslation("inventory_stack_action_view_notify_inventory_full");
                _battleUiController.FollowNotify(string.Format(fullTerm, stackName, restAmount), global::Assets.Core.Any.NotifyHud.NotifyHudType.Bad);
            }
        }
    }
}
