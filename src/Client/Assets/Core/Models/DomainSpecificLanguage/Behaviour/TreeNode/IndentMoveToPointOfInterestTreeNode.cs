// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.IndentMoveToPointOfInterestTreeNode
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class IndentMoveToPointOfInterestTreeNode : MoveToPointOfInterestTreeNodeBase<IndentMoveToPointOfInterestTreeNodeDescription>
    {
        private const float _indentThreshold = 0.001f;

        // PORTED_RVA: 0x46940c0
        protected override bool CheckComplete(double sqrDistance)
        {
            float indent = _description.Indent;
            return sqrDistance * 0.5 - indent * indent <= _indentThreshold;
        }

        // PORTED_RVA: 0x4694138
        protected override Vector3[] FindPath(LocationModel location, CharacterModel behaviourOwner, Vector3 sourcePosition, Vector3 targetPosition)
        {
            Vector3 dir = (targetPosition - sourcePosition).normalized;
            Vector3 end = sourcePosition + dir * _description.Indent;
            List<Vector3> foundPath = null;
            for (int i = 0; i < 10; i++)
            {
                Vector3 probe = Vector3.Lerp(sourcePosition, end, i * 0.1f);
                if (TryGetNavMeshPath(location, behaviourOwner, probe, targetPosition, out foundPath))
                {
                    float pathDistance = CalculatePathDistance(foundPath);
                    if (!_description.AllowStraightFollowing || Mathf.Abs(pathDistance - Vector3.Distance(sourcePosition, targetPosition)) <= _description.NavmeshPathDistanceThreshold)
                    {
                        return foundPath.ToArray();
                    }

                    return new Vector3[] { sourcePosition, targetPosition };
                }
            }

            return null;
        }

        // PORTED_RVA: 0x469494c
        private static float CalculatePathDistance(IReadOnlyList<Vector3> path)
        {
            float dist = 0f;
            for (int i = 0; i < path.Count - 1; i++)
            {
                dist += Vector3.Distance(path[i], path[i + 1]);
            }

            return dist;
        }

        // PORTED_RVA: 0x4694430
        private bool TryGetNavMeshPath(LocationModel location, CharacterModel behaviourOwner, Vector3 sourcePosition, Vector3 targetPosition, out List<Vector3> foundPath)
        {
            Vector3[] rawPath = location.FindPath(sourcePosition, targetPosition, _description.Indent, behaviourOwner.AvatarDescription.AreaMask);
            if (rawPath == null)
            {
                foundPath = null;
                return false;
            }

            foundPath = new List<Vector3>(rawPath);
            Vector3 lastRemoved = Vector3.zero;
            bool removed = false;
            for (int i = foundPath.Count - 1; i >= 0; i--)
            {
                Vector3 pt = foundPath[i];
                bool inside = Vector3.Distance(targetPosition, pt) < _description.Indent - _indentThreshold;
                if (inside)
                {
                    foundPath.RemoveAt(i);
                    removed = true;
                    lastRemoved = pt;
                }
                else if (removed)
                {
                    Bounds bounds = new Bounds(targetPosition, Vector3.one * _description.Indent);
                    if (!bounds.Contains(pt))
                    {
                        Ray ray = new Ray(pt, (lastRemoved - pt).normalized);
                        bounds.IntersectRay(ray, out float distance);
                        foundPath.Add(pt + (lastRemoved - pt).normalized * distance);
                    }

                    break;
                }
            }

            return true;
        }

        // PORTED_RVA: 0x4694b7c
        public IndentMoveToPointOfInterestTreeNode()
        {
        }
    }
}
