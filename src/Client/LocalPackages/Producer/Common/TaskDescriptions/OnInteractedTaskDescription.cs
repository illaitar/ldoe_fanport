// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.OnInteractedTaskDescription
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
    [NodeCategory("События")]
    [NodeDisplay("On Interacted", "Предлагает тап на аватарах и объектах этого запуска, подходящих под фильтр, — своих спавнах, аватарах и объектах, найденных Find, и владельце графа по ключу owner, — и срабатывает, когда игрок его выполнил. Пока предложение висит, тап идёт в граф, что бы ни разрешал объект локации цели", 0.6f, 0.38f, 0.75f, true, true, 2)]
    [NodeHint("Тап: {mode|instant}")]
    [NodeSearchAliases("interacted", "interact", "use", "talk", "event", "событие", "взаимодействие", "использовал", "поговорил", "avatar interaction", "поговорить", "npc", "нпс", "диалог", "тап", "hold", "удержание")]
    [ProducerType(typeof(IProducerTaskDescription), "on_interacted")]
    public sealed class OnInteractedTaskDescription : ProducerEntityEventTaskDescription
    {
        public const string NodeType = "on_interacted";

        // PORTED_RVA: 0x44edfa0
        [DefaultValue("instant")]
        [FieldLabel(null)]
        public ObjectActionMode Mode { get; }

        // PORTED_RVA: 0x44edfa8
        [DefaultValue(2.5f)]
        [FieldLabel(null)]
        [ShowWhen("Mode", "hold")]
        public float Duration { get; }

        // PORTED_RVA: 0x44edfb0
        [DefaultValue("ActionUseContainer")]
        [FieldLabel("Animation")]
        [ShowWhen("Mode", "hold")]
        public string AnimationId { get; }

        // PORTED_RVA: 0x44edfb8
        [FieldLabel(null)]
        [ShowWhen("Mode", "hold")]
        public string Sound { get; }

        // PORTED_RVA: 0x44edfc0
        [FieldLabel("Use Icon")]
        [FieldPlaceholder("иконка объекта локации")]
        public string UseIcon { get; }

        // PORTED_RVA: 0x44edfc8
        [FieldLabel("Face Player")]
        public bool FacePlayer { get; }

        // PORTED_RVA: 0x44edfd0
        [FieldLabel("Tracking Key")]
        [TrackingKey(AnyLabel = "любой")]
        public override ProducerInput<string> TrackingKey => base.TrackingKey;

        // PORTED_RVA: 0x44edfdc
        public OnInteractedTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            Mode = ParseEnumField(descrNode, "mode", "instant", ObjectActionMode.Instant);
            Duration = ParseFloatField(descrNode, "duration", 2.5f);
            AnimationId = descrNode.GetString("animation_id", "ActionUseContainer");
            Sound = descrNode.GetString("sound", string.Empty);
            UseIcon = descrNode.GetString("use_icon", string.Empty);
            FacePlayer = ParseBoolField(descrNode, "face_player", false);
        }

        // PORTED_RVA: 0x44ee1e8
        public override void Validate(IProducerNodeValidationContext context)
        {
            base.Validate(context);

            if (Mode == ObjectActionMode.Hold && Duration <= 0f)
            {
                context.ErrorAt("on-interacted-duration", "duration", "У On Interacted удержание должно длиться больше нуля");
            }

            if (string.IsNullOrEmpty(Group)
                && IsUnfiltered(TrackingKey, "tracking_key", context)
                && IsUnfiltered(EntityId, "entity_id", context))
            {
                context.Warning("on-interacted-filter", "Нет ни Spawn Group, ни Tracking Key, ни Entity Id: тап получат все аватары и объекты запуска");
            }
        }

        // PORTED_RVA: 0x44ee42c
        private static bool IsUnfiltered(ProducerInput<string> input, string key, IProducerNodeValidationContext context)
        {
            return string.IsNullOrWhiteSpace(input.FallbackValue) && !context.HasRootInputBinding(key);
        }
    }
}
