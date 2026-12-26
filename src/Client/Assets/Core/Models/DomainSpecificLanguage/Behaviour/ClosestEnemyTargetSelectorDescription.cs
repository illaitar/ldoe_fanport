// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.ClosestEnemyTargetSelectorDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public class ClosestEnemyTargetSelectorDescription : EnemyTargetSelectorDescription
    {
        private readonly bool _allAvatars;

        // PORTED_RVA: 0x4678a98
        public bool AllAvatars => _allAvatars;

        // PORTED_RVA: 0x46789b0
        public ClosestEnemyTargetSelectorDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _allAvatars = descrNode.GetBool("all_avatars", false);
        }
    }
}
