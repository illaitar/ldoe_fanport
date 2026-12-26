// PORTED_CLASS: Assets.Core.Game.Dialogs.DeliveryContracts.Descriptions.DeliveryContractsEventViewDescription
using System.Collections.Generic;
using Assets.Core.Models.Identified;
using Extensions;

namespace Assets.Core.Game.Dialogs.DeliveryContracts.Descriptions
{
    public class DeliveryContractsEventViewDescription : Identified
    {
        public string Type { get; }
        public string Text { get; }
        public string Choice1 { get; }
        public string Choice2 { get; }
        public string SuccessText { get; }
        public string InsuranceText { get; }
        public string Penalty { get; }
        public string RequirementId { get; }
        public string RewardId { get; }
        public int Probability { get; }

        // PORTED_RVA: 0x5209bac
        public DeliveryContractsEventViewDescription(string id, IDictionary<string, object> node)
            : base(id)
        {
            Type = node.GetString("type", "");
            Text = node.GetString("text", "");
            Choice1 = node.GetString("choice_1", "");
            Choice2 = node.GetString("choice_2", "");
            SuccessText = node.GetString("success_text", "");
            InsuranceText = node.GetString("insurance_text", "");
            Penalty = node.GetString("penalty", "");
            RequirementId = node.GetString("requirement_id", "");
            RewardId = node.GetString("reward_id", "");
            Probability = node.GetInt("probability", 0);
        }
    }
}
