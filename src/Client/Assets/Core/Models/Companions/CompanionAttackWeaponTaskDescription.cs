// PORTED_CLASS: Assets.Core.Models.Companions.CompanionAttackWeaponTaskDescription
using System.Collections.Generic;
using LocalPackages.Producer.Common.Descriptions;

namespace Assets.Core.Models.Companions
{
    public sealed class CompanionAttackWeaponTaskDescription : ProducerTaskDescription
    {
        public const string TypeId = "companion_attack_weapon";

        // PORTED_RVA: 0x44f9d0c
        public string Result => null;

        // PORTED_RVA: 0x44f9d14
        public CompanionAttackWeaponTaskDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x44f9d7c
        public override bool TryGetIsInstantForValidation(out bool isInstant)
        {
            isInstant = true;
            return true;
        }
    }
}
