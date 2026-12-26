// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.PatrolTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class PatrolTreeNode : MultiplePointsMovementNodeBase<PatrolTreeNodeDescription>
    {
        // PORTED_RVA: 0x46990dc
        protected override bool CheckContinueTreeNodeRunning()
        {
            return _description.MoveOnCycle || _currentPointIndex < _pointsCount - 1;
        }

        // PORTED_RVA: 0x4699110
        protected override int FindNextPointIndex()
        {
            return (_currentPointIndex + 1) % _pointsCount;
        }

        // PORTED_RVA: 0x4699124
        protected override int GetFirstPointIndex(Player player, LocationModel location, CharacterModel owner)
        {
            return _description.StartWayFromClosestPoint ? FindClosesTargetPoint(player, location, owner) : 0;
        }

        // PORTED_RVA: 0x4699148
        private int FindClosesTargetPoint(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            float minDist = float.PositiveInfinity;
            int bestIndex = 0;
            for (int i = 0; i < _pointsCount; i++)
            {
                Vector3 pt = _description.Points.Generate(i, player, location, behaviourOwner, player.Context.Arguments);
                NavMeshPath path = new NavMeshPath();
                if (NavMesh.CalculatePath(behaviourOwner.Position, pt, behaviourOwner.AvatarDescription.AreaMask, path))
                {
                    float sqrDist = GetSqrPathDistance(path);
                    if (sqrDist < minDist)
                    {
                        minDist = sqrDist;
                        bestIndex = i;
                    }
                }
            }

            return bestIndex;
        }

        // PORTED_RVA: 0x4699324
        private float GetSqrPathDistance(NavMeshPath path)
        {
            if (path == null || path.corners.Length < 2)
            {
                return 0f;
            }

            float sqrDist = 0f;
            for (int i = 1; i < path.corners.Length; i++)
            {
                sqrDist += (path.corners[i - 1] - path.corners[i]).sqrMagnitude;
            }

            return sqrDist;
        }

        // PORTED_RVA: 0x4699430
        public PatrolTreeNode()
        {
        }
    }
}
