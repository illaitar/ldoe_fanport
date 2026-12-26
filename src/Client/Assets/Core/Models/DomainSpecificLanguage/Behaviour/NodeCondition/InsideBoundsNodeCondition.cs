// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.InsideBoundsNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class InsideBoundsNodeCondition : BehaviourNodeCondition<InsideBoundsNodeConditionDescription>
    {
        // PORTED_RVA: 0x46c10f4
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            Vector3 position = behaviourOwner.Position;
            position.y = 0f;
            return _description.Bounds.Contains(position);
        }

        // PORTED_RVA: 0x46c1194
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c1198
        public InsideBoundsNodeCondition()
        {
        }
    }
}
