// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.MotorcyclePathLocationAction
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Tuple;
using Assets.Core.Models.PaintPatterns.View;
using Assets.Core.Models.Property;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class MotorcyclePathLocationAction : SetPathLocationAction<MotorcyclePathLocationActionDescription>
    {
        private CharacterModel Character
        {
            // PORTED_RVA: 0x4572c6c
            get;
        }

        // PORTED_RVA: 0x4572c74
        public MotorcyclePathLocationAction(MotorcyclePathLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            Character = (CharacterModel)owner;
        }

        // PORTED_RVA: 0x4572d3c
        protected Vector3 GetSourcePosition(ILocationObject currentTarget)
        {
            Vector3 result = Character.Position;
            Vector3 targetPosition = currentTarget.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            Vector3 targetRotation = currentTarget.GetProperty<IPrimitiveProperty<Vector3>>("rotation").Value;
            Quaternion rotation = Quaternion.Euler(targetRotation);

            List<CustomTuple<Vector3, float>> candidates = new List<CustomTuple<Vector3, float>>();
            NavMeshPath path = new NavMeshPath();

            TransportModel transport = (TransportModel)currentTarget;
            PaintPatternView paintPattern = Context.References.TransportViews[transport.TransportDescription.Id].PaintPatternViews[transport.PaintPattern];

            foreach (Vector3 direction in GetDirections(paintPattern))
            {
                path.ClearCorners();
                Vector3 candidatePos = new Vector3(targetPosition.x, 0f, targetPosition.z) + rotation * (direction * paintPattern.GetOnBikeDistance);
                NavMesh.CalculatePath(Character.Position, candidatePos, Character.AvatarDescription.AreaMask, path);
                if (path.status == NavMeshPathStatus.PathComplete)
                {
                    float pathLength = GetPathLength(path);
                    candidates.Add(new CustomTuple<Vector3, float>(candidatePos, pathLength));
                }
            }

            float minLength = float.PositiveInfinity;
            foreach (CustomTuple<Vector3, float> candidate in candidates)
            {
                if (candidate.Item2 < minLength)
                {
                    result = candidate.Item1;
                    minLength = candidate.Item2;
                }
            }

            return result;
        }

        // PORTED_RVA: 0x4573550
        private HashSet<Vector3> GetDirections(PaintPatternView paintPattern)
        {
            if (Description.GetOnBikeDirections.Count == 0)
            {
                return paintPattern.GetOnBikeDirections;
            }

            HashSet<Vector3> result = new HashSet<Vector3>(Description.GetOnBikeDirections.Where(direction => paintPattern.GetOnBikeDirections.Contains(direction)));
            if (result.Count == 0)
            {
                result = new HashSet<Vector3> { Vector3.left };
            }

            return result;
        }

        // PORTED_RVA: 0x45738b8
        protected override Vector3[] GetPath()
        {
            return Context.LocationModel.FindPath(Character.Position, GetSourcePosition(Target), Description.Indent, Character.AvatarDescription.AreaMask);
        }

        // PORTED_RVA: 0x4573758
        public static float GetPathLength(NavMeshPath path)
        {
            if (path.corners.Length < 2)
            {
                return 0f;
            }

            float length = 0f;
            for (int i = 1; i < path.corners.Length; i++)
            {
                length += Vector3.Distance(path.corners[i - 1], path.corners[i]);
            }

            return length;
        }
    }
}
