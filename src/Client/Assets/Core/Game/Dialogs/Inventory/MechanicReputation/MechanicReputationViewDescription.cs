// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicReputationViewDescription
namespace Assets.Core.Game.Dialogs.Inventory.MechanicReputation
{
    public sealed class MechanicReputationViewDescription
    {
        public string GlobalTimerId
        {
            // PORTED_RVA: 0x50ba8bc
            get;
        }
        public string ResourceId
        {
            // PORTED_RVA: 0x50ba8c4
            get;
        }
        public string LastLocationResetTsResourceId
        {
            // PORTED_RVA: 0x50ba8cc
            get;
        }
        public string PerksMessage
        {
            // PORTED_RVA: 0x50ba8d4
            get;
        }
        public string ExchangeMessage
        {
            // PORTED_RVA: 0x50ba8dc
            get;
        }
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Inventory.Exchange.StackForExchangeDescription> FirstRowStacks
        {
            // PORTED_RVA: 0x50ba8e4
            get;
        }
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Inventory.Exchange.StackForExchangeDescription> SecondRowStacks
        {
            // PORTED_RVA: 0x50ba8ec
            get;
        }
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Inventory.Exchange.StackForExchangeDescription> ThirdRowStacks
        {
            // PORTED_RVA: 0x50ba8f4
            get;
        }
        public string NpcName
        {
            // PORTED_RVA: 0x50ba8fc
            get;
        }
        public global::System.Collections.Generic.IDictionary<int, string> LevelsDescription
        {
            // PORTED_RVA: 0x50ba904
            get;
        }
        public string DefaultLevelDescription
        {
            // PORTED_RVA: 0x50ba90c
            get;
        }
        public string TransportId
        {
            // PORTED_RVA: 0x50ba914
            get;
        }
        public string LimitsSource
        {
            // PORTED_RVA: 0x50ba91c
            get;
        }
        public string ExchangeId
        {
            // PORTED_RVA: 0x50ba924
            get;
        }
        public string AnalyticsCategory
        {
            // PORTED_RVA: 0x50ba92c
            get;
        }
        public string StatsDialogId
        {
            // PORTED_RVA: 0x50ba934
            get;
        }
        public string PanelId
        {
            // PORTED_RVA: 0x50ba93c
            get;
        }

        // PORTED_RVA: 0x50b8b0c
        public MechanicReputationViewDescription(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            GlobalTimerId = global::Extensions.RawNodeExtension.GetString(descrNode, "global_timer_id", string.Empty);

            var firstRowNodes = global::Extensions.RawNodeExtension.GetNodeList(descrNode, "first_row_stacks_for_exchange");
            FirstRowStacks = new global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Inventory.Exchange.StackForExchangeDescription>(firstRowNodes.Count);
            foreach (var node in firstRowNodes)
            {
                FirstRowStacks.Add(new global::Assets.Core.Game.Dialogs.Inventory.Exchange.StackForExchangeDescription(node));
            }

            var secondRowNodes = global::Extensions.RawNodeExtension.GetNodeList(descrNode, "second_row_stacks_for_exchange");
            SecondRowStacks = new global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Inventory.Exchange.StackForExchangeDescription>(secondRowNodes.Count);
            foreach (var node in secondRowNodes)
            {
                SecondRowStacks.Add(new global::Assets.Core.Game.Dialogs.Inventory.Exchange.StackForExchangeDescription(node));
            }

            var thirdRowNodes = global::Extensions.RawNodeExtension.GetNodeList(descrNode, "third_row_stacks_for_exchange");
            ThirdRowStacks = new global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Inventory.Exchange.StackForExchangeDescription>(thirdRowNodes.Count);
            foreach (var node in thirdRowNodes)
            {
                ThirdRowStacks.Add(new global::Assets.Core.Game.Dialogs.Inventory.Exchange.StackForExchangeDescription(node));
            }

            ResourceId = global::Extensions.RawNodeExtension.GetString(descrNode, "resource_id", string.Empty);
            LastLocationResetTsResourceId = global::Extensions.RawNodeExtension.GetString(descrNode, "last_location_reset_ts_resource_id", string.Empty);
            PerksMessage = global::Extensions.RawNodeExtension.GetString(descrNode, "perks_message", string.Empty);
            ExchangeMessage = global::Extensions.RawNodeExtension.GetString(descrNode, "exchange_message", string.Empty);
            NpcName = global::Extensions.RawNodeExtension.GetString(descrNode, "npc_name", string.Empty);
            LevelsDescription = global::Extensions.RawNodeExtension.GetDictionaryIntString(descrNode, "levels_description");
            DefaultLevelDescription = global::Extensions.RawNodeExtension.GetString(descrNode, "default_level_description", string.Empty);
            TransportId = global::Extensions.RawNodeExtension.GetString(descrNode, "transport_id", "motorcycle");
            LimitsSource = global::Extensions.RawNodeExtension.GetString(descrNode, "limits_source", "location");
            ExchangeId = global::Extensions.RawNodeExtension.GetString(descrNode, "exchange_id", "mechanic_box");
            AnalyticsCategory = global::Extensions.RawNodeExtension.GetString(descrNode, "analytics_category", "chopper");
            StatsDialogId = global::Extensions.RawNodeExtension.GetString(descrNode, "stats_dialog_id", "motorcycle_mods_stats");
            PanelId = global::Extensions.RawNodeExtension.GetString(descrNode, "panel_id", "mechanic_reputation");
        }
    }
}
