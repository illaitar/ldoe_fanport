// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.DetectEnemyConeCondition
using System.Linq;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class DetectEnemyConeCondition : BehaviourNodeCondition<DetectEnemyConeConditionDescription>
    {
        // PORTED_RVA: 0x46bc6a4
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            if (CheckDetection(player.Character, behaviourOwner))
            {
                return true;
            }

            return location.Characters.Any(character => CheckDetection(character, behaviourOwner));
        }

        // PORTED_RVA: 0x46bcc60
        public bool CheckDetection(CharacterModel character, CharacterModel behaviourOwner)
        {
            if (character == behaviourOwner)
            {
                return false;
            }

            if (!_description.CheckCharacter(character))
            {
                return false;
            }

            if (!_description.CheckDistance(character, behaviourOwner))
            {
                return false;
            }

            return _description.CheckAngle(behaviourOwner, character);
        }

        // PORTED_RVA: 0x46bccd4
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46bccd8
        public DetectEnemyConeCondition()
        {
        }
    }
}
