// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.EnemyTargetSelectorDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public class EnemyTargetSelectorDescription : TargetSelectorDescription
    {
        public List<string> AvatarsDetect;

        // PORTED_RVA: 0x4678a24
        public EnemyTargetSelectorDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            AvatarsDetect = descrNode.GetStringList("avatars_detect");
        }
    }
}
