// PORTED_CLASS: Assets.Core.Game.Dialogs.DeliveryContracts.Descriptions.DeliveryViewDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Game.Dialogs.DeliveryContracts.Descriptions
{
    public sealed class DeliveryViewDescription : Description
    {
        public string RandomId { get; }
        public int ContractsQuantity { get; }
        public int SeasonalContractPositionCycle { get; }
        public string GlobalTimerId { get; }
        public IReward DeliveryResetReward { get; }
        public IRequirement DeliveryResetAvailableRequirement { get; }
        public string PriceResourceId { get; }
        public string PlayerStorageId { get; }
        public string PlayerInventoryId { get; }
        public string InsuranceActionId { get; }
        public string InsuranceCurrencyIcon { get; }
        public string StartDeliveryText { get; }
        public string ProcessDeliveryText { get; }
        public string CurrencyNotifyDialogId { get; }
        public string PackingPanelDescriptionTerm { get; }
        public string ConfirmResourcePayDialogId { get; }
        public string SeasonRequirementId { get; }
        public string ReputationLevelTerm { get; }
        public string ReputationResourceId { get; }
        public Dictionary<string, List<string>> EventGroups { get; }
        public Dictionary<string, DeliveryContractViewDescription> Contracts { get; }
        public Dictionary<string, DeliveryContractCargoBoxViewDescription> CargoBox { get; }
        public List<DeliveryContractCargoSlotViewDescription> CargoSlots { get; }
        public string ConfirmPaymentDialogContentViewId { get; }
        public string TutorialId { get; }
        public string CargoPremiumBoxId { get; }
        public bool ShowMinMaxPossibleReputation { get; }
        public bool ShowPossibleRewards { get; }
        public bool ShowClaimedRewards { get; }
        public bool RandomizeContracts { get; }
        public bool ShowActiveContractsFirst { get; }
        public string AnalyticsCategory { get; }
        public string AnalyticsDialogShowLabel { get; }

        // PORTED_RVA: 0x520aa98
        public DeliveryViewDescription(string id, IDictionary<string, object> node)
            : base(id, node)
        {
            IDictionary<string, object> settingsNode = node.GetNode("settings");
            RandomId = settingsNode.GetString("random_id", "");
            ContractsQuantity = settingsNode.GetInt("contracts_quantity", 0);
            SeasonalContractPositionCycle = settingsNode.GetInt("seasonal_contract_position_cycle", 0);
            GlobalTimerId = settingsNode.GetString("global_timer_id", "");
            DeliveryResetReward = BuildTypedDescription<IReward>(settingsNode.GetNode("delivery_reset_reward"));
            DeliveryResetAvailableRequirement = BuildTypedDescription<IRequirement>(settingsNode.GetNode("delivery_reset_available_requirement"));
            PriceResourceId = settingsNode.GetString("price_resource_id", "");
            PlayerStorageId = settingsNode.GetString("player_storage_id", "");
            PlayerInventoryId = settingsNode.GetString("player_inventory_id", "");
            InsuranceActionId = settingsNode.GetString("insurance_action_id", "");
            InsuranceCurrencyIcon = settingsNode.GetString("insurance_currency_icon", "");
            StartDeliveryText = settingsNode.GetString("start_delivery_text", "");
            ProcessDeliveryText = settingsNode.GetString("process_delivery_text", "");
            CurrencyNotifyDialogId = settingsNode.GetString("currency_notify_dialog_id", "");
            PackingPanelDescriptionTerm = settingsNode.GetString("packing_panel_description_term", "genesis_reputation_cargo_description");
            ConfirmResourcePayDialogId = settingsNode.GetString("confirm_resource_pay_dialog_id", "");
            SeasonRequirementId = settingsNode.GetString("season_requirement_id", "");
            ReputationLevelTerm = settingsNode.GetString("reputation_level_term", "");
            ReputationResourceId = settingsNode.GetString("reputation_resource_id", "");
            ConfirmPaymentDialogContentViewId = settingsNode.GetString("confirm_payment_dialog_content_view_id", "");
            TutorialId = settingsNode.GetString("tutorial_id", "");
            CargoPremiumBoxId = settingsNode.GetString("cargo_premium_box_id", "delivery_premium_box");
            ShowMinMaxPossibleReputation = settingsNode.GetBool("show_min_max_possible_reputation", false);
            ShowPossibleRewards = settingsNode.GetBool("show_possible_rewards", false);
            ShowClaimedRewards = settingsNode.GetBool("show_claimed_rewards", false);
            RandomizeContracts = settingsNode.GetBool("randomize_contracts", true);
            ShowActiveContractsFirst = settingsNode.GetBool("show_active_contracts_first", true);
            AnalyticsCategory = settingsNode.GetString("analytics_category", "");
            AnalyticsDialogShowLabel = settingsNode.GetString("analytics_dialog_show_label", "");

            IDictionary<string, object> contractsNode = node.GetNode("contracts");
            Contracts = new Dictionary<string, DeliveryContractViewDescription>(contractsNode.Count);
            foreach (KeyValuePair<string, object> pair in contractsNode)
            {
                Contracts.Add(pair.Key, new DeliveryContractViewDescription(pair.Key, (IDictionary<string, object>)pair.Value));
            }

            IList<IDictionary<string, object>> cargoSlotsNode = node.GetNodeList("cargo_slots");
            CargoSlots = new List<DeliveryContractCargoSlotViewDescription>(cargoSlotsNode.Count);
            for (int i = 0; i < cargoSlotsNode.Count; i++)
            {
                CargoSlots.Add(new DeliveryContractCargoSlotViewDescription(i, cargoSlotsNode[i]));
            }

            IDictionary<string, object> cargoBoxesNode = node.GetNode("cargo_boxes");
            CargoBox = new Dictionary<string, DeliveryContractCargoBoxViewDescription>(cargoBoxesNode.Count);
            foreach (KeyValuePair<string, object> pair in cargoBoxesNode)
            {
                CargoBox.Add(pair.Key, new DeliveryContractCargoBoxViewDescription((IDictionary<string, object>)pair.Value));
            }

            IDictionary<string, object> eventsGroupsNode = node.GetNode("events_groups");
            EventGroups = new Dictionary<string, List<string>>(eventsGroupsNode.Count);
            foreach (string key in eventsGroupsNode.Keys)
            {
                EventGroups.Add(key, eventsGroupsNode.GetStringList(key));
            }
        }
    }
}
