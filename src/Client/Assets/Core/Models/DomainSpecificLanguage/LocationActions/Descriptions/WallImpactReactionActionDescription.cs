// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.WallImpactReactionActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class WallImpactReactionActionDescription : BuildingImpactReactionActionDescription
    {
        public int MaxVulnerableGrade
        {
            // PORTED_RVA: 0x45e737c
            get;
        }

        // PORTED_RVA: 0x45e7384
        public WallImpactReactionActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            MaxVulnerableGrade = descrNode.GetInt("max_vulnerable_grade");
        }
    }
}
