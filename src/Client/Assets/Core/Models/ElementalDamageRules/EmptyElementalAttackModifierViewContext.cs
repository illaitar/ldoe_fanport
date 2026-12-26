// PORTED_CLASS: Assets.Core.Models.ElementalDamageRules.EmptyElementalAttackModifierViewContext
using Framework.Legacy.Core.Either;
using Models.Unit;

namespace Assets.Core.Models.ElementalDamageRules
{
    public readonly struct EmptyElementalAttackModifierViewContext : IElementalAttackModifierViewContext
    {
        public static readonly EmptyElementalAttackModifierViewContext Instance;

        // PORTED_RVA: 0x5e2a070
        static EmptyElementalAttackModifierViewContext()
        {
        }

        // PORTED_RVA: 0x5e29fec
        public bool GetEnabled()
        {
            return false;
        }

        // PORTED_RVA: 0x5e29ff4
        public IEither<Unit, string> GetIcon()
        {
            return new Left<Unit, string>(Unit.unit);
        }
    }
}
