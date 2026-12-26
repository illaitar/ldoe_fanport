// PORTED_CLASS: Assets.Core.Models.DamageRules.EmptyElementalAttackController
using Assets.Core.Models.ElementalDamageRules;
using Common.ReactCore;

namespace Assets.Core.Models.DamageRules
{
    public class EmptyElementalAttackController : IAttackTypeController, IController
    {
        // PORTED_RVA: 0x5e245c8
        public static EmptyElementalAttackController Instance { get; } = new EmptyElementalAttackController();

        // PORTED_RVA: 0x5e24620
        public IElementalAttackDescription ElementalAttack => BaseElementalAttackDescription.Instance;

        // PORTED_RVA: 0x5e246a8
        private EmptyElementalAttackController()
        {
        }

        // PORTED_RVA: 0x5e246b0
        public void Activate()
        {
        }

        // PORTED_RVA: 0x5e246b4
        public void Deactivate()
        {
        }
    }
}
