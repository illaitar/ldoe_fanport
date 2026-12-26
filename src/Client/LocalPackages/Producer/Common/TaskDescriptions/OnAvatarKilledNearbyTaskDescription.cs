// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.OnAvatarKilledNearbyTaskDescription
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
    [NodeDisplay("On Avatar Killed Nearby", "Срабатывает, когда рядом с аватаром умирает персонаж с одним из тегов. В вотчере поведения записывает факт на blackboard, а что делать, решает пульс", 0.7f, 0.25f, 0.25f, true, true, 2)]
    [NodeHint("Гибель в радиусе {radius} м")]
    [NodeSearchAliases("killed", "died", "death", "ally", "pack", "смерть", "убит", "погиб", "союзник", "стая", "event", "событие")]
    [ProducerType(typeof(IProducerTaskDescription), "on_avatar_killed_nearby")]
    public sealed class OnAvatarKilledNearbyTaskDescription : ProducerEventTaskDescription
    {
        public const string NodeType = "on_avatar_killed_nearby";

        // PORTED_RVA: 0x44ed88c
        [DefaultValue("owner")]
        [FieldLabel("Tracking Key")]
        [TrackingKey]
        public ProducerInput<string> TrackingKey { get; }

        // PORTED_RVA: 0x44ed898
        [DefaultValue(15)]
        [FieldLabel(null)]
        public ProducerInput<float> Radius { get; }

        // PORTED_RVA: 0x44ed8a4
        [FieldLabel(null)]
        [StringList]
        public List<string> Tags { get; }

        // PORTED_RVA: 0x44ed8ac
        public OnAvatarKilledNearbyTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            TrackingKey = StringInput(descrNode, "tracking_key", "owner");
            Tags = descrNode.GetStringList("tags");
            Radius = FloatInput(descrNode, "radius", 15f);
        }

        // PORTED_RVA: 0x44ed9e0
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(TrackingKey.FallbackValue) && !context.HasRootInputBinding("tracking_key"))
            {
                context.ErrorAt("avatar-tracking-key", "tracking_key", "On Avatar Killed Nearby нужен Tracking Key с именем аватара, вокруг которого ждут гибели");
            }

            ProducerTrackingKeys.ValidateRead(context, "tracking_key", TrackingKey.FallbackValue, true);

            if (Tags.Count == 0)
            {
                context.ErrorAt("avatar-killed-nearby-tags", "tags", "On Avatar Killed Nearby нужен хотя бы один Tag с именем тех, чью гибель ждут");
            }

            if (Radius.FallbackValue <= 0f && !context.HasRootInputBinding("radius"))
            {
                context.ErrorAt("avatar-killed-nearby-radius", "radius", "Radius задаёт, насколько близко к аватару должна случиться гибель, и должен быть больше 0");
            }
        }
    }
}
