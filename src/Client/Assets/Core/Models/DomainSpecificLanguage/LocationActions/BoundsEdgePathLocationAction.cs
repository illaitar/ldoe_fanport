// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.BoundsEdgePathLocationAction
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.LocationObject.View;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class BoundsEdgePathLocationAction : SetPathLocationAction<SimplePathLocationActionDescription>
    {
        private BattleContext _battleContext;

        public CharacterModel Character
        {
            // PORTED_RVA: 0x4526160
            get;
            // PORTED_RVA: 0x4526168
            private set;
        }

        // PORTED_RVA: 0x4526170
        public BoundsEdgePathLocationAction(
            SimplePathLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            Character = (CharacterModel)owner;
        }

        // PORTED_RVA: 0x4526228
        protected Vector3 GetSourcePosition(ILocationObject currentTarget)
        {
            Bounds targetBounds = currentTarget.GetProperty<IPrimitiveProperty<Bounds>>("bounds").Value;
            LocationObjectViewDescription viewDesc = _context.References.LocationObjectsViews[currentTarget.LocationObjectId];
            Vector3 center = new Vector3(targetBounds.center.x, 0f, targetBounds.center.z);
            float useRadius = viewDesc.UseRadius;
            float charExtentX = Character.Bounds.extents.x;

            NavMeshPath path = new NavMeshPath();
            List<Vector3> directions = new List<Vector3>
            {
                new Vector3(0f, 0f, 1f),
                new Vector3(1f, 0f, 0f),
                new Vector3(0f, 0f, -1f),
                new Vector3(-1f, 0f, 0f),
            };

            foreach (Vector3 dir in directions)
            {
                Vector3 candidate = center + dir * useRadius + dir * charExtentX;
                if (NavMesh.SamplePosition(candidate, out _, 0.05f, Character.AvatarDescription.AreaMask))
                {
                    path.ClearCorners();
                    NavMesh.CalculatePath(Character.Position, candidate, Character.AvatarDescription.AreaMask, path);
                    if (path.status == NavMeshPathStatus.PathComplete)
                    {
                        return candidate;
                    }
                }
            }

            return Character.Position;
        }

        // PORTED_RVA: 0x45268f4
        protected override Vector3[] GetPath()
        {
            Vector3 ownerPos = new Vector3(Character.Position.x, 0f, Character.Position.z);
            Vector3 sourcePos = GetSourcePosition(_target);
            return _context.LocationModel.FindPath(ownerPos, sourcePos, Description.Indent);
        }
    }
}
