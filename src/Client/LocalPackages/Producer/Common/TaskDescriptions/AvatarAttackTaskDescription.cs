// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.AvatarAttackTaskDescription
using System.Collections.Generic;
using System.ComponentModel;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [DrivesAvatar(true)]
    [GraphKinds(ProducerGraphKind.Behavior)]
    [NodeCategory("Поведение")]
    [NodeDisplay("Avatar Attack", "Держит аватара на его цели: догоняет её и бьёт, пока пульс выбирает эту ветку. Цель назначает Avatar Detect", 0.85f, 0.35f, 0.3f, true, true, 2)]
    [NodeSearchAliases("attack", "атака", "chase", "погоня", "fight")]
    [ProducerType(typeof(IProducerTaskDescription), "avatar_attack")]
    public class AvatarAttackTaskDescription : ProducerTaskDescription
    {
        [FlowOutput("Attack Begins", true)]
        public const string AttackBeginsPort = "attack_begins";

        [FlowOutput("Attack Ends", true)]
        public const string AttackEndsPort = "attack_ends";

        // PORTED_RVA: 0x44dba50
        public static readonly FlowPort AttackBeginsFlowPort = new FlowPort("attack_begins");
        public static readonly FlowPort AttackEndsFlowPort = new FlowPort("attack_ends");

        // PORTED_RVA: 0x44db4a4
        [DefaultValue("owner")]
        [FieldLabel("Tracking Key")]
        [TrackingKey]
        public ProducerInput<string> TrackingKey { get; }

        // PORTED_RVA: 0x44db4b0
        [FieldLabel("Chase Speed")]
        public ProducerInput<float> SpeedModifier { get; }

        // PORTED_RVA: 0x44db4bc
        [FieldLabel("Stand Off")]
        public ProducerInput<float> StandOff { get; }

        // PORTED_RVA: 0x44db4c8
        public AvatarAttackTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            TrackingKey = StringInput(descrNode, "tracking_key", "owner");
            SpeedModifier = FloatInput(descrNode, "speed_modifier", 1f);
            StandOff = FloatInput(descrNode, "stand_off", 0f);
        }

        // PORTED_RVA: 0x44db604
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(TrackingKey.FallbackValue) && !context.HasRootInputBinding("tracking_key"))
            {
                context.ErrorAt("avatar-tracking-key", "tracking_key", "Avatar Attack нужен Tracking Key с именем аватара, которым он управляет");
            }

            ProducerTrackingKeys.ValidateRead(context, "tracking_key", TrackingKey.FallbackValue, true);

            if (SpeedModifier.FallbackValue <= 0f && !context.HasRootInputBinding("speed_modifier"))
            {
                context.ErrorAt("avatar-attack-speed", "speed_modifier", "Chase Speed должен быть больше нуля");
            }

            if (StandOff.FallbackValue < 0f && !context.HasRootInputBinding("stand_off"))
            {
                context.ErrorAt("avatar-attack-stand-off", "stand_off", "Stand Off не может быть отрицательным: оставь 0, чтобы аватар подходил к цели в упор");
            }
        }
    }
}
