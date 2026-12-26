// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.StuckInPathToTargetBehaviourNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class StuckInPathToTargetBehaviourNodeCondition : BehaviourNodeCondition<StuckInPathToTargetBehaviourNodeConditionDescription>
    {
        private double _indentSqr;

        // PORTED_RVA: 0x46c902c
        protected override void OnInit()
        {
            float indent = _description.Indent;
            _indentSqr = indent * indent;
        }

        // PORTED_RVA: 0x46c9080
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            CharacterModel target = GetTarget(player, location, behaviourOwner);
            if (target == null)
            {
                return false;
            }
            if ((behaviourOwner.Position - target.Position).sqrMagnitude <= _indentSqr)
            {
                return false;
            }
            Vector3[] path = location.FindPath(behaviourOwner.Position, target.Position, 0.5f, behaviourOwner.AvatarDescription.AreaMask);
            return path == null || path.Length < 2;
        }

        // PORTED_RVA: 0x46c9234
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c9188
        private CharacterModel GetTarget(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            if (behaviourOwner.TargetPlayer)
            {
                return player.Character;
            }
            if (string.IsNullOrEmpty(behaviourOwner.TargetIndex))
            {
                return null;
            }
            return location.Characters.GetItem(behaviourOwner.TargetIndex);
        }

        // PORTED_RVA: 0x46c9238
        public StuckInPathToTargetBehaviourNodeCondition()
        {
        }
    }
}
