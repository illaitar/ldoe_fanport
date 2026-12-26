// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.PointOfInterestTaskDescription
using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;
using UnityEngine;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [ProducerType(typeof(IProducerTaskDescription), "point_of_interest")]
    [ValueNode]
    public class PointOfInterestTaskDescription : ProducerTaskDescription
    {
        public const string TypeId = "point_of_interest";

        // PORTED_RVA: 0x44eece0
        [FieldLabel("Owner")]
        public PointOfInterestOwner Target { get; }

        // PORTED_RVA: 0x44eece8
        [FieldLabel("Tracking Key")]
        [ShowWhen("Target", "tracked")]
        [TrackingKey]
        public string TrackingKey { get; }

        // PORTED_RVA: 0x44eecf0
        [FieldExclude]
        public object PointRaw { get; }

        // PORTED_RVA: 0x44eecf8
        [FieldExclude]
        public IPointOfInterest Point { get; }

        // PORTED_RVA: 0x44eed00
        [FieldExclude]
        [ValueOutput("Position")]
        public Vector3 Position => Vector3.zero;

        // PORTED_RVA: 0x44eed44
        public PointOfInterestTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            Target = ParseEnumField(descrNode, "target", "player", PointOfInterestOwner.Player);
            TrackingKey = descrNode.GetString("tracking_key", string.Empty);
            PointRaw = descrNode.GetValue("point", null);
            if (HasAnyInputBindingUnder("point"))
            {
                Point = null;
                return;
            }

            try
            {
                Point = BuildPoint(PointRaw);
            }
            catch (Exception ex)
            {
                Point = null;
                AddParseDiagnostic("point", "Не удалось собрать point of interest: " + ex.Message);
            }
        }

        // PORTED_RVA: 0x44ef158
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (!context.HasAnyInputBindingUnder("point") && Point == null)
            {
                context.ErrorAt("poi-point", "point", "Ноде нужно либо корректное описание точки, либо привязка");
            }

            if (Target != PointOfInterestOwner.Tracked)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(TrackingKey) && !context.HasRootInputBinding("tracking_key"))
            {
                context.ErrorAt("poi-tracking-key", "tracking_key", "Владельцу-POI из трекера нужен Tracking Key");
            }

            ProducerTrackingKeys.ValidateRead(context, "tracking_key", TrackingKey, true);
        }

        // PORTED_RVA: 0x44eefec
        public static IPointOfInterest BuildPoint(object pointRaw)
        {
            IDictionary<string, object> map = RawNode.ToObjectMap(pointRaw);
            if (map == null)
            {
                return null;
            }

            string type = map.GetString("type", string.Empty) ?? string.Empty;
            return FactoryManager.Factory.Build<IPointOfInterest>(type, map);
        }
    }
}
