// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CircularSaw.CircularSawDialogViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.CircularSaw
{
    public class CircularSawDialogViewDescription
    {
        // PORTED_RVA: 0x5149d80
        public IInventoriesGetter InventoriesGetter { get; }

        // PORTED_RVA: 0x5149d88
        public string TakeDragBoxResolverId { get; }

        // PORTED_RVA: 0x5149d90
        public string NotEnoughStacksString { get; }

        // PORTED_RVA: 0x5149d98
        public string PutDragBoxNotificationTerm { get; }

        // PORTED_RVA: 0x5149da0
        public string InventoryFullNotificationTerm { get; }

        // PORTED_RVA: 0x5149da8
        public string AutofillConfirmContentViewNodeId { get; }

        // PORTED_RVA: 0x5149db0
        public string StartConfirmContentViewNodeId { get; }

        // PORTED_RVA: 0x5149db8
        public string WarningDescriptionId { get; }

        // PORTED_RVA: 0x5149dc0
        public string ReputationConverterId { get; }

        // PORTED_RVA: 0x5149dc8
        public string ReputationIconId { get; }

        // PORTED_RVA: 0x5149dd0
        public int RewardsReputationState { get; }

        // PORTED_RVA: 0x5147400
        public CircularSawDialogViewDescription(IDictionary<string, object> descrNode)
        {
            IDictionary<string, object> inventoriesGetterNode = descrNode.TryGetNode("inventories_getter");
            InventoriesGetter = FactoryManager.Factory.Build<IInventoriesGetter>(inventoriesGetterNode.GetString("type"), inventoriesGetterNode);
            TakeDragBoxResolverId = descrNode.GetString("take_drag_box_resolver_id", string.Empty);
            NotEnoughStacksString = descrNode.GetString("not_enough_stacks_string", string.Empty);
            PutDragBoxNotificationTerm = descrNode.GetString("put_drag_box_notification_term", string.Empty);
            InventoryFullNotificationTerm = descrNode.GetString("inventory_full_notification_term", string.Empty);
            AutofillConfirmContentViewNodeId = descrNode.GetString("autofill_confirm_content_view_node_id", string.Empty);
            StartConfirmContentViewNodeId = descrNode.GetString("start_confirm_content_view_node_id", string.Empty);
            WarningDescriptionId = descrNode.GetString("warning_description_id", string.Empty);
            ReputationConverterId = descrNode.GetString("reputation_converter_id", string.Empty);
            ReputationIconId = descrNode.GetString("reputation_icon_id", string.Empty);
            RewardsReputationState = descrNode.GetInt("rewards_reputation_state", 1);
        }
    }
}
