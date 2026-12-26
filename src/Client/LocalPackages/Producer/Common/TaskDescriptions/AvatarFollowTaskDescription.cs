// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.AvatarFollowTaskDescription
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
    [NodeDisplay("Avatar Follow", "Ведёт аватара за игроком и переносит к нему, если тот убежал далеко. Работает, пока пульс выбирает её ветку", 0.2f, 0.6f, 0.7f, true, false, 2)]
    [NodeSearchAliases("follow", "следовать", "следом", "companion", "компаньон", "escort", "сопровождение", "teleport", "телепорт")]
    [ProducerType(typeof(IProducerTaskDescription), "avatar_follow")]
    public class AvatarFollowTaskDescription : ProducerTaskDescription
    {
        // PORTED_RVA: 0x44dd5fc
        [DefaultValue("owner")]
        [FieldLabel("Tracking Key")]
        [TrackingKey]
        public ProducerInput<string> TrackingKey { get; }

        // PORTED_RVA: 0x44dd608
        [FieldLabel("Follow Distance")]
        public ProducerInput<float> FollowDistance { get; }

        // PORTED_RVA: 0x44dd614
        [FieldLabel("Teleport Distance")]
        public ProducerInput<float> TeleportDistance { get; }

        // PORTED_RVA: 0x44dd620
        [FieldLabel("Speed")]
        public ProducerInput<float> SpeedModifier { get; }

        // PORTED_RVA: 0x44dd62c
        public AvatarFollowTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            TrackingKey = StringInput(descrNode, "tracking_key", "owner");
            FollowDistance = FloatInput(descrNode, "follow_distance", 3f);
            TeleportDistance = FloatInput(descrNode, "teleport_distance", 25f);
            SpeedModifier = FloatInput(descrNode, "speed_modifier", 1f);
        }

        // PORTED_RVA: 0x44dd7a8
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(TrackingKey.FallbackValue) && !context.HasRootInputBinding("tracking_key"))
            {
                context.ErrorAt("avatar-tracking-key", "tracking_key", "Avatar Follow нужен Tracking Key с именем аватара, которого он ведёт");
            }

            ProducerTrackingKeys.ValidateRead(context, "tracking_key", TrackingKey.FallbackValue, true);

            if (FollowDistance.FallbackValue <= 0f && !context.HasRootInputBinding("follow_distance"))
            {
                context.ErrorAt("avatar-follow-distance", "follow_distance", "Follow Distance должен быть больше нуля: ближе этого аватар к игроку не подходит");
            }

            if (TeleportDistance.FallbackValue > 0f && TeleportDistance.FallbackValue <= FollowDistance.FallbackValue
                && !context.HasRootInputBinding("teleport_distance")
                && !context.HasRootInputBinding("follow_distance"))
            {
                context.ErrorAt("avatar-follow-teleport-distance", "teleport_distance", "Teleport Distance должен быть больше Follow Distance, иначе аватар телепортируется, даже не начав идти; 0 — не телепортировать");
            }

            if (SpeedModifier.FallbackValue <= 0f && !context.HasRootInputBinding("speed_modifier"))
            {
                context.ErrorAt("avatar-follow-speed", "speed_modifier", "Speed должен быть больше нуля");
            }
        }
    }
}
