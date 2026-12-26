// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.LineOfSightDetectTargetTreeNode
using Assets.Core.Models.Characters;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public sealed class LineOfSightDetectTargetTreeNode : DetectTargetTreeNodeBase<LineOfSightDetectTargetTreeNodeDescription>
    {
        private static readonly string[] _obstacleLayers;
        private static int? _obstacleLayerMask;

        // PORTED_RVA: 0x4695a00
        static LineOfSightDetectTargetTreeNode()
        {
            _obstacleLayers = new string[] { "AttackCollider" };
        }

        // PORTED_RVA: 0x46955ec
        protected override bool CheckTarget(CharacterModel possibleTarget, CharacterModel behaviourOwner)
        {
            return base.CheckTarget(possibleTarget, behaviourOwner) && HasLineOfSight(possibleTarget, behaviourOwner);
        }

        // PORTED_RVA: 0x4695674
        private bool HasLineOfSight(CharacterModel possibleTarget, CharacterModel behaviourOwner)
        {
            Vector3 offset = Vector3.up * _description.LineOfSightHeight;
            Vector3 origin = behaviourOwner.Position + offset;
            Vector3 dest = possibleTarget.Position + offset;
            Vector3 delta = dest - origin;
            float dist = delta.magnitude;
            if (dist <= Mathf.Epsilon)
            {
                return true;
            }

            if (!_obstacleLayerMask.HasValue)
            {
                _obstacleLayerMask = LayerMask.GetMask(_obstacleLayers);
            }

            return !Physics.Raycast(origin, delta.normalized, dist, _obstacleLayerMask.Value);
        }

        // PORTED_RVA: 0x46959b8
        public LineOfSightDetectTargetTreeNode()
        {
        }
    }
}
