// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.DistanceToUniqueAvatarCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class DistanceToUniqueAvatarCondition : BehaviourNodeCondition<DistanceToUniqueAvatarConditionDescription>
    {
        // PORTED_RVA: 0x46bec7c
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            foreach (CharacterModel character in location.Characters)
            {
                if (character.AvatarDescription.Id != _description.Avatar)
                {
                    continue;
                }

                if (_description.CheckOnlyAlive && character.IsDead)
                {
                    continue;
                }

                if (Vector3.Distance(character.Position, behaviourOwner.Position) <= _description.Distance)
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x46bf054
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46bf058
        public DistanceToUniqueAvatarCondition()
        {
        }
    }
}
