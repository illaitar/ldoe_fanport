// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.AvatarSwitchWeaponTaskDescription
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
    [NodeDisplay("Switch Weapon", "Даёт аватару в руки другое оружие: следующая атака пойдёт им", 0.75f, 0.45f, 0.2f, true, true, 2)]
    [NodeSearchAliases("weapon", "оружие", "switch", "сменить", "взять", "attack type", "тип атаки", "switch weapon")]
    [ProducerType(typeof(IProducerTaskDescription), "avatar_switch_weapon")]
    public class AvatarSwitchWeaponTaskDescription : ProducerTaskDescription
    {
        // PORTED_RVA: 0x44df5e8
        [DefaultValue("owner")]
        [FieldLabel("Tracking Key")]
        [TrackingKey]
        public ProducerInput<string> TrackingKey { get; }

        // PORTED_RVA: 0x44df5f4
        [ContentDropdown("weapons")]
        [FieldLabel(null)]
        public ProducerInput<string> Weapon { get; }

        // PORTED_RVA: 0x44df600
        public AvatarSwitchWeaponTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            TrackingKey = StringInput(descrNode, "tracking_key", "owner");
            Weapon = StringInput(descrNode, "weapon", string.Empty);
        }

        // PORTED_RVA: 0x44df70c
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(TrackingKey.FallbackValue) && !context.HasRootInputBinding("tracking_key"))
            {
                context.ErrorAt("avatar-tracking-key", "tracking_key", "Switch Weapon нужен Tracking Key с именем аватара, которому меняют оружие");
            }

            ProducerTrackingKeys.ValidateRead(context, "tracking_key", TrackingKey.FallbackValue, true);

            if (string.IsNullOrWhiteSpace(Weapon.FallbackValue) && !context.HasRootInputBinding("weapon"))
            {
                context.ErrorAt("avatar-switch-weapon-empty", "weapon", "Switch Weapon нужно оружие, которое аватар возьмёт в руки");
            }
        }
    }
}
