// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.AvatarIdleTaskDescription
using System.Collections.Generic;
using System.ComponentModel;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;
using UnityEngine;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [DrivesAvatar(true)]
    [GraphKinds(ProducerGraphKind.Behavior)]
    [NodeCategory("Поведение")]
    [NodeDisplay("Avatar Idle", "Держит аватара на посту: стоит, бродит рядом или обходит точки, пока пульс выбирает её ветку", 0.25f, 0.5f, 0.8f, true, false, 2)]
    [NodeSearchAliases("idle", "hold", "пост", "стоять", "watch", "караул", "patrol", "патруль", "wander", "бродить", "points", "маршрут")]
    [ProducerType(typeof(IProducerTaskDescription), "avatar_idle")]
    public class AvatarIdleTaskDescription : ProducerTaskDescription
    {
        // PORTED_RVA: 0x44ddda0
        [DefaultValue("owner")]
        [FieldLabel("Tracking Key")]
        [TrackingKey]
        public ProducerInput<string> TrackingKey { get; }

        // PORTED_RVA: 0x44dddac
        [FieldLabel(null)]
        public AvatarIdleMode Mode { get; }

        // PORTED_RVA: 0x44dddb4
        [FieldLabel(null)]
        [ShowWhen("Mode", "points")]
        public List<Vector3> Points { get; }

        // PORTED_RVA: 0x44dddbc
        [FieldLabel("Wander Radius")]
        [ShowWhen("Mode", "wander")]
        public ProducerInput<float> WanderRadius { get; }

        // PORTED_RVA: 0x44dddc8
        [FieldLabel(null)]
        [HideWhen("Mode", "hold")]
        public ProducerInput<float> Pause { get; }

        // PORTED_RVA: 0x44dddd4
        [FieldLabel("Speed")]
        [HideWhen("Mode", "hold")]
        public ProducerInput<float> SpeedModifier { get; }

        // PORTED_RVA: 0x44ddde0
        public AvatarIdleTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            TrackingKey = StringInput(descrNode, "tracking_key", "owner");
            Mode = ParseEnumField(descrNode, "mode", "hold", AvatarIdleMode.Hold);
            Points = descrNode.GetVector3List("points");
            WanderRadius = FloatInput(descrNode, "wander_radius", 8f);
            Pause = FloatInput(descrNode, "pause", 2f);
            SpeedModifier = FloatInput(descrNode, "speed_modifier", 1f);
        }

        // PORTED_RVA: 0x44ddffc
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(TrackingKey.FallbackValue) && !context.HasRootInputBinding("tracking_key"))
            {
                context.ErrorAt("avatar-tracking-key", "tracking_key", "Avatar Idle нужен Tracking Key с именем аватара, которого он держит");
            }

            ProducerTrackingKeys.ValidateRead(context, "tracking_key", TrackingKey.FallbackValue, true);

            if (Mode == AvatarIdleMode.Points)
            {
                if (Points.Count == 0)
                {
                    context.ErrorAt("avatar-idle-points", "points", "Режиму Points нужна хотя бы одна точка, между которыми ходить");
                }
            }
            else if (Mode == AvatarIdleMode.Wander && WanderRadius.FallbackValue <= 0f && !context.HasRootInputBinding("wander_radius"))
            {
                context.ErrorAt("avatar-idle-wander-radius", "wander_radius", "Wander Radius должен быть больше нуля: в нём аватар выбирает, куда пойти");
            }

            if (Mode != AvatarIdleMode.Hold && SpeedModifier.FallbackValue <= 0f && !context.HasRootInputBinding("speed_modifier"))
            {
                context.ErrorAt("avatar-idle-speed", "speed_modifier", "Speed должен быть больше нуля");
            }
        }
    }
}
