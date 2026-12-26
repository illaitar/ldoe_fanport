// PORTED_CLASS: Assets.Core.Models.ElementalDamageRules.ElementalAttackModifierViewContext
using Framework.Legacy.Core.Either;
using Models.Unit;

namespace Assets.Core.Models.ElementalDamageRules
{
    public readonly struct ElementalAttackModifierViewContext : IElementalAttackModifierViewContext
    {
        private readonly bool _enabled;
        private readonly IEither<Unit, string> _icon;

        // PORTED_RVA: 0x5e29bb4
        public ElementalAttackModifierViewContext(bool enabled, string icon)
        {
            _enabled = enabled;
            _icon = string.IsNullOrEmpty(icon)
                ? (IEither<Unit, string>)new Left<Unit, string>(Unit.unit)
                : new Right<Unit, string>(icon);
        }

        // PORTED_RVA: 0x5e29ca4
        public bool GetEnabled()
        {
            return _enabled;
        }

        // PORTED_RVA: 0x5e29cac
        public IEither<Unit, string> GetIcon()
        {
            return _icon;
        }
    }
}
