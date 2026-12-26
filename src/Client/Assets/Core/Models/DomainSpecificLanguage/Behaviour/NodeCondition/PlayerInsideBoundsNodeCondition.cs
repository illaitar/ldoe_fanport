// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.PlayerInsideBoundsNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class PlayerInsideBoundsNodeCondition : BehaviourNodeCondition<PlayerInsideBoundsNodeConditionDescription>
    {
        // PORTED_RVA: 0x46c6ff0
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            Vector3 pos = player.Character.Position;
            pos.y = 0f;
            return _description.Bounds.Contains(pos);
        }

        // PORTED_RVA: 0x46c7094
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c7098
        public PlayerInsideBoundsNodeCondition()
        {
        }
    }
}
