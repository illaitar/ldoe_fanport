// PORTED_CLASS: Assets.Core.Game.Dialogs.DeliveryContracts.Descriptions.DeliveryContractsViewDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.DeliveryContracts.Descriptions
{
    public sealed class DeliveryContractsViewDescription : Description
    {
        public Descriptions<DeliveryViewDescription> Deliveries { get; }
        public Dictionary<string, DeliveryContractsEventViewDescription> Events { get; }
        public Dictionary<string, DeliveryContractsPenaltyViewDescription> Penalty { get; }
        public string PossibleRewardsTitle { get; }
        public string PossibleRewardsDescription { get; }
        public string CompleteRouteRewardsDialogTitle { get; }
        public string CompleteRouteRewardsDialogNotify { get; }
        public string CompleteRouteRewardsDialogCurrencyTerm { get; }
        public string ConfirmRefreshContentViewId { get; }

        // PORTED_RVA: 0x5209fac
        public DeliveryContractsViewDescription(IDictionary<string, object> descrNode)
            : base("delivery_contracts_view", descrNode)
        {
            Deliveries = CreateDescriptions<DeliveryViewDescription>(descrNode.GetNode("deliveries"));

            IDictionary<string, object> eventsNode = descrNode.GetNode("events");
            Events = new Dictionary<string, DeliveryContractsEventViewDescription>(eventsNode.Count);
            foreach (KeyValuePair<string, object> pair in eventsNode)
            {
                Events.Add(pair.Key, new DeliveryContractsEventViewDescription(pair.Key, (IDictionary<string, object>)pair.Value));
            }

            IDictionary<string, object> penaltyNode = descrNode.GetNode("penalty");
            Penalty = new Dictionary<string, DeliveryContractsPenaltyViewDescription>(penaltyNode.Count);
            foreach (KeyValuePair<string, object> pair in penaltyNode)
            {
                Penalty.Add(pair.Key, new DeliveryContractsPenaltyViewDescription((IDictionary<string, object>)pair.Value));
            }

            PossibleRewardsTitle = descrNode.GetString("possible_rewards_title", "");
            PossibleRewardsDescription = descrNode.GetString("possible_rewards_description", "");
            CompleteRouteRewardsDialogTitle = descrNode.GetString("complete_route_rewards_dialog_title", "");
            CompleteRouteRewardsDialogNotify = descrNode.GetString("complete_route_rewards_dialog_notify", "");
            CompleteRouteRewardsDialogCurrencyTerm = descrNode.GetString("complete_route_rewards_dialog_currency_term", "");
            ConfirmRefreshContentViewId = descrNode.GetString("confirm_refresh_content_view_id", "");
        }
    }
}
