// PORTED_CLASS: Assets.Core.Game.Dialogs.DeliveryContracts.Descriptions.DeliveryContractViewDescription
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Game.Shop.Views.Payment;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Game.Dialogs.DeliveryContracts.Descriptions
{
    public class DeliveryContractViewDescription
    {
        public int Difficulty { get; }
        public bool IsPremium { get; }
        public string Id { get; }
        public string Caption { get; }
        public string Description { get; }
        public string Icon { get; }
        public string RewardId { get; }
        public string StartRewardId { get; }
        public string CancelRewardId { get; }
        public string IsNotUsedRequirementId { get; }
        public string AvailableRequirementId { get; }
        public IRequirement StartRequirement { get; }
        public int RewardAmountLabel { get; }
        public int AdditionalRewardAmountLabel { get; }
        public string RewardResourceId { get; }
        public string AdditionalRewardResourceId { get; }
        public string OverrideInsuranceActionId { get; }
        public string EventsGroup { get; }
        public List<int> Max { get; }
        public List<string> AdditionalEvents { get; }
        public List<string> CargoAssociations { get; }
        public List<DeliveryContractPossibleRewardViewDescription> PossibleRewards { get; }
        public bool Seasonal { get; }
        public PaymentDescription RefreshPayment { get; }

        // PORTED_RVA: 0x5208fec
        public DeliveryContractViewDescription(string id, IDictionary<string, object> node)
        {
            Id = id;
            Difficulty = node.GetInt("difficulty", 0);
            IsPremium = node.GetBool("is_premium", false);
            Caption = node.GetString("caption", "");
            Description = node.GetString("description", "");
            Icon = node.GetString("icon", "");
            RewardId = node.GetString("reward_id", "");
            StartRewardId = node.GetString("start_reward_id", "");
            CancelRewardId = node.GetString("cancel_reward_id", "");
            IsNotUsedRequirementId = node.GetString("is_not_used_requirement_id", "");
            AvailableRequirementId = node.GetString("available_requirement_id", "");
            RewardAmountLabel = node.GetInt("reward_amount_label", 0);
            AdditionalRewardAmountLabel = node.GetInt("additional_reward_amount_label", 0);
            RewardResourceId = node.GetString("reward_resource_id", "");
            AdditionalRewardResourceId = node.GetString("additional_reward_resource_id", "");
            OverrideInsuranceActionId = node.GetString("override_insurance_action_id", "");
            EventsGroup = node.GetString("events_group", "");
            Max = node.GetIntList("max");
            AdditionalEvents = node.GetStringList("additional_events");

            IList<IDictionary<string, object>> possibleRewardsNodes = node.GetNodeList("possible_rewards");
            PossibleRewards = new List<DeliveryContractPossibleRewardViewDescription>(possibleRewardsNodes.Count);
            foreach (IDictionary<string, object> rewardNode in possibleRewardsNodes)
            {
                PossibleRewards.Add(new DeliveryContractPossibleRewardViewDescription(rewardNode));
            }

            CargoAssociations = node.GetStringList("cargo_associations");
            Seasonal = node.GetBool("seasonal", false);

            if (node.ContainsKey("refresh_payment"))
            {
                IDictionary<string, object> refreshPaymentNode = node.GetNode("refresh_payment");
                RefreshPayment = FactoryManager.Factory.Build<PaymentDescription>(refreshPaymentNode.GetString("type", ""), refreshPaymentNode);
            }

            IDictionary<string, object> startRequirementNode = node.TryGetNode("start_requirement", Consts.TrueRequirementNode);
            StartRequirement = FactoryManager.Factory.Build<IRequirement>(startRequirementNode.GetString("type", ""), startRequirementNode);
        }
    }
}
