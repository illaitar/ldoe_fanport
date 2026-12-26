// PORTED_CLASS: Assets.Core.Models.Weapon.SerialWeaponHitStateSelector
using System.Collections.Generic;

namespace Assets.Core.Models.Weapon
{
    public class SerialWeaponHitStateSelector : WeaponHitStateSelector
    {
        // PORTED_RVA: 0x5b78e80
        public SerialWeaponHitStateSelector(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            CurrentHitState = 0;
        }

        // PORTED_RVA: 0x5b78e98
        public override int GetCurrentHitState()
        {
            return CurrentHitState = (CurrentHitState + 1) % HitStates.Count;
        }
    }
}
