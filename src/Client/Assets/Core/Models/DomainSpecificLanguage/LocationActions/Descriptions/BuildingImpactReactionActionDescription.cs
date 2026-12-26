// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.BuildingImpactReactionActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class BuildingImpactReactionActionDescription : ImpactReactionActionDescription
    {
        public string DamageAmountId
        {
            // PORTED_RVA: 0x45d7698
            get;
        }

        public string LocationRewardId
        {
            // PORTED_RVA: 0x45d76a0
            get;
        }

        // PORTED_RVA: 0x45d76a8
        public BuildingImpactReactionActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            DamageAmountId = descrNode.GetString("damage_amount_id", string.Empty);
            LocationRewardId = descrNode.GetString("location_reward_id", string.Empty);
        }
    }
}
