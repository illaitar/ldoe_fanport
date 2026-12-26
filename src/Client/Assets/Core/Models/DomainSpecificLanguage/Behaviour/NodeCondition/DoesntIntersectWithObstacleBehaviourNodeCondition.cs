// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.DoesntIntersectWithObstacleBehaviourNodeCondition
using System.Diagnostics;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class DoesntIntersectWithObstacleBehaviourNodeCondition : BehaviourNodeCondition<DoesntIntersectWithObstacleBehaviourNodeConditionDescription>
    {
        // PORTED_RVA: 0x46bf1d4
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            CharacterModel target = GetTarget(player, location, behaviourOwner);
            if (target == null)
            {
                return false;
            }

            if (_description.ObstacleLayers == null)
            {
                return true;
            }

            Vector3 targetPos = target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            Vector3 ownerPos = behaviourOwner.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            Vector3 direction = (targetPos - ownerPos).normalized;
            DrawDebug(ownerPos, direction);
            return !Physics.Raycast(ownerPos + Vector3.up * _description.Height, direction.normalized, Vector3.Distance(ownerPos, targetPos), LayerMask.GetMask(_description.ObstacleLayers));
        }

        // PORTED_RVA: 0x46bf70c
        [Conditional("UNITY_EDITOR")]
        private void DrawDebug(Vector3 sourcePosition, Vector3 direction)
        {
            global::UnityEngine.Debug.DrawRay(sourcePosition + Vector3.up * 0.6f, direction);
        }

        // PORTED_RVA: 0x46bf814
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46bf660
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

        // PORTED_RVA: 0x46bf818
        public DoesntIntersectWithObstacleBehaviourNodeCondition()
        {
        }
    }
}
