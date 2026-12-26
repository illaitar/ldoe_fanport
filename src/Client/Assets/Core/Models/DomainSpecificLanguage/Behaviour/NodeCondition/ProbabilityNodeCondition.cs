// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.ProbabilityNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class ProbabilityNodeCondition : BehaviourNodeCondition<ProbabilityNodeConditionDescription>
    {
        // PORTED_RVA: 0x46c7794
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            return Random.Range(0f, 1f) <= _description.Probability;
        }

        // PORTED_RVA: 0x46c77cc
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c77d0
        public ProbabilityNodeCondition()
        {
        }
    }
}
