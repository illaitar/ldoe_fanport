// PORTED_CLASS: Assets.Core.Models.Companions.CompanionChestHintTaskDescription
using System.Collections.Generic;
using Extensions;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;

namespace Assets.Core.Models.Companions
{
    public sealed class CompanionChestHintTaskDescription : ProducerTaskDescription
    {
        public const string TypeId = "companion_chest_hint";
        public const string FoundPort = "found";
        public const string NonePort = "none";

        // PORTED_RVA: 0x4501ed0
        public ProducerInput<float> Radius { get; }

        // PORTED_RVA: 0x4501edc
        public ProducerInput<float> Cooldown { get; }

        // PORTED_RVA: 0x4501ee8
        public string Resolver { get; }

        // PORTED_RVA: 0x4501ef0
        public CompanionChestHintTaskDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Radius = FloatInput(descrNode, "radius", 4f);
            Cooldown = FloatInput(descrNode, "cooldown", 60f);
            Resolver = descrNode.GetString("resolver", string.Empty);
        }

        // PORTED_RVA: 0x4502038
        public override bool TryGetIsInstantForValidation(out bool isInstant)
        {
            isInstant = true;
            return true;
        }

        // PORTED_RVA: 0x4502048
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(Resolver))
            {
                context.ErrorAt("chest-hint-resolver", "resolver", "Нужен resolver открытия сундука компаньоном");
            }
            if (Radius.FallbackValue <= 0f && !context.HasRootInputBinding("radius"))
            {
                context.ErrorAt("chest-hint-radius", "radius", "Радиус должен быть больше нуля");
            }
            if (Cooldown.FallbackValue <= 0f && !context.HasRootInputBinding("cooldown"))
            {
                context.ErrorAt("chest-hint-cooldown", "cooldown", "Интервал должен быть больше нуля");
            }
        }
    }
}
