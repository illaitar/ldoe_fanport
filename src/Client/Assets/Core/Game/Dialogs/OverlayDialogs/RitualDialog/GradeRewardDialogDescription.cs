// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog.GradeRewardDialogDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog
{
    internal sealed class GradeRewardDialogDescription
    {
        // PORTED_RVA: 0x4f39b50
        public ISyncPriceAction PriceAction { get; }

        // PORTED_RVA: 0x4f39b58
        public IReward ClaimFreeRewardsReward { get; }

        // PORTED_RVA: 0x4f39b60
        public string DescriptionTerm { get; }

        // PORTED_RVA: 0x4f39b68
        public bool IsSingleResource { get; }

        // PORTED_RVA: 0x4f39b70
        public bool IsSendGradeRewardToInbox { get; }

        // PORTED_RVA: 0x4f39b78
        public string NotEnoughResourceShopCategory { get; }

        // PORTED_RVA: 0x4f39b80
        public string NotEnoughSingleResourceTerm { get; }

        // PORTED_RVA: 0x4f39b88
        public string InventoryFullTerm { get; }

        // PORTED_RVA: 0x4f39b90
        public string SendToInboxNotifyWindowId { get; }

        // PORTED_RVA: 0x4f39b98
        public string SyncAnalytics { get; }

        // PORTED_RVA: 0x4f39ba0
        public IActionDescription ClientAction { get; }

        // PORTED_RVA: 0x4f37fd8
        public GradeRewardDialogDescription(GameManager gameManager, IDictionary<string, object> descrNode)
        {
            ClaimFreeRewardsReward = Description.BuildTypedDescription<IReward>(descrNode.TryGetNode("claim_free_rewards_reward"));
            DescriptionTerm = descrNode.GetString("description_term", "");
            NotEnoughSingleResourceTerm = descrNode.GetString("not_enough_resource_term", "");
            InventoryFullTerm = descrNode.GetString("inventory_full_term", "");
            SendToInboxNotifyWindowId = descrNode.GetString("send_to_inbox_notify_window_id", "");
            NotEnoughResourceShopCategory = descrNode.GetString("not_enough_resource_shop_category", "");
            SyncAnalytics = descrNode.GetString("sync_analytics", "");
            IsSingleResource = descrNode.GetBool("is_single_resource", false);
            IsSendGradeRewardToInbox = descrNode.GetBool("is_send_grade_reward_to_inbox", false);
            PriceAction = gameManager.References.SyncActions[descrNode.GetString("price_action_id", "")];
            ClientAction = gameManager.References.Actions[descrNode.GetString("client_action_id", "")];
        }
    }
}
