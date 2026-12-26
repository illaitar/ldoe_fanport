// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.HDStuckInPathToTargetBehaviourNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class HDStuckInPathToTargetBehaviourNodeCondition : BehaviourNodeCondition<HDStuckInPathToTargetBehaviourNodeConditionDescription>
    {
        private double _indentSqr;

        // PORTED_RVA: 0x46c0640
        protected override void OnInit()
        {
            _indentSqr = _description.Indent * _description.Indent;
        }

        // PORTED_RVA: 0x46c0694
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            CharacterModel target = GetTarget(player, location, behaviourOwner);
            if (target == null)
            {
                return false;
            }

            float sqrDist = (behaviourOwner.Position - target.Position).sqrMagnitude;
            float weaponRange = GetAttackRange(player, behaviourOwner);
            if (sqrDist <= _indentSqr || sqrDist <= weaponRange * weaponRange)
            {
                return false;
            }

            int areaMask = behaviourOwner.AvatarDescription.AreaMask;
            int step = (int)(360f / _description.Definition);
            for (int angle = Random.Range(0, step); angle <= 360; angle += step)
            {
                if (FindOffsetPath(location, target.Position, behaviourOwner.Position, weaponRange, angle, areaMask))
                {
                    return false;
                }
            }

            Vector3[] path = location.FindPath(behaviourOwner.Position, target.Position, 0.5f, areaMask);
            return path == null || path.Length < 2;
        }

        // PORTED_RVA: 0x46c0a84
        private bool FindOffsetPath(LocationModel location, Vector3 targetPosition, Vector3 sourcePosition, float weaponRange, int angle, int areaMask)
        {
            Vector3 offset = Vector3.Distance(targetPosition, sourcePosition) <= weaponRange
                ? Vector3.zero
                : Quaternion.Euler(0f, angle, 0f) * (targetPosition - sourcePosition).normalized * (weaponRange * 0.9f);
            Vector3[] path = location.FindPath(sourcePosition, targetPosition - offset, 0.5f, areaMask);
            return path != null && path.Length > 1;
        }

        // PORTED_RVA: 0x46c0c98
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c08b0
        private CharacterModel GetTarget(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            if (behaviourOwner.TargetPlayer)
            {
                return player.Character;
            }

            string targetIndex = behaviourOwner.TargetIndex;
            if (string.IsNullOrEmpty(targetIndex))
            {
                return null;
            }

            return location.Characters.GetItem(targetIndex);
        }

        // PORTED_RVA: 0x46c095c
        private float GetAttackRange(Player player, CharacterModel character)
        {
            return player.References.WeaponStatAmounts["attack_range"].Generate(player, character.Weapon, character.WeaponStack);
        }

        // PORTED_RVA: 0x46c0c9c
        public HDStuckInPathToTargetBehaviourNodeCondition()
        {
        }
    }
}
