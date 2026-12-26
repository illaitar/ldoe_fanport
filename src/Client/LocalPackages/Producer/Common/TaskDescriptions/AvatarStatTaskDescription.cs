// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.AvatarStatTaskDescription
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
    [NodeCategory("Поведение")]
    [NodeDisplay("Avatar Stat", "Отдаёт текущий стат аватара: значение или долю от максимума. Так пульс читает здоровье и другие статы", 0.85f, 0.45f, 0.45f, true, true, 2)]
    [NodeSearchAliases("stat", "стат", "статы", "health", "hp", "здоровье", "хп", "avatar stat")]
    [ProducerType(typeof(IProducerTaskDescription), "avatar_stat")]
    [ValueNode]
    public sealed class AvatarStatTaskDescription : ProducerTaskDescription
    {
        public const string TypeId = "avatar_stat";
        public const string StatsContentType = "avatar_stats";

        // PORTED_RVA: 0x44df198
        [DefaultValue("owner")]
        [FieldLabel("Tracking Key")]
        [TrackingKey]
        public ProducerInput<string> TrackingKey { get; }

        // PORTED_RVA: 0x44df1a4
        [ContentDropdown("avatar_stats")]
        [FieldLabel("Stat")]
        [FieldNoInput]
        public string Stat { get; }

        // PORTED_RVA: 0x44df1ac
        [FieldLabel(null)]
        public AvatarStatMeasure Measure { get; }

        // PORTED_RVA: 0x44df1b4
        [FieldExclude]
        [ValueOutput("Value")]
        public float Result => 0f;

        // PORTED_RVA: 0x44df1bc
        public AvatarStatTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            TrackingKey = StringInput(descrNode, "tracking_key", "owner");
            Stat = descrNode.GetString("stat", string.Empty);
            Measure = ParseEnumField(descrNode, "measure", "value", AvatarStatMeasure.Value);
        }

        // PORTED_RVA: 0x44df32c
        public override bool TryGetIsInstantForValidation(out bool isInstant)
        {
            isInstant = true;
            return true;
        }

        // PORTED_RVA: 0x44df33c
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(TrackingKey.FallbackValue) && !context.HasRootInputBinding("tracking_key"))
            {
                context.ErrorAt("avatar-tracking-key", "tracking_key", "Avatar Stat нужен Tracking Key с именем аватара, чей стат читать");
            }

            ProducerTrackingKeys.ValidateRead(context, "tracking_key", TrackingKey.FallbackValue, true);

            if (string.IsNullOrEmpty(Stat))
            {
                context.ErrorAt("avatar-stat", "stat", "Не задан стат аватара");
            }
        }
    }
}
