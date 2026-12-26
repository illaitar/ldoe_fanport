// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.AvatarDespawnTaskDescription
using System.Collections.Generic;
using System.ComponentModel;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [GraphKinds(ProducerGraphKind.Behavior, ProducerGraphKind.Quest)]
    [NodeCategory("Поведение")]
    [NodeDisplay("Despawn Avatar", "Убирает аватара из локации", 0.45f, 0.45f, 0.5f, true, true, 2)]
    [NodeSearchAliases("despawn", "деспавн", "remove", "убрать", "исчезнуть", "avatar despawn")]
    [ProducerType(typeof(IProducerTaskDescription), "avatar_despawn")]
    public class AvatarDespawnTaskDescription : ProducerTaskDescription
    {
        // PORTED_RVA: 0x44dbb2c
        [DefaultValue("owner")]
        [FieldLabel("Tracking Key")]
        [TrackingKey]
        public ProducerInput<string> TrackingKey { get; }

        // PORTED_RVA: 0x44dbb38
        public AvatarDespawnTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            TrackingKey = StringInput(descrNode, "tracking_key", "owner");
        }

        // PORTED_RVA: 0x44dbbec
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(TrackingKey.FallbackValue) && !context.HasRootInputBinding("tracking_key"))
            {
                context.ErrorAt("avatar-tracking-key", "tracking_key", "Despawn Avatar нужен Tracking Key с именем аватара, которого он убирает");
            }

            ProducerTrackingKeys.ValidateRead(context, "tracking_key", TrackingKey.FallbackValue, true);
        }
    }
}
