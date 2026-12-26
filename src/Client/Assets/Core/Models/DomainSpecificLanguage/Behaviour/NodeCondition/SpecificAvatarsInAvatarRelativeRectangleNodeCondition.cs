// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.SpecificAvatarsInAvatarRelativeRectangleNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class SpecificAvatarsInAvatarRelativeRectangleNodeCondition : BehaviourNodeCondition<SpecificAvatarsInAvatarRelativeRectangleNodeConditionDescription>
    {
        // PORTED_RVA: 0x46c7cb0
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            Bounds bounds = new Bounds(_description.RectCenter, new Vector3(_description.RectSideExtends, 10f, _description.RectForwardExtends));
            foreach (CharacterModel character in location.Characters)
            {
                if (_description.Avatars.Contains(character.AvatarDescription.Id))
                {
                    Quaternion invRot = Quaternion.Inverse(Quaternion.Euler(behaviourOwner.Rotation));
                    if (bounds.Contains(invRot * (character.Position - behaviourOwner.Position)))
                    {
                        return true;
                    }
                }
            }

            if (_description.Avatars.Contains(player.Character.AvatarDescription.Id))
            {
                Quaternion invRot = Quaternion.Inverse(Quaternion.Euler(behaviourOwner.Rotation));
                if (bounds.Contains(invRot * (player.Character.Position - behaviourOwner.Position)))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x46c8230
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c8234
        public SpecificAvatarsInAvatarRelativeRectangleNodeCondition()
        {
        }
    }
}
