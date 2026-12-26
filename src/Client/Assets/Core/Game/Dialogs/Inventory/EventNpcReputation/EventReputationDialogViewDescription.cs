// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EventNpcReputation.EventReputationDialogViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.Inventory.Exchange;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.EventNpcReputation
{
    public class EventReputationDialogViewDescription
    {
        // PORTED_RVA: 0x50df578
        public string Image { get; }
        // PORTED_RVA: 0x50df580
        public string Message { get; }
        // PORTED_RVA: 0x50df588
        public string NpcName { get; }
        // PORTED_RVA: 0x50df590
        public string ResourceId { get; }
        // PORTED_RVA: 0x50df598
        public IDictionary<int, string> LevelsDescription { get; }
        // PORTED_RVA: 0x50df5a0
        public string DefaultLevelDescription { get; }
        // PORTED_RVA: 0x50df5a8
        public string GlobalTimerId { get; }
        // PORTED_RVA: 0x50df5b0
        public string AnalyticsCategory { get; }
        // PORTED_RVA: 0x50df5b8
        public string ExchangeGroupId { get; }
        // PORTED_RVA: 0x50df5c0
        public string LastLocationResetTsResourceId { get; }
        // PORTED_RVA: 0x50df5c8
        public string CalendarModelId { get; }
        // PORTED_RVA: 0x50df5d0
        public string ExpiredNotifyContentId { get; }
        // PORTED_RVA: 0x50df5d8
        public IInventoriesGetter InventoriesGetter { get; }
        // PORTED_RVA: 0x50df5e0
        public List<StackForExchangeDescription> FirstRowStacks { get; }
        // PORTED_RVA: 0x50df5e8
        public List<StackForExchangeDescription> SecondRowStacks { get; }
        // PORTED_RVA: 0x50df5f0
        public string WarningDescriptionId { get; }

        // PORTED_RVA: 0x50d5a78
        public EventReputationDialogViewDescription(IDictionary<string, object> descrNode)
        {
            Image = descrNode.GetString("image");
            Message = descrNode.GetString("message");
            NpcName = descrNode.GetString("npc_name");
            ResourceId = descrNode.GetString("resource_id");
            LevelsDescription = descrNode.GetDictionaryIntString("levels_description");
            DefaultLevelDescription = descrNode.GetString("default_level_description");
            GlobalTimerId = descrNode.GetString("global_timer_id");
            AnalyticsCategory = descrNode.GetString("analytics_category");
            ExchangeGroupId = descrNode.GetString("exchange_group_id");
            LastLocationResetTsResourceId = descrNode.GetString("last_location_reset_ts_resource_id");
            CalendarModelId = descrNode.GetString("calendar_model_id");
            ExpiredNotifyContentId = descrNode.GetString("expired_notify_content_id");
            WarningDescriptionId = descrNode.GetString("warning_description_id");
            IDictionary<string, object> inventoriesGetterNode = descrNode.TryGetNode("inventories_getter");
            InventoriesGetter = FactoryManager.Factory.Build<IInventoriesGetter>(inventoriesGetterNode.GetString("type"), inventoriesGetterNode);
            IList<IDictionary<string, object>> firstRowNodes = descrNode.GetNodeList("first_row_stacks_for_exchange");
            FirstRowStacks = new List<StackForExchangeDescription>(firstRowNodes.Count);
            foreach (IDictionary<string, object> node in firstRowNodes)
            {
                FirstRowStacks.Add(new StackForExchangeDescription(node));
            }
            IList<IDictionary<string, object>> secondRowNodes = descrNode.GetNodeList("second_row_stacks_for_exchange");
            SecondRowStacks = new List<StackForExchangeDescription>(secondRowNodes.Count);
            foreach (IDictionary<string, object> node in secondRowNodes)
            {
                SecondRowStacks.Add(new StackForExchangeDescription(node));
            }
        }
    }
}
