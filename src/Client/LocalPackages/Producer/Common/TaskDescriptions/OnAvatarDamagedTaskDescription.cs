// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.OnAvatarDamagedTaskDescription
using System.Collections.Generic;
using System.ComponentModel;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [GraphKinds(ProducerGraphKind.Behavior)]
    [NodeCategory("Поведение")]
    [NodeDisplay("On Avatar Damaged", "Срабатывает, когда аватар теряет здоровье от удара. В вотчере поведения записывает факт на blackboard, а что делать, решает пульс", 0.7f, 0.25f, 0.25f, true, true, 2)]
    [NodeSearchAliases("damaged", "damage", "hit", "hurt", "урон", "удар", "ранен", "попадание", "event", "событие", "avatar damaged")]
    [ProducerType(typeof(IProducerTaskDescription), "on_avatar_damaged")]
    public sealed class OnAvatarDamagedTaskDescription : ProducerEventTaskDescription
    {
        public const string NodeType = "on_avatar_damaged";

        // PORTED_RVA: 0x44ed584
        [DefaultValue("owner")]
        [FieldLabel("Tracking Key")]
        [TrackingKey]
        public ProducerInput<string> TrackingKey { get; }

        // PORTED_RVA: 0x44ed590
        [FieldLabel(null)]
        public AvatarDamageSource From { get; }

        // PORTED_RVA: 0x44ed598
        public OnAvatarDamagedTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            TrackingKey = StringInput(descrNode, "tracking_key", "owner");
            From = ParseEnumField(descrNode, "from", "anyone", AvatarDamageSource.Anyone);
        }

        // PORTED_RVA: 0x44ed6c0
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(TrackingKey.FallbackValue) && !context.HasRootInputBinding("tracking_key"))
            {
                context.ErrorAt("avatar-tracking-key", "tracking_key", "On Avatar Damaged нужен Tracking Key с именем аватара, по которому ждут удара");
            }

            ProducerTrackingKeys.ValidateRead(context, "tracking_key", TrackingKey.FallbackValue, true);
        }
    }
}
