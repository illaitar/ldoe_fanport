// PORTED_CLASS: Assets.Core.Models.WeaponStatAmount.View.InverseWeaponStatAmountView
using System.Collections.Generic;

namespace Assets.Core.Models.WeaponStatAmount.View
{
    public class InverseWeaponStatAmountView : SimpleWeaponStatAmountView
    {
        // PORTED_RVA: 0x5b74f0c
        public override bool Inverse => true;

        // PORTED_RVA: 0x5b74f14
        public InverseWeaponStatAmountView(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}
