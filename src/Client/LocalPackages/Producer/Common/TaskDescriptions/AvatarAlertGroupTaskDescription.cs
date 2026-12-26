// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.AvatarAlertGroupTaskDescription
using System.Collections.Generic;
using System.ComponentModel;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [GraphKinds(ProducerGraphKind.Behavior)]
    [NodeCategory("Поведение")]
    [NodeDisplay("Avatar Alert Group", "Раздаёт свою цель остальным аватарам группы", 0.85f, 0.6f, 0.15f, true, true, 2)]
    [NodeHint("Зовёт в радиусе {radius} м")]
    [NodeSearchAliases("alert", "зов", "стая", "pack", "support", "агро", "share")]
    [ProducerType(typeof(IProducerTaskDescription), "avatar_alert_group")]
    public class AvatarAlertGroupTaskDescription : ProducerTaskDescription
    {
        public const string AlertedOutput = "alerted";

        // PORTED_RVA: 0x44daf0c
        [FieldExclude]
        [ValueOutput("Alerted")]
        public int Alerted => 0;

        // PORTED_RVA: 0x44daf14
        [DefaultValue("owner")]
        [FieldLabel("Tracking Key")]
        [TrackingKey]
        public ProducerInput<string> TrackingKey { get; }

        // PORTED_RVA: 0x44daf20
        [FieldLabel(null)]
        public ProducerInput<float> Radius { get; }

        // PORTED_RVA: 0x44daf2c
        [FieldLabel("Only Idle")]
        public ProducerInput<bool> OnlyIdle { get; }

        // PORTED_RVA: 0x44daf38
        [FieldLabel(null)]
        [StringList]
        public List<string> Tags { get; }

        // PORTED_RVA: 0x44daf40
        public AvatarAlertGroupTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            TrackingKey = StringInput(descrNode, "tracking_key", "owner");
            Tags = descrNode.GetStringList("tags");
            Radius = FloatInput(descrNode, "radius", 0f);
            OnlyIdle = BoolInput(descrNode, "only_idle", true);
        }

        // PORTED_RVA: 0x44db0b0
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(TrackingKey.FallbackValue) && !context.HasRootInputBinding("tracking_key"))
            {
                context.ErrorAt("avatar-tracking-key", "tracking_key", "Avatar Alert Group нужен Tracking Key с именем аватара, который зовёт");
            }

            ProducerTrackingKeys.ValidateRead(context, "tracking_key", TrackingKey.FallbackValue, true);

            if (Tags.Count == 0)
            {
                context.ErrorAt("avatar-alert-group-tags", "tags", "Avatar Alert Group нужен хотя бы один Tag с именем тех, кого он зовёт");
            }

            if (Radius.FallbackValue < 0f && !context.HasRootInputBinding("radius"))
            {
                context.ErrorAt("avatar-alert-radius", "radius", "Radius не может быть отрицательным: оставь 0, чтобы позвать всю локацию");
            }
        }
    }
}
