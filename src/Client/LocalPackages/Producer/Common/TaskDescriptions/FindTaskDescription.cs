// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.FindTaskDescription
using System.Collections.Generic;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [NodeCategory("Спавн")]
    [NodeDisplay("Find", "Находит на локации аватаров или объекты, которые поставил не этот запуск, и даёт им Tracking Key, ждёт, пока появится хотя бы один", 0.4f, 0.55f, 0.75f, true, true, 2)]
    [NodeHint("Находит {avatar_id|}{location_object_id|} под ключом {tracking_key}")]
    [NodeSearchAliases("find", "найти", "npc", "нпс", "object", "объект", "existing", "существующий", "поиск", "avatar find", "location object find", "world object")]
    [ProducerType(typeof(IProducerTaskDescription), "find")]
    public class FindTaskDescription : ProducerTaskDescription
    {
        // PORTED_RVA: 0x44e33d4
        [FieldLabel(null)]
        public FindTarget Target { get; }

        // PORTED_RVA: 0x44e33dc
        [ContentDropdown("avatars")]
        [FieldLabel("Avatar")]
        [ShowWhen("Target", "avatar")]
        public ProducerInput<string> AvatarId { get; }

        // PORTED_RVA: 0x44e33e8
        [ContentDropdown("location_objects")]
        [FieldLabel("Location Object")]
        [ShowWhen("Target", "location_object")]
        public ProducerInput<string> LocationObjectId { get; }

        // PORTED_RVA: 0x44e33f4
        [FieldLabel("Tracking Key")]
        [TrackingKeySource]
        public string TrackingKey { get; }

        // PORTED_RVA: 0x44e33fc
        public FindTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            Target = ParseEnumField(descrNode, "target", "avatar", FindTarget.Avatar);
            AvatarId = StringInput(descrNode, "avatar_id", string.Empty);
            LocationObjectId = StringInput(descrNode, "location_object_id", string.Empty);
            TrackingKey = descrNode.GetString("tracking_key", string.Empty);
        }

        // PORTED_RVA: 0x44e3590
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (Target == FindTarget.LocationObject)
            {
                if (string.IsNullOrWhiteSpace(LocationObjectId.FallbackValue) && !context.HasRootInputBinding("location_object_id"))
                {
                    context.ErrorAt("find-id", "location_object_id", "Find нужен Location Object: id объекта локации, который он ищет");
                }
            }
            else if (string.IsNullOrWhiteSpace(AvatarId.FallbackValue) && !context.HasRootInputBinding("avatar_id"))
            {
                context.ErrorAt("find-id", "avatar_id", "Find нужен Avatar: id аватара, которого он ищет на локации");
            }

            if (string.IsNullOrWhiteSpace(TrackingKey))
            {
                context.ErrorAt("find-tracking-key", "tracking_key", "Find нужен Tracking Key, под которым найденные аватары или объекты станут доступны другим нодам");
            }

            ProducerTrackingKeys.ValidateSource(context, "tracking_key", TrackingKey);
        }
    }
}
