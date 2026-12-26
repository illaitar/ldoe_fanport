// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.AvatarFleeTaskDescription
using System;
using System.Collections.Generic;
using System.ComponentModel;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [DrivesAvatar(false)]
    [GraphKinds(ProducerGraphKind.Behavior)]
    [NodeCategory("Поведение")]
    [NodeDisplay("Avatar Flee", "Гонит аватара прочь: сбрасывает цель и бежит в случайную точку у края локации, выбирая новую по прибытии", 0.35f, 0.6f, 0.85f, true, true, 2)]
    [NodeHint("Убегает {duration} с")]
    [NodeSearchAliases("flee", "бегство", "убегать", "escape", "retreat")]
    [ProducerType(typeof(IProducerTaskDescription), "avatar_flee")]
    public class AvatarFleeTaskDescription : ProducerTaskDescription
    {
        [FlowOutput("Out", false)]
        public const string OutPort = "out";

        public const string DurationKey = "duration";

        // PORTED_RVA: 0x44dcd10
        [DefaultValue("owner")]
        [FieldLabel("Tracking Key")]
        [TrackingKey]
        public ProducerInput<string> TrackingKey { get; }

        // PORTED_RVA: 0x44dcd1c
        [FieldLabel("Flee Speed")]
        public ProducerInput<float> SpeedModifier { get; }

        // PORTED_RVA: 0x44dcd28
        [FieldLabel("Duration")]
        public ProducerInput<float> Duration { get; }

        // PORTED_RVA: 0x44dcd34
        public AvatarFleeTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            TrackingKey = StringInput(descrNode, "tracking_key", "owner");
            SpeedModifier = FloatInput(descrNode, "speed_modifier", 1.3f);
            Duration = FloatInput(descrNode, "duration", 0f);
        }

        // PORTED_RVA: 0x44dce74
        public override IReadOnlyList<ProducerFlowPortSpec> GetFlowOutputSpecs()
        {
            return GetFlowOutputSpecs(Duration.FallbackValue > 0f || HasRootInputBinding("duration"));
        }

        // PORTED_RVA: 0x44dcee4
        public static IReadOnlyList<ProducerFlowPortSpec> GetFlowOutputSpecs(bool endsOnItsOwn)
        {
            return endsOnItsOwn
                ? ProducerNodeSchema.GetStaticFlowOutputSpecs(typeof(AvatarFleeTaskDescription))
                : Array.Empty<ProducerFlowPortSpec>();
        }

        // PORTED_RVA: 0x44dcffc
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(TrackingKey.FallbackValue) && !context.HasRootInputBinding("tracking_key"))
            {
                context.ErrorAt("avatar-tracking-key", "tracking_key", "Avatar Flee нужен Tracking Key с именем аватара, которым он управляет");
            }

            ProducerTrackingKeys.ValidateRead(context, "tracking_key", TrackingKey.FallbackValue, true);

            if (SpeedModifier.FallbackValue <= 0f && !context.HasRootInputBinding("speed_modifier"))
            {
                context.ErrorAt("avatar-flee-speed", "speed_modifier", "Flee Speed должен быть больше нуля");
            }

            if (Duration.FallbackValue < 0f && !context.HasRootInputBinding("duration"))
            {
                context.ErrorAt("avatar-flee-duration", "duration", "Duration не может быть отрицательным: оставь 0, чтобы аватар убегал, пока ноду не остановят");
            }

            if (GetFlowOutputSpecs().Count == 0 && context.HasConnection("out"))
            {
                context.ErrorAt("avatar-flee-out", "duration", "При Duration 0 аватар убегает, пока пульс не уведёт его в другую ветку, и Out не сработает: сними провод с Out или задай Duration больше 0");
            }
        }
    }
}
