// PORTED_CLASS: Assets.Core.Models.Companions.CompanionThrowSpotTaskDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;
using UnityEngine;

namespace Assets.Core.Models.Companions
{
    public sealed class CompanionThrowSpotTaskDescription : ProducerTaskDescription
    {
        public const string TypeId = "companion_throw_spot";

        // PORTED_RVA: 0x4504ecc
        public static readonly FlowPort FoundPort = new FlowPort("found");
        public static readonly FlowPort SpotPort = new FlowPort("spot");

        // PORTED_RVA: 0x4504b58
        public ProducerInput<string> TrackingKey { get; }

        // PORTED_RVA: 0x4504b60
        public string ActionId { get; }

        // PORTED_RVA: 0x4504b68
        public Vector3 Target { get; }

        // PORTED_RVA: 0x4504b70
        public ProducerInput<float> Distance { get; }

        // PORTED_RVA: 0x4504b78
        public bool Found => false;

        // PORTED_RVA: 0x4504b80
        public Vector3 Spot => default;

        // PORTED_RVA: 0x4504b8c
        public CompanionThrowSpotTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            TrackingKey = StringInput(descrNode, "tracking_key", "owner");
            ActionId = descrNode.GetString("action_id", string.Empty);
            Target = ParseVector3Field(descrNode, "target", Vector3.zero);
            Distance = FloatInput(descrNode, "distance", 10f);
        }

        // PORTED_RVA: 0x4504d5c
        public override bool TryGetIsInstantForValidation(out bool isInstant)
        {
            isInstant = true;
            return true;
        }

        // PORTED_RVA: 0x4504d6c
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(ActionId))
            {
                context.ErrorAt("companion-throw-spot-action", "action_id", "Не задано действие броска: по нему нода строит дугу полёта");
            }

            if (Distance.FallbackValue <= 0f && !context.HasRootInputBinding("distance"))
            {
                context.ErrorAt("companion-throw-spot-distance", "distance", "Distance должна быть больше нуля: дальше неё от цели аватар не бросает");
            }
        }
    }
}
