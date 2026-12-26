// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.BoundsEdgeNavMeshChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.LocationObject.View;
using Assets.Core.Models.Users.Reasoner;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class BoundsEdgeNavMeshChecker : DistanceCheckerBase
    {
        // PORTED_RVA: 0x6051054
        public BoundsEdgeNavMeshChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6051058
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return CheckDistance(context, owner, target);
        }

        // PORTED_RVA: 0x605105c
        protected new bool CheckDistance(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            CharacterModel character = (CharacterModel)owner;
            Vector3 charPos = character.Position;
            Vector3 sourcePos = GetSourcePosition(context, character, target);
            float dx = charPos.x - sourcePos.x;
            float dz = charPos.z - sourcePos.z;
            return dx * dx + dz * dz <= _sqrDistance;
        }

        // PORTED_RVA: 0x6051120
        private Vector3 GetSourcePosition(BattleContext context, CharacterModel character, ILocationObject currentTarget)
        {
            LocationObjectViewDescription viewDesc = context.References.LocationObjectsViews[currentTarget.LocationObjectId];
            Bounds targetBounds = currentTarget.GetProperty<IPrimitiveProperty<Bounds>>("bounds").Value;
            Vector3 center = new Vector3(targetBounds.center.x, 0f, targetBounds.center.z);
            float useRadius = viewDesc.UseRadius;
            float charExtentX = character.Bounds.extents.x;
            List<Vector3> directions = new List<Vector3>
            {
                new Vector3(0f, 0f, 1f),
                new Vector3(1f, 0f, 0f),
                new Vector3(0f, 0f, -1f),
                new Vector3(-1f, 0f, 0f),
            };
            NavMeshPath path = new NavMeshPath();
            foreach (Vector3 dir in directions)
            {
                Vector3 candidate = center + dir * useRadius + dir * charExtentX;
                if (NavMesh.SamplePosition(candidate, out _, 0.05f, character.AvatarDescription.AreaMask))
                {
                    path.ClearCorners();
                    NavMesh.CalculatePath(character.Position, candidate, character.AvatarDescription.AreaMask, path);
                    if (path.status == NavMeshPathStatus.PathComplete)
                    {
                        return candidate;
                    }
                }
            }
            return character.Position;
        }

        // PORTED_RVA: 0x60517bc
        protected override Vector3 GetSourcePosition(BattleContext context, Vector3 ownerPosition, ILocationObject currentTarget)
        {
            return ownerPosition;
        }
    }
}
