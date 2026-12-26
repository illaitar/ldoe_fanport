// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.DistanceToPlayerCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class DistanceToPlayerCondition : BehaviourNodeCondition<DistanceToPlayerConditionDescription>
    {
        // PORTED_RVA: 0x46be944
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            return Vector3.Distance(player.Character.Position, behaviourOwner.Position) <= _description.Distance.Generate(behaviourOwner);
        }

        // PORTED_RVA: 0x46bead4
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46bead8
        public DistanceToPlayerCondition()
        {
        }
    }
}
