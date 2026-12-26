// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.AvatarTuneTaskDescription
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
    [NodeDisplay("Tune Avatar", "Переводит аватара в другой режим: оружие, статы и состояния разом", 0.75f, 0.55f, 0.2f, true, true, 2)]
    [NodeSearchAliases("tune", "режим", "stat", "стат", "weapon", "оружие", "state", "состояние", "rage", "ярость", "buff", "бафф", "avatar tune")]
    [ProducerType(typeof(IProducerTaskDescription), "avatar_tune")]
    public class AvatarTuneTaskDescription : ProducerTaskDescription
    {
        // PORTED_RVA: 0x44e0588
        [DefaultValue("owner")]
        [FieldLabel("Tracking Key")]
        [TrackingKey]
        public ProducerInput<string> TrackingKey { get; }

        // PORTED_RVA: 0x44e0594
        [ContentDropdown("weapons")]
        [FieldLabel(null)]
        public ProducerInput<string> Weapon { get; }

        // PORTED_RVA: 0x44e05a0
        [FieldLabel(null)]
        public List<AvatarStatEntry> Stats { get; }

        // PORTED_RVA: 0x44e05a8
        [FieldLabel(null)]
        public List<AvatarStateEntry> States { get; }

        // PORTED_RVA: 0x44e05b0
        public AvatarTuneTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            TrackingKey = StringInput(descrNode, "tracking_key", "owner");
            Weapon = StringInput(descrNode, "weapon", string.Empty);
            Stats = AvatarStatEntry.ParseList(descrNode, AddParseDiagnostic);
            States = AvatarStateEntry.ParseList(descrNode, AddParseDiagnostic);
        }

        // PORTED_RVA: 0x44e075c
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(TrackingKey.FallbackValue) && !context.HasRootInputBinding("tracking_key"))
            {
                context.ErrorAt("avatar-tracking-key", "tracking_key", "Tune Avatar нужен Tracking Key с именем аватара, которого он перенастраивает");
            }

            ProducerTrackingKeys.ValidateRead(context, "tracking_key", TrackingKey.FallbackValue, true);

            for (int i = 0; i < Stats.Count; i++)
            {
                if (string.IsNullOrWhiteSpace(Stats[i].Stat))
                {
                    context.ErrorAt("avatar-tune-stat", string.Format("{0}[{1}]", "stats", i), "В записи стата не указано имя стата");
                }
            }

            for (int i = 0; i < States.Count; i++)
            {
                if (string.IsNullOrWhiteSpace(States[i].State))
                {
                    context.ErrorAt("avatar-tune-state", string.Format("{0}[{1}]", "states", i), "В записи состояния не указано имя состояния");
                }
            }

            if (States.Count == 0 && Stats.Count == 0 && string.IsNullOrWhiteSpace(Weapon.FallbackValue) && !context.HasRootInputBinding("weapon"))
            {
                context.WarningAt("avatar-tune-empty", "weapon", "Tune Avatar ничего не делает: задай оружие, стат или состояние");
            }
        }
    }
}
