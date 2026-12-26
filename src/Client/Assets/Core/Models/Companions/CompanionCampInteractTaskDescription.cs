// PORTED_CLASS: Assets.Core.Models.Companions.CompanionCampInteractTaskDescription
using System.Collections.Generic;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;

namespace Assets.Core.Models.Companions
{
    public sealed class CompanionCampInteractTaskDescription : ProducerTaskDescription
    {
        public const string TypeId = "companion_camp_interact";
        public const string OutPort = "out";

        // PORTED_RVA: 0x44fe944
        public ProducerInput<string> TrackingKey { get; }

        // PORTED_RVA: 0x44fe950
        public ProducerInput<float> SpeedModifier { get; }

        // PORTED_RVA: 0x44fe95c
        public ProducerInput<float> WalkTimeout { get; }

        // PORTED_RVA: 0x44fe968
        public CompanionCampInteractTaskDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            TrackingKey = StringInput(descrNode, "tracking_key", "owner");
            SpeedModifier = FloatInput(descrNode, "speed_modifier", 0.5f);
            WalkTimeout = FloatInput(descrNode, "walk_timeout", 30f);
        }

        // PORTED_RVA: 0x44feab4
        public override bool TryGetIsInstantForValidation(out bool isInstant)
        {
            isInstant = false;
            return true;
        }

        // PORTED_RVA: 0x44feac0
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(TrackingKey.FallbackValue) && !context.HasRootInputBinding("tracking_key"))
            {
                context.ErrorAt("camp-interact-tracking-key", "tracking_key", "Camp Interact нужен Tracking Key компаньона, которого он ведёт к мебели");
            }
            ProducerTrackingKeys.ValidateRead(context, "tracking_key", TrackingKey.FallbackValue, true);
            Positive(context, "speed_modifier", SpeedModifier.FallbackValue);
            Positive(context, "walk_timeout", WalkTimeout.FallbackValue);
            CompanionCampPickTaskDescription.ValidateIsInGraph(context, "Camp Interact");
            Declared(context, CompanionBlackboard.CampActivityKey, "читает из неё занятие");
            Declared(context, CompanionBlackboard.CampPoseKey, "пишет в неё занятие, дойдя до мебели");
            Declared(context, CompanionBlackboard.CampSeatedKey, "пишет в неё, сидит ли компаньон");
        }

        // PORTED_RVA: 0x44fedb8
        private static void Positive(IProducerNodeValidationContext context, string field, float value)
        {
            if (value <= 0f && !context.HasRootInputBinding(field))
            {
                context.ErrorAt("camp-interact-positive", field, "Значение должно быть больше нуля");
            }
        }

        // PORTED_RVA: 0x44fef2c
        private static void Declared(IProducerNodeValidationContext context, string key, string usage)
        {
            if (!context.IsBlackboardDeclared(key))
            {
                context.Error("camp-interact-blackboard", "Camp Interact " + usage + ": объяви переменную '" + key + "' в blackboard");
            }
        }
    }
}
