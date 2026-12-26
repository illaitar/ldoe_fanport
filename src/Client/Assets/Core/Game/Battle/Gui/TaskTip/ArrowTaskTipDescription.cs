// PORTED_CLASS: Assets.Core.Game.Battle.Gui.TaskTip.ArrowTaskTipDescription
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.TaskTip
{
    public class ArrowTaskTipDescription : TaskTipDescription
    {
        // PORTED_RVA: 0x4c95220
        public ICollection<IPointOfInterest> Points { get; }

        // PORTED_RVA: 0x4c95228
        public string ColorId { get; }

        // PORTED_RVA: 0x4c95230
        public float MinDistance { get; }

        // PORTED_RVA: 0x4c95238
        public float FalloffDistance { get; }

        // PORTED_RVA: 0x4c95240
        public float OffsetFalloffDistance { get; }

        // PORTED_RVA: 0x4c95248
        public ArrowTaskTipDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Points = CreateTypedDescriptionList<IPointOfInterest>(descrNode.GetNodeList("points"));
            ColorId = descrNode.GetString("color_id", "default");
            MinDistance = descrNode.GetFloat("min_distance", 0f);
            FalloffDistance = descrNode.GetFloat("falloff_distance", 0f);
            OffsetFalloffDistance = descrNode.GetFloat("offset_falloff_distance", 0f);
        }

        // PORTED_RVA: 0x4c954d0
        public ValueTuple<bool, Vector3> GetNearestPoint(BattleContext context)
        {
            if (Points.Count == 0)
            {
                return (false, Vector3.zero);
            }

            if (Points.Count == 1)
            {
                IPointOfInterest first = Points.FirstOrDefault();
                if (first == null)
                {
                    return (false, Vector3.zero);
                }

                Vector3 point = first.Generate(
                    context.Player,
                    context.LocationModel,
                    context.Player.Character,
                    context.Player.Context.Arguments);
                return (point.x < float.MaxValue, point);
            }

            ValueTuple<float, Vector3> nearest = (float.MaxValue, Vector3.one * float.MaxValue);
            foreach (IPointOfInterest point in Points)
            {
                Vector3 generated = point.Generate(
                    context.Player,
                    context.LocationModel,
                    context.Player.Character,
                    context.Player.Context.Arguments);
                if (generated.x < float.MaxValue)
                {
                    float sqrDistance = (context.Player.Character.Position - generated).sqrMagnitude;
                    if (sqrDistance < nearest.Item1)
                    {
                        nearest = (sqrDistance, generated);
                    }
                }
            }

            return (nearest.Item2.x < float.MaxValue, nearest.Item2);
        }

        // PORTED_RVA: 0x4c95bfc
        public override double GetPriority(EntityContext context)
        {
            ValueTuple<bool, Vector3> nearestPoint = GetNearestPoint(context.BattleContext);
            if (!nearestPoint.Item1)
            {
                return double.MinValue;
            }

            return _priority / (context.Player.Character.Position - nearestPoint.Item2).sqrMagnitude;
        }
    }
}
